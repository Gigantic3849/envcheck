using envcheck;
using envcheck.Enums;
using envcheck.Models;
using Xunit;

public class CheckerTests
{
    [Fact]
    public void DuplicateKey_ProducesDuplicateFinding()
    {
        var env = EnvParser.ParseEnv(new[] { "A=1", "A=2" }, "test.env");
        Checker.Check(env);
        Assert.Contains(env.Findings, f => f.Category == Category.Duplicate);
    }

    [Fact]
    public void EmptyQuotedValue_ProducesEmptyError()
    {
        var env = EnvParser.ParseEnv(new[] { "API_KEY=\"\"" }, "test.env");
        Checker.Check(env);
        Assert.Contains(env.Findings, f => f.Category == Category.Empty && f.Severity == Severity.Error);
    }

    [Fact]
    public void LiveSecret_ProducesSensitiveError()
    {
        var env = EnvParser.ParseEnv(new[] { "STRIPE_API_KEY=sk_live_abcdefghijklmnop1234" }, "test.env");
        Checker.Check(env);
        Assert.Contains(env.Findings, f => f.Category == Category.Sensitive && f.Severity == Severity.Error);
    }

    [Fact]
    public void Placeholder_ProducesSensitiveWarning()
    {
        var env = EnvParser.ParseEnv(new[] { "DB_PASSWORD=changeme" }, "test.env");
        Checker.Check(env);
        Assert.Contains(env.Findings, f => f.Category == Category.Sensitive && f.Severity == Severity.Warning);
    }

    [Fact]
    public void EmptyFile_ProducesEmptyError()
    {
        var env = EnvParser.ParseEnv(new[] { "", "# only a comment" }, "test.env");
        Checker.Check(env);
        Assert.Contains(env.Findings, f => f.Category == Category.Empty && f.Severity == Severity.Error);
    }

    [Fact]
    public void BlankAndCommentEntries_AreNotChecked()
    {
        var env = EnvParser.ParseEnv(new[] { "", "# c", "A=1" }, "test.env");
        Checker.Check(env);
        Assert.DoesNotContain(env.Findings, f => f.Category == Category.Empty && f.Key == "");
    }
}