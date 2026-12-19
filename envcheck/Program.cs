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
            var filteredEnvFile = FileReader.ReadFile(args[0]);
            Console.WriteLine($"{filteredEnvFile.EnvLineEntries.Count} entries parsed");
            return 0;
        }
    }
}