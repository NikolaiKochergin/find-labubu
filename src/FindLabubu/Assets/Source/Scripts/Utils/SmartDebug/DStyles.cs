using UnityEngine;

namespace Source.Scripts.Utils.SmartDebug
{
  public static class DStyles
  {
    // HTML-теги
    private const string ColorClose = "</color>";
    private const string BoldOpen = "<b>";
    private const string BoldClose = "</b>";
    private const string ItalicOpen = "<i>";
    private const string ItalicClose = "</i>";

    // Предустановленные цвета
    private const string WhiteColor = "<color=white>";
    private const string YellowColor = "<color=yellow>";
    private const string CyanColor = "<color=cyan>";
    private const string GreenColor = "<color=green>";
    private const string RedColor = "<color=red>";
    private const string BlueColor = "<color=blue>";
    private const string MagentaColor = "<color=magenta>";
    private const string OrangeColor = "<color=orange>";

    // === Цветовые расширения ===
    public static string White(this string str) => str.WrapWith(WhiteColor);
    public static string Yellow(this string str) => str.WrapWith(YellowColor);
    public static string Cyan(this string str) => str.WrapWith(CyanColor);
    public static string Green(this string str) => str.WrapWith(GreenColor);
    public static string Red(this string str) => str.WrapWith(RedColor);
    public static string Blue(this string str) => str.WrapWith(BlueColor);
    public static string Magenta(this string str) => str.WrapWith(MagentaColor);
    public static string Orange(this string str) => str.WrapWith(OrangeColor);

    // === Форматирование ===
    public static string Bold(this string str) =>
        Application.isEditor ? $"{BoldOpen}{str}{BoldClose}" : str;

    public static string Italic(this string str) =>
        Application.isEditor ? $"{ItalicOpen}{str}{ItalicClose}" : str;

    public static string Size(this string str, int px) =>
        Application.isEditor ? $"<size={px}>{str}</size>" : str;

    public static string Colored(this string str, string hexColor) =>
        Application.isEditor ? $"<color={hexColor}>{str}</color>" : str;

    public static string InBrackets(this string str) => $"[{str}]";

    public static string AsTag(this string str, string hexColor = "#aaaaaa") =>
        Application.isEditor ? $"<b><color={hexColor}>[{str}]</color></b>" : $"[{str}]";

    // === Комбинированные ===
    public static string BoldRed(this string str) => str.Bold().Red();
    public static string BoldYellow(this string str) => str.Bold().Yellow();
    public static string BoldGreen(this string str) => str.Bold().Green();
    public static string BoldCyan(this string str) => str.Bold().Cyan();

    // === Разделители / утилиты ===
    public static string Divider(string label = "", int len = 25) =>
        $"{new string('-', len)} {label} {new string('-', len)}";

    // === Быстрый вывод в консоль ===
    public static void LogStyled(this string str) => Debug.Log(str);
    public static void LogWarningStyled(this string str) => Debug.LogWarning(str);
    public static void LogErrorStyled(this string str) => Debug.LogError(str);

    // === Внутренний метод для предустановленных цветов ===
    private static string WrapWith(this string str, string colorTag) =>
        Application.isEditor ? $"{colorTag}{str}{ColorClose}" : str;
  }
}
