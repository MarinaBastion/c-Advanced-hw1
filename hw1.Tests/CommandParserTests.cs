using System.Text;

namespace hw1.Tests;

public class CommandParserTests
{
    [Fact]
    public void Parse_SetCommand_ReturnsCommandKeyAndValue()
    {
        byte[] data = Encoding.UTF8.GetBytes("SET name Alice");

        var result = CommandParser.Parse(data);

        Assert.Equal("SET", Encoding.UTF8.GetString(result.Command));
        Assert.Equal("name", Encoding.UTF8.GetString(result.Key));
        Assert.Equal("Alice", Encoding.UTF8.GetString(result.Value));
    }

    [Fact]
    public void Parse_GetCommand_ReturnsCommandKeyAndEmptyValue()
    {
        byte[] data = Encoding.UTF8.GetBytes("GET name");

        var result = CommandParser.Parse(data);

        Assert.Equal("GET", Encoding.UTF8.GetString(result.Command));
        Assert.Equal("name", Encoding.UTF8.GetString(result.Key));
        Assert.True(result.Value.IsEmpty);
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("SET")]
    [InlineData("GET   ")]
    [InlineData("SET   ")]
    public void Parse_CommandWithoutKey_ReturnsEmptyResult(string input)
    {
        byte[] data = Encoding.UTF8.GetBytes(input);

        var result = CommandParser.Parse(data);

        Assert.True(result.Command.IsEmpty);
        Assert.True(result.Key.IsEmpty);
        Assert.True(result.Value.IsEmpty);
    }

    [Theory]
    [InlineData("SET   name    Alice", "SET", "name", "Alice")]
    [InlineData("GET    name", "GET", "name", "")]
    public void Parse_CommandWithExtraSpaces_IgnoresExtraSeparators(
        string input, string expectedCommand, string expectedKey, string expectedValue)
    {
        byte[] data = Encoding.UTF8.GetBytes(input);

        var result = CommandParser.Parse(data);

        Assert.Equal(expectedCommand, Encoding.UTF8.GetString(result.Command));
        Assert.Equal(expectedKey, Encoding.UTF8.GetString(result.Key));
        Assert.Equal(expectedValue, Encoding.UTF8.GetString(result.Value));
    }
}
