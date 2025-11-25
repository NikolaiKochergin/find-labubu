Shader "UI/Loading Screen"
{
    Properties
    {
        _MainTex("MainTex", 2D) = "white" {}
        _Color("Tint Color", Color) = (1,1,1,1)

        _TopLeft("Top Left Color", Color) = (1,0,0,1)
        _TopRight("Top Right Color", Color) = (0,1,0,1)
        _BottomLeft("Bottom Left Color", Color) = (0,0,1,1)
        _BottomRight("Bottom Right Color", Color) = (1,1,0,1)

        _OverlayTex("Overlay Texture", 2D) = "white" {}
        _OverlayParams("TilingXY, ScrollSpeedXY", Vector) = (1, 1, 0.1, 0.1)
        _OverlayTint("Overlay Tint", Color) = (1,1,1,1)
        _OverlaySaturation("Overlay Saturation", Range(0, 2)) = 1.0
        [Toggle]_UseOverlay("Use Overlay", Float) = 0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 100

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 overlayUV : TEXCOORD1;
                float4 color : COLOR;
            };

            float4 _TopLeft, _TopRight, _BottomLeft, _BottomRight;
            float4 _OverlayParams; // x/y = tiling, z/w = scroll speed
            float4 _OverlayTint;
            float _OverlaySaturation;
            float _UseOverlay;
            float4 _Color;

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_OverlayTex);
            SAMPLER(sampler_OverlayTex);

            float2 GetAspectCorrectedUV(float2 uv, float2 tiling)
            {
                float screenAspect = _ScreenParams.x / _ScreenParams.y;
                return uv * float2(screenAspect, 1.0) * tiling;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS);
                OUT.uv = IN.uv;

                float2 scrollOffset = _OverlayParams.zw * _Time.y;
                float2 correctedUV = GetAspectCorrectedUV(IN.uv, _OverlayParams.xy);
                OUT.overlayUV = correctedUV + scrollOffset;

                OUT.color = IN.color;

                return OUT;
            }

            float4 frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.uv;

                // Базовый градиент
                float4 top = lerp(_TopLeft, _TopRight, uv.x);
                float4 bottom = lerp(_BottomLeft, _BottomRight, uv.x);
                float4 baseColor = lerp(bottom, top, uv.y);

                // Наложение тайловой текстуры
                if (_UseOverlay > 0.5)
                {
                    float4 overlay = SAMPLE_TEXTURE2D(_OverlayTex, sampler_OverlayTex, IN.overlayUV);
                    float luminance = dot(overlay.rgb, float3(0.299, 0.587, 0.114));
                    float3 gray = float3(luminance, luminance, luminance);
                    float3 saturated = lerp(gray, overlay.rgb, _OverlaySaturation);

                    float4 tintedOverlay = float4(saturated, overlay.a) * _OverlayTint;

                    baseColor.rgb = lerp(baseColor.rgb, tintedOverlay.rgb, tintedOverlay.a);
                    baseColor.a = saturate(baseColor.a + tintedOverlay.a * (1 - baseColor.a));
                }
                baseColor *=_Color;
                baseColor *= IN.color;

                float4 mainTexColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
                baseColor *= mainTexColor;

                return baseColor;
            }
            ENDHLSL
        }
    }

    FallBack "UI/Default"
    CustomEditor "LoadingScreenMaterialEditor"
}
