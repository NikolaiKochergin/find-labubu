Shader "Nikolai/URP/Unlit_TiledScroller_ByWorldUnits"
{
    Properties
    {
        _BaseMap    ("Texture", 2D) = "white" {}
        _Color      ("Color", Color) = (1,1,1,1)
        _TilesPerMeter ("Tiles Per Meter", Float) = 1.0
        _Speed      ("Scroll Speed (tiles/sec along length)", Float) = 1.0
        _WidthWorld ("Fixed Width (meters, 0 = use object scale X)", Float) = 0.0
        _AlphaCut   ("Alpha Cutoff (for clip, 0=off)", Range(0,1)) = 0.0
        [Enum(Off,0,Alpha,1,Additive,2,Premul,3)] _BlendMode ("Blend Mode", Int) = 1
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        LOD 100

        Pass
        {
            Name "ForwardUnlit"
            Tags { "LightMode"="UniversalForward" }

            Cull Off
            ZWrite Off
            // Блендинг зададим в коде в зависимости от _BlendMode
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _ALPHATEST_ON

            // URP инклюды
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _Color;
                float  _TilesPerMeter;
                float  _Speed;
                float  _WidthWorld;
                float  _AlphaCut;
                int    _BlendMode; // 0 Off, 1 Alpha, 2 Additive, 3 Premul
            CBUFFER_END

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            struct Attributes
            {
                float3 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_Position;
                // Передадим объектные координаты (до масштаба/поворота) и world pos
                float3 positionOS : TEXCOORD0;
                float3 scaleW     : TEXCOORD1; // извлечённый масштаб по осям в мире
                float  timePhase  : TEXCOORD2; // для скролла
            };

            // Достанем мировые масштабы осей из матрицы
            float3 GetWorldScaleFromObjectToWorld(float4x4 m)
            {
                float3 sx = float3(m._11, m._21, m._31);
                float3 sy = float3(m._12, m._22, m._32);
                float3 sz = float3(m._13, m._23, m._33);
                return float3(length(sx), length(sy), length(sz));
            }

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                float3 worldPos = TransformObjectToWorld(IN.positionOS);
                OUT.positionCS = TransformWorldToHClip(worldPos);
                OUT.positionOS = IN.positionOS;

                // Масштаб объекта в мировых единицах
                OUT.scaleW = GetWorldScaleFromObjectToWorld(GetObjectToWorldMatrix());

                // Время для скролла: _Time.y ~ time/20, используем _Time.x*2π? Проще взять _Time.y как секунды:
                // В URP _Time.y == t, _Time.x == t/20. (Unity: _Time = (t/20, t, t*2, t*3))
                OUT.timePhase = _Time.y;

                return OUT;
            }

            float4 frag (Varyings IN) : SV_Target
            {
                // ----- Настройка бленда по _BlendMode -----
                // К сожалению, напрямую изменить Blend из фрагмента нельзя.
                // Поэтому рекомендуем выставить нужный режим в материале (смотри инспектор).
                // Ниже просто корректно считаем альфу.
                
                // Определяем мировые размеры вдоль осей квадра:
                // По умолчанию предполагаем: длина вдоль локальной Y, ширина вдоль X.
                float lengthWorld = IN.scaleW.y;

                // Если задана фиксированная ширина, берём её; иначе — текущий масштаб по X
                float widthWorld  = (_WidthWorld > 0.00001) ? _WidthWorld : IN.scaleW.x;

                // Переведём локальную позицию в метры вдоль осей:
                // Локальные координаты Unity Quad обычно в диапазоне [-0.5..0.5]
                float coordAlongLength_m = IN.positionOS.y * lengthWorld;
                float coordAcrossWidth_m = IN.positionOS.x * widthWorld;

                // Тайл в метрах + скролл вдоль длины:
                float2 uvMeters;
                uvMeters.x = coordAcrossWidth_m;
                uvMeters.y = coordAlongLength_m + (_Speed * IN.timePhase / max(_TilesPerMeter, 1e-5)); 
                // Делим на TilesPerMeter чтобы скорость была "тайлов/сек": 
                // на выходе при умножении получится +_Speed * t (в тайлах)

                // Преобразуем в тайловые UV:
                float2 uv = uvMeters * _TilesPerMeter;

                // Можно добавить обычные оффсет/скейл из _BaseMap_ST при желании:
                uv = uv * _BaseMap_ST.xy + _BaseMap_ST.zw;

                float4 col = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv) * _Color;

                // Alpha clip опционально
                if (_AlphaCut > 0.0 && col.a < _AlphaCut) discard;
                
                // Поддержка простых режимов смешивания:
                // 0 Off (принудительно непрозрачный) — не рекомендуем с ZWriteOff,
                // 1 Alpha — стандарт,
                // 2 Additive — добавляющий, альфу используем как интенсивность,
                // 3 Premul — предполагает premultiplied альфу в текстуре/цвете.
                if (_BlendMode == 2) { // Additive
                    col.rgb *= col.a;
                    col.a = 1.0;
                }
                else if (_BlendMode == 3) { // Premul (оставляем как есть)
                    // предполагаем, что col.rgb уже умножен на col.a при необходимости
                }
                // Для Alpha — ничего доп. не делаем

                return col;
            }
            ENDHLSL
        }
    }
    FallBack Off
}
