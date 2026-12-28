using static mkiso.AnsiStyle;

namespace mkiso
{
  internal partial class Program
  {
    // command drv2iso
    // ------------------------------------------------------------------------
    private static async Task Drive(string[] args)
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


  }
}
