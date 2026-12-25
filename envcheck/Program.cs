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

            string? filePath = null;
            string? templatePath = null;
            bool json = false;

            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "--json":
                        json = true;
                        break;
                    case "--template":
                        if (i + 1 >= args.Length)
                        {
                            Console.Error.WriteLine("error: --template requires a path");
                            return 2;
                        }
                        templatePath = args[++i];
                        break;
                    default:
                        if (filePath is null) filePath = args[i];
                        else
                        {
                            Console.Error.WriteLine($"error: unexpected argument: {args[i]}");
                            return 2;
                        }
                        break;
                }
            }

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

            if (templatePath is not null && !File.Exists(templatePath))
            {
                Console.Error.WriteLine($"error: template not found {templatePath}");
            }

            EnvFile envFile;

            try
            {
                var file = FileReader.ReadFile(args[0]);

                envFile = EnvParser.ParseEnv(file, args[0]);

                Checker.Check(envFile);

                if (templatePath is not null)
                {
                    var templateFile = FileReader.ReadFile(templatePath);
                    var template = EnvParser.ParseEnv(templateFile, templatePath);
                    Comparer.Compare(envFile, template);
                }
            }

            catch (UnauthorizedAccessException ex)
            {
                Console.Error.WriteLine($"error: unauthorized access: {ex.Message}");
                return 2;
            }

            catch (IOException ex)
            {
                Console.Error.WriteLine($"error: IO: {ex.Message}");
                return 2;
            }

            if (json)
            {
                var report = new CheckReport
                {
                    FileName = envFile.Name,
                    Findings = envFile.Findings.ToList(),
                    ErrorCount = envFile.Findings.Count(f => f.Severity == Severity.Error),
                    WarningCount = envFile.Findings.Count(f => f.Severity == Severity.Warning)
                };

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    Converters = { new JsonStringEnumConverter() }
                };
                Console.WriteLine(JsonSerializer.Serialize(report, options));
            }
            else
            {
                Console.WriteLine(envFile.Name);
                foreach (var f in envFile.Findings)
                    Console.WriteLine($"[{f.Severity}] {f.Category}: {f.Key} (line {f.LineNumber}) {f.Detail}");
            }

            return envFile.Findings.Any(f => f.Severity == Severity.Error) ? 1 : 0;

        }
    }
}