using System;

class SmsNotifier : INotifier
{
    public void Send(string message)
    {
        Console.WriteLine("SMS: " + message);
    }
}
