using envcheck.Enums;

namespace envcheck.Models
{
    internal class Finding
    {
        public string Key { get; init; } = "";
        public string? Detail { get; init; }
        public Severity Severity { get; init; }
        public Category Category { get; init; }
        public int LineNumber { get; init; }
    }
}
