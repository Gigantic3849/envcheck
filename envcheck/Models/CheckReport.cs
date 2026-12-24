using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace envcheck.Models
{
    internal class CheckReport
    {
        public required string FileName { get; init; }
        public List<Finding> Findings { get; init; } = new();
        public int ErrorCount { get; init; }
        public int WarningCount { get; init; }

    }
}
