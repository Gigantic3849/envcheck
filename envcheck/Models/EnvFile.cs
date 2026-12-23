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
        private readonly List<EnvDataEntry> _entries = new();
        public IReadOnlyList<EnvDataEntry> Entries => _entries;
        private int Count { get; set; } = 0;
        public void AddEntry(string name, string value, int Line)
        {
            _entries.Add(new EnvDataEntry { Name = name, Value = value, LineNumber = Line });
            Count++;
        }
        public int GetCount() => Count;

    }
}
