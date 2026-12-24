namespace envcheck.Models
{
    internal class EnvDataEntry
    {
        public string? Key { get; init; }
        public string Value { get; init; } = "";
        public int LineNumber { get; init; } = 0;
        public bool IsComment { get; init; } = false;
        public bool IsBlank { get; init; } = false;
        public bool IsMalformed  => Key == null && !IsComment && !IsBlank;
    }
}
