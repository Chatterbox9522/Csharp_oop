using System;

class BankAccount
{
    public string Owner;
    private decimal _balance;

    public decimal Balance
    {
        get { return _balance; }
        set
        {
            if (value >= 0)
                _balance = value;
        }
    }

    public void AddMoney(decimal money)
    {
        if (money > 0)
            _balance += money;
    }

    public void ShowInfo()
    {
        Console.WriteLine("Владелец: " + Owner + ", на счёте: " + _balance);
    }
}