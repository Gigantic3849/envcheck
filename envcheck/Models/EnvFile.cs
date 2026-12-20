using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace envcheck.Models
{

    internal class EnvFile
    {
        public string Name { get; init; }
        private List<EnvDataEntry> _entries { get; } = new();
        public IReadOnlyList<EnvDataEntry> Entries => _entries;
        public int Count { get; set; } = 0;
        
        public void AddEntry(string name, string value, int Line)
        {
            _entries.Add(new EnvDataEntry { Name = name, Value = value, LineNumber = Line });
        }
    }
}
