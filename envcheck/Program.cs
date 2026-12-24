using envcheck.Enums;
using envcheck.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace envcheck 
{ 
    class Program
    {
        public static int Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.Error.WriteLine("usage: envcheck <file>");
                return 2;
            }
            if (!File.Exists(args[0]))
            {
                Console.Error.WriteLine($"error: file not found: {args[0]}");
                return 2;
            }
            envcheck.Models.EnvFile? envFile = null;
            try
            {
                var file = FileReader.ReadFile(args[0]);
                envFile = EnvParser.ParseEnv(file, args[0]);
                
                Checker.Check(envFile);
                if (args.Length > 1 && args[1] == "--json")
                {
                    var report = new CheckReport
                    {
                        FileName = envFile.Name,
                        Findings = envFile.Findings.ToList(),
                        ErrorCount = envFile.Findings.Count(f => f.Severity == Severity.Error),
                        WarningCount = envFile.Findings.Count(f => f.Severity == Severity.Warning)
                    };

                    string json = JsonSerializer.Serialize(report, new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        Converters = { new JsonStringEnumConverter() }
                    });
                    Console.WriteLine(json);
                }
                else
                {
                    Console.WriteLine(envFile.Name);
                    foreach (var f in envFile.Findings)
                        Console.WriteLine($"[{f.Severity}] {f.Category}: {f.Key} (line {f.LineNumber}) {f.Detail}");
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.Error.WriteLine($"error: unauthorized access attempt: {ex.Message}");
                return 2;
            }
            catch (IOException ex)
            {
                Console.Error.WriteLine($"error: IO: {ex.Message}");
                return 2;
            }

            return envFile!.Findings.Any(f => f.Severity == Severity.Error) ? 1 : 0;
        }
    }
}