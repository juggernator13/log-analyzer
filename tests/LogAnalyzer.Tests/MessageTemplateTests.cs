namespace LogAnalyzer.Tests;

public class MessageTemplateTests
{
    [Theory]
    [InlineData("User 42 not found", "User # not found")]
    [InlineData("42 users", "# users")]
    [InlineData("retry 3", "retry #")]
    [InlineData("Order 91205 item 7", "Order # item #")]
    [InlineData("no digits", "no digits")]
    [InlineData("", "")]
    public void PrepareMessage_ReplacesNumbersWithHash(string input, string expected)
    {
        var preparedMessage = MessageTemaplate.PrepareMessage(input); // замените на имя вашего класса

        Assert.Equal(expected, preparedMessage);
    }
}