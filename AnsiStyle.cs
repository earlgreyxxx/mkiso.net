/**********************************************************************
 #ANSI STYLE
  Inject escape sequence to string literal.

  ## [usage]

  ### エスケープシーケンス生成
    * 文字赤(24bitRGB指定): AnsiStyle.Foreground(255,0,0);
    * 文字赤(8bit色番号指定): AnsiStyle.Foreground(1);
    * 背景白(8bit色番号指定): AnsiStyle.Background(7);
    * 一括リセット: AnsiStyle.Reset

  ### 基本
    * $"{AnsiStyle.Bold}{AnsiStyle.Red}ERROR{AnsiStyle.Reset}";

  ### 一括指定
    * AnsiStyle.Apply("赤い色のテキスト",AnsiStyle.White,AnsiStyle.BgRed,AnsiStyle.Bold);

**********************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace mkiso
{
  internal static class AnsiStyle
  {
    // 文字色
    public const string Black = "\x1b[30m";
    public const string Red = "\x1b[31m";
    public const string Green = "\x1b[32m";
    public const string Yellow = "\x1b[33m";
    public const string Blue = "\x1b[34m";
    public const string Magenta = "\x1b[35m";
    public const string Cyan = "\x1b[36m";
    public const string White = "\x1b[37m";
    public const string BrightBlack = "\x1b[90m";
    public const string BrightRed = "\x1b[91m";
    public const string BrightGreen = "\x1b[92m";
    public const string BrightYellow = "\x1b[93m";
    public const string BrightBlue = "\x1b[94m";
    public const string BrightMagenta = "\x1b[95m";
    public const string BrightCyan = "\x1b[96m";
    public const string BrightWhite = "\x1b[97m";

    // 背景色
    public const string BgBlack = "\x1b[40m";
    public const string BgRed = "\x1b[41m";
    public const string BgGreen = "\x1b[42m";
    public const string BgYellow = "\x1b[43m";
    public const string BgBlue = "\x1b[44m";
    public const string BgMagenta = "\x1b[45m";
    public const string BgCyan = "\x1b[46m";
    public const string BgWhite = "\x1b[47m";
    public const string BgBrightBlack = "\x1b[100m";
    public const string BgBrightRed = "\x1b[101m";
    public const string BgBrightGreen = "\x1b[102m";
    public const string BgBrightYellow = "\x1b[103m";
    public const string BgBrightBlue = "\x1b[104m";
    public const string BgBrightMagenta = "\x1b[105m";
    public const string BgBrightCyan = "\x1b[106m";
    public const string BgBrightWhite = "\x1b[107m";

    // 文字装飾
    public const string Bold = "\x1b[1m";
    public const string Dim = "\x1b[2m";
    public const string Italic = "\x1b[3m";
    public const string Underline = "\x1b[4m";
    public const string Blink = "\x1b[5m";
    public const string Reverse = "\x1b[7m";
    public const string Hidden = "\x1b[8m";
    public const string Strikethrough = "\x1b[9m";
    public const string DoubleUnderline = "\x1b[21m";

    // 個別解除
    public const string ResetForeground = "\x1b[39m";
    public const string ResetBackground = "\x1b[49m";
    public const string ResetBold = "\x1b[22m";
    public const string ResetDim = "\x1b[22m";
    public const string ResetItalic = "\x1b[23m";
    public const string ResetUnderline = "\x1b[24m";
    public const string ResetBlink = "\x1b[25m";
    public const string ResetReverse = "\x1b[27m";
    public const string ResetHidden = "\x1b[28m";
    public const string ResetStrikethrough = "\x1b[29m";

    // 全解除
    public const string Reset = "\x1b[0m";

    // RGBカラー（24bit）
    public static string Foreground(byte r, byte g, byte b)
        => $"\x1b[38;2;{r};{g};{b}m";

    public static string Background(byte r, byte g, byte b)
        => $"\x1b[48;2;{r};{g};{b}m";

    // 256色カラー
    public static string Foreground(byte color)
        => $"\x1b[38;5;{color}m";

    public static string Background(byte color)
        => $"\x1b[48;5;{color}m";

    // 文字装飾を適用
    public static string Apply(string text, params string[] styles)
        => string.Concat(styles) + text + Reset;
  }
}
