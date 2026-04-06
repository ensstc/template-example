namespace BankingSystem.Shared.Messaging;

public static class MessagingConstants
{
    public const string DefaultDlqSuffix = "-dlq";
    
    public static string FormatDlqTopic(string topicName)
    {
        return $"{topicName}{DefaultDlqSuffix}";
    }
}
