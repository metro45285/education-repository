class BankAccount
{
    public string Owner {  get; set; }
    public decimal Balance { get; set; }
    public BankAccount(string owner, decimal balance)
    {
        Owner = owner;
        Balance = balance;
    }
    public decimal Deposit(decimal sum)
    {
        Console.WriteLine($"Пополнение счета на {sum} р");
        return Balance += sum;
    }
    public bool Withdraw(decimal sum)
    {
        if (Balance < sum)
        {
            Console.WriteLine("Недостаточно средств");
            return false;
        }
        else
        {
            Console.WriteLine($"Снимаем со счета {sum} р");
            Balance -= sum;
            return true;
        }
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Владелец: {Owner}, баланс: {Balance} р");
    }
}
