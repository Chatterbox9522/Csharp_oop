using System;

class TelegramNotifier : INotifier
{
    public void Send(string message)
    {
        Console.WriteLine("Telegram: " + message);
    }
}
