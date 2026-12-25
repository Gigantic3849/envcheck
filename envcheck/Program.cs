using envcheck.Enums;
using envcheck.Models;
using System.Reflection;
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
                Console.Error.WriteLine("envcheck <file> [--template <path>] [--json] (+ -h for help)");
                return 2;
            }
            
            if (args[0] == "--version")
            {
                PrintVersion();
                return 0;
            }

            if (args[0] == "--help" || args[0] == "-h")
            {
                PrintHelp();
                return 0;
            }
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



            if (!File.Exists(args[0]))
            {
                Console.Error.WriteLine($"error: file not found: {args[0]}");
                return 2;
            }

            if (templatePath is not null && !File.Exists(templatePath))
            {
                Console.Error.WriteLine($"error: template not found {templatePath}");
                return 2;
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
                    Converters = { new JsonStringEnumConverter() },
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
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
        private static void PrintHelp()
        {
            Console.WriteLine("""
        envcheck — validate a .env file

        Usage:
          envcheck <file> [--template <path>] [--json]

        Arguments:
          <file>             the .env file to validate

        Options:
          --template <path>  compare against a .env.example template
                             (reports missing / extra / changed keys)
          --json             output a machine-readable JSON report
          -h, --help         show this help and exit
          --version          show version and exit

        Checks:
          empty values, duplicate keys, malformed lines,
          live secrets, placeholder secrets, missing/extra/changed keys

        Exit codes:
          0  clean (no Error findings)
          1  one or more Error findings
          2  usage error (bad arguments, file not found)
        """);
        }
        private static void PrintVersion()
        {
            var version = typeof(Program).Assembly
                   .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
                   ?? typeof(Program).Assembly.GetName().Version?.ToString()
                   ?? "unknown";
            Console.WriteLine($"envcheck {version}");
        }
    }
}