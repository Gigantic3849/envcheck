
namespace envcheck
{
    internal class FileReader
    {

        public static string[] ReadFile(string FilePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(FilePath);
            return File.ReadAllLines(FilePath);  
            }
        }
    }

