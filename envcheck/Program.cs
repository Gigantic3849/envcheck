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
            try
            {
                var file = FileReader.ReadFile(args[0]);
                var envFile = EnvParser.ParseEnv(file);
                Console.WriteLine($"{envFile.Entries.Count} entries parsed");
                Checker.Check(envFile);
            }
            catch (UnauthorizedAccessException ex)
            {
                return 2;
            }
            catch (IOException)
            {
                return 2;
            }
            
            return 0;
        }
    }
}