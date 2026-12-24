using envcheck;
using envcheck.Enums;
using envcheck.Models;
using Xunit;

public class ParserTests
{
    [Fact]
    public void ValidLine_ParsesKeyAndValue()
    {
        var env = EnvParser.ParseEnv(new[] { "DB_HOST=localhost" }, "test.env");
        var entry = env.Entries.Single(e => e.Key == "DB_HOST");
        Assert.Equal("localhost", entry.Value);
    }

    [Fact]
    public void BlankAndComment_AreFlaggedNotValid()
    {
        var env = EnvParser.ParseEnv(new[] { "", "# comment", "A=1" }, "test.env");
        Assert.Contains(env.Entries, e => e.IsBlank);
        Assert.Contains(env.Entries, e => e.IsComment);
        Assert.Single(env.Entries, e => e.Key == "A");
    }

    [Fact]
    public void MissingValue_IsMalformedFinding()
    {
        var env = EnvParser.ParseEnv(new[] { "API_KEY=" }, "test.env");
        Assert.Contains(env.Findings, f => f.Category == Category.Malformed);
    }

    [Fact]
    public void LineNumbers_ArePhysicalLines()
    {
        var env = EnvParser.ParseEnv(new[] { "# c", "", "A=1" }, "test.env");
        Assert.Equal(3, env.Entries.Single(e => e.Key == "A").LineNumber);
    }

    [Fact]
    public void QuotedValue_QuotesStripped()
    {
        var env = EnvParser.ParseEnv(new[] { "APP_NAME=\"my service\"" }, "test.env");
        Assert.Equal("my service", env.Entries.Single(e => e.Key == "APP_NAME").Value);
    }

    [Fact]
    public void NoSeparator_IsMalformed()
    {
        var env = EnvParser.ParseEnv(new[] { "BAD_LINE" }, "test.env");
        Assert.Contains(env.Findings, f => f.Category == Category.Malformed);
    }
}