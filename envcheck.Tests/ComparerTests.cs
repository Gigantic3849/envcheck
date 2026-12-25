using envcheck;
using envcheck.Enums;
using Xunit;

public class ComparerTests
{
    [Fact]
    public void MissingKey_ProducesMissingError()
    {
        var actual = EnvParser.ParseEnv(new[] { "A=1" }, "a.env");
        var template = EnvParser.ParseEnv(new[] { "A=1", "B=2" }, "t.env");
        Comparer.Compare(actual, template);
        Assert.Contains(actual.Findings, f => f.Category == Category.Missing && f.Key == "B" && f.Severity == Severity.Error);
    }

    [Fact]
    public void ExtraKey_ProducesExtraWarning()
    {
        var actual = EnvParser.ParseEnv(new[] { "A=1", "X=9" }, "a.env");
        var template = EnvParser.ParseEnv(new[] { "A=1" }, "t.env");
        Comparer.Compare(actual, template);
        Assert.Contains(actual.Findings, f => f.Category == Category.Extra && f.Key == "X" && f.Severity == Severity.Warning);
    }

    [Fact]
    public void ChangedValue_ProducesChangedInfo()
    {
        var actual = EnvParser.ParseEnv(new[] { "A=prod" }, "a.env");
        var template = EnvParser.ParseEnv(new[] { "A=dev" }, "t.env");
        Comparer.Compare(actual, template);
        Assert.Contains(actual.Findings, f => f.Category == Category.Changed && f.Severity == Severity.Info);
    }

    [Fact]
    public void Identical_ProducesNoCompareFindings()
    {
        var actual = EnvParser.ParseEnv(new[] { "A=1" }, "a.env");
        var template = EnvParser.ParseEnv(new[] { "A=1" }, "t.env");
        Comparer.Compare(actual, template);
        Assert.DoesNotContain(actual.Findings, f =>
            f.Category == Category.Missing || f.Category == Category.Extra || f.Category == Category.Changed);
    }

    [Fact]
    public void Missing_UsesTemplateLineNumber()
    {
        var actual = EnvParser.ParseEnv(new[] { "A=1" }, "a.env");
        var template = EnvParser.ParseEnv(new[] { "A=1", "", "B=2" }, "t.env");  // B on line 3
        Comparer.Compare(actual, template);
        Assert.Equal(3, actual.Findings.Single(f => f.Category == Category.Missing && f.Key == "B").LineNumber);
    }
}