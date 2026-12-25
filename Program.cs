using System.Runtime.Versioning;
using static mkiso.AnsiStyle;

namespace mkiso
{
  [SupportedOSPlatform("windows")]
  internal class Program
  {
    const int BUFFER_SIZE = 1024 * 1024;
    static async Task<int> Main(string[] args)
    {
      if (args.Length <= 1)
      {
        var list = args.ToList();
        list.Add("help");
        args = [.. list];
      }

      string command = args[0];
      var parameters = new string[args.Length - 1];

      Array.Copy(args, 1, parameters, 0, args.Length - 1);

      switch (command)
      {
        case "drv":
          await drv2iso(parameters);
          break;

        case "dir":
          await dir2iso(parameters);
          break;

        case "help":
          help();
          break;

        default:
          Console.Error.WriteLine("helpコマンドを指定してヘルプを参照してください。");
          return -1;
      }

      return 0;
    }

    private static void help()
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

    // command drv2iso
    // ------------------------------------------------------------------------
    private static async Task drv2iso(string[] args)
    {
      var options = new Dictionary<string, string>() {
        { "driveLetter",string.Empty },
        { "destFilePath",string.Empty }
      };
      var list = new Queue<string>(args);
      var unknowns = new List<string>();
      const string usage = $"Usage: drv {BrightYellow}-d <output file path> -l <drive letter>{Reset}";

      while (list.TryDequeue(out string? param))
      {
        switch (param)
        {
          case "-d":
            if(list.TryDequeue(out string? d))
              options["destFilePath"] = d.Trim();
            break;

          case "-l":
            if (list.TryDequeue(out string? l))
              options["driveLetter"] = l.Trim([':',' ']);
            break;

          default:
            unknowns.Add(param);
            break;
        }
      }
      
      if (unknowns.Count > 0)
      {
        Console.WriteLine("Unknown parameter was given...");
        Console.WriteLine(usage);
        return;
      }
      
      if(string.IsNullOrEmpty(options["destFilePath"]) || string.IsNullOrEmpty(options["destFilePath"]))
      {
        Console.WriteLine(usage);
        return;
      }
        
      if (!Regex.Match(options["driveLetter"] ?? "", @"^[A-Za-z]$").Success)
      {
        Console.WriteLine("Drive letter must be one character");
        return;
      }

      try {
        CheckFileExistsAndPrompt(options["destFilePath"]);

        var makeISO = new MakeISO(options["destFilePath"]);

        makeISO.copyStart += path => {
          Console.WriteLine($"出力先: {path}");
        };
        makeISO.readDone += (count, total) => {
          string p = ((decimal)count / total * 100).ToString("F2");
          Console.Write($"\rコピー中: {count}/{total}({p}%)");
        };
        makeISO.copyDone += () => {
          Console.WriteLine("\nコピー完了");
        };

        await makeISO.Copy(options["driveLetter"], BUFFER_SIZE);
      } catch (Exception e) {
        Console.WriteLine(e.Message);
      }
    }

    // command dir2iso
    // ------------------------------------------------------------------------
    private static async Task dir2iso(string[] args)
    {
      Dictionary<string,string> options = new () {
        { "srcDirPath",string.Empty },
        { "destFilePath",string.Empty },
        { "volumeLabel",string.Empty }
      };
      var list = new Queue<string>(args);
      var unknowns = new List<string>();
      const string usage = $"Usage: dir {BrightYellow}-s <source directory path to make iso>{Reset} {BrightBlue}[ -d <output file path>] [ -v <volume name> ]{Reset}";

      while (list.TryDequeue(out string? param))
      {
        switch (param)
        {
          case "-s":
            if(list.TryDequeue(out string? s))
              options["srcDirPath"] = s.Trim();
            break;

          case "-d":
            if(list.TryDequeue(out string? d))
              options["destFilePath"] = d.Trim();
            break;

          case "-v":
            if (list.TryDequeue(out string? v))
              options["volumeLabel"] = v.Trim();
            break;

          default:
            unknowns.Add(param);
            break;
        }
      }

      if (unknowns.Count > 0)
      {
        Console.WriteLine("Unknown parameter was given...");
        Console.WriteLine(usage);
        return;
      }

      options.TryGetValue("srcDirPath", out string? src);
      if (string.IsNullOrEmpty(src))
      {
        Console.WriteLine("No specified source directory path.");
        Console.WriteLine(usage);
        return;
      }

      options.TryGetValue("destFilePath", out string? dest);
      if (string.IsNullOrEmpty(dest))
      {
        options["destFilePath"] = Path.Combine(
          Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
          $"{DateTime.Now.ToString("yyyy/MM/dd_HH:mm")}.iso"
        );
        Console.WriteLine("Destination file path not specified. Set destination path to your Documents folder");
      }

      options.TryGetValue("volumeName", out string? volumeName);
      if (string.IsNullOrEmpty(volumeName))
      {
        options["volumeName"] = DateTime.Now.ToString("yyyy/MM/dd_HH:mm");
        Console.WriteLine("Volume name specified. Set volume name to text based on current date time");
      }

      try
      {
        CheckFileExistsAndPrompt(options["destFilePath"]);

        var mi = new MakeISO(options["destFilePath"]);

        Console.WriteLine("ISOファイルを生成しています...");

        if (await Task.Run(() => mi.Make(options["srcDirPath"],options["volumeName"])))
          Console.WriteLine($"{options["destFilePath"]}:出力しました。");
        else
          Console.Error.WriteLine($"{options["destFilePath"]}:出力に失敗しました。");
      }
      catch (Exception e)
      {
        Console.WriteLine(e.Message);
      }
    }

    // check existing output path if exists, throw exception
    // ------------------------------------------------------------------------
    private static void CheckFileExistsAndPrompt(string path)
    {
      if (File.Exists(path))
      {
        ConsoleKeyInfo cki;
        Console.WriteLine($"{path}が既に存在しています。続行すると上書きされ元に戻せません。");
        Console.Write("続行しますか？：はい[y] ／ いいえ[N]");

        do
        {
          cki = Console.ReadKey(true);
          if (cki.Key == ConsoleKey.N || cki.Key == ConsoleKey.Enter)
          {
            Console.WriteLine("");
            throw new Exception("処理を中断しました。");
          }

        } while (cki.Key != ConsoleKey.Y);

        Console.WriteLine("");
      }
    }

  }
}
