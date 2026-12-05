using System.Text;
namespace LogAnalyzer;

public static class MessageTemaplate
{
    public static string PrepareMessage(string message)
    {
        var preparedMessage = new StringBuilder();

        for (int i = 0; i < message.Length; i++)
        {
            if (!char.IsAsciiDigit(message[i]))
            {
                preparedMessage.Append(message[i]);
            }
            else if (char.IsAsciiDigit(message[i]) && i > 0 && !char.IsAsciiDigit(message[i - 1]))
            {
                preparedMessage.Append('#');
            }
            else if (i == 0 && char.IsAsciiDigit(message[i]))
            {
                preparedMessage.Append('#');
            }
        }

        return preparedMessage.ToString();
    }
}