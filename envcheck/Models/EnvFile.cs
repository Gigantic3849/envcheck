using envcheck.Enums;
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
        private readonly List<ParsedWarning> _warnings = new();
        public IReadOnlyList<ParsedWarning> Warnings => _warnings;
        private readonly List<Finding> _findings = new();
        public IReadOnlyList<Finding> Findings => _findings;
        public void AddEntry(string? key, string? value)
        {
            _entries.Add(new EnvDataEntry { Key = key, Value = value, LineNumber = Count });
            Count++;
        }
        public void AddWarning(string message)
        {
            _warnings.Add(new ParsedWarning { LineNumber = Count, Message = $"{message} at line: {Count}."});
        }
        public void AddFinding(string key, int lineNumber, Severity severity, Category category, string? detail = null)
        {
            _findings.Add(new Finding
            {
                Key = key,
                Severity = severity,
                Category = category,
                Detail = detail,
                LineNumber = lineNumber
            });
        }
        public int GetCount() => Count;

    }
}
