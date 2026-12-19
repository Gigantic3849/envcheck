using envcheck.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace envcheck
{
    internal class FileReader
    {
        private static readonly Regex LinePattern = new(
            @"^\s*(?<key>[A-Za-z_][A-Za-z0-9_]*)\s*=\s*(?<value>.*)$",
             RegexOptions.Compiled);
        public static EnvFile ReadFile(string FilePath)
        {
            
            int lineCount = 0;
            var envFile = new EnvFile();
            string[] lines = File.ReadAllLines(FilePath);
            foreach (var line in lines)
            {
                lineCount++;
                string trimmed = line.Trim();
                if (trimmed.Length == 0) continue;
                if (trimmed.StartsWith("#")) continue;

                var m = LinePattern.Match(line);

                if (!m.Success) { continue; }  // malformed -> warning 

                string key = m.Groups["key"].Value;
                string value = m.Groups["value"].Value.Trim();

                envFile.AddEntry(key, value, lineCount);
            }
                return envFile;
            }
        }
    }

