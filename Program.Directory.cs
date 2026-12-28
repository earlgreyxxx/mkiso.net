using static mkiso.AnsiStyle;

namespace mkiso
{
  internal partial class Program
  {
    // command dir2iso
    // ------------------------------------------------------------------------
    private static async Task Directory(string[] args)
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

  }
}
