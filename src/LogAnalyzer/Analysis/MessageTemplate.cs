using System.Text;
namespace LogAnalyzer;

/// <summary>
/// Строит шаблоны сообщений, чтобы одинаковые ошибки с разными числами считались вместе.
/// </summary>
public static class MessageTemplate
{
    /// <summary>
    /// Заменяет каждую группу цифр подряд одним знаком #.
    /// </summary>
    /// <param name="message">Текст сообщения из лога.</param>
    /// <returns>Шаблон, например «Order # not found».</returns>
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