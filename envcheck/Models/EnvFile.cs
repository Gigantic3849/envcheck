using envcheck.Enums;

namespace envcheck.Models
{

    internal class EnvFile
    {
        public string Name { get; init; } = "";
        private readonly List<EnvDataEntry> _entries = new();
        public IReadOnlyList<EnvDataEntry> Entries => _entries;

        private readonly List<Finding> _findings = new();
        public IReadOnlyList<Finding> Findings => _findings;
        private int Count { get; set; } = 0;

        public void AddEntry(string? key, string value, bool isComment = false, bool isBlank = false)
        {
            _entries.Add(new EnvDataEntry
            {
                Key = key,
                Value = value,
                LineNumber = Count,
                IsComment = isComment,
                IsBlank = isBlank
            });
            Count++;
        }
        public void AddFinding(string key, int lineNumber, Severity severity, Category category, string? detail = null)
        {
            _findings.Add(new Finding
            {
                Key = key,
                Severity = severity,
                Category = category,
                Detail = detail,
                LineNumber = lineNumber,

            });
        }
        public int GetCount() => Count;

    }
}
