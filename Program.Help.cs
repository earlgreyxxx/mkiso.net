using static mkiso.AnsiStyle;

namespace mkiso
{
  internal partial class Program
  {
    private static void Help()
    {
      Console.WriteLine(
        $@"[usage] mkiso サブコマンド コマンドパラメーター
サブコマンド:
   {Apply(" drv",Yellow,Bold)}: {Underline}CD/DVD/BDドライブに挿入されているメディアからISOファイルをダンプします。{ResetUnderline}
   {Apply(" dir",Green,Bold)}: {Underline}任意のディレクトリからISOファイルを作成します。{ResetUnderline}
   {Apply("help",BrightBlue,Bold)}: {Underline}このヘルプを表示します。{ResetUnderline}

>> {Yellow+Bold}mkiso drv -d sample.iso -l q:{Reset}

  ISOファイルパス(sample.iso)に指定したドライブレターのドライブのディスクをダンプします。

  指定できるドライブにはデータ用のCD-ROMかDVDメディアが挿入されている必要があります。
  (音楽CD(CD Audio)や市販のDVD/Blulay Videoディスクなどのメディアはエラーになります。)

>> {Green+Bold}mkiso dir -s sample.iso -d iso\source\dir [ -v VOLNAME ] {Reset}

   iso\source\dirパスをルートとしたISOファイルをsample.isoとして出力します。"
      );
    }
  }
}
