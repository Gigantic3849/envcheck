using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace envcheck.Models
{

    internal class EnvFile
    {
        public string Name { get; set; }
        public readonly List<EnvDataEntry> EnvLineEntries = new List<EnvDataEntry>();
        
        public void AddEntry(string name, string value, int Line)
        {
            EnvLineEntries.Add(new EnvDataEntry { Name = name, Value = value, LineNumber = Line });
        }
    }
}
