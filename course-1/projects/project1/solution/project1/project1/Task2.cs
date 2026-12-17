class Employee
{
    public Employee(string name, decimal salary)
    {
        Name = name;
        BaseSalary = salary;
    }

    public string Name { get; set; }
    public decimal BaseSalary { get; set; }

    public virtual decimal GetSalary()
    {
        return BaseSalary;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"{Name},зарплата: {GetSalary()} р");
    }
}

class Manager : Employee
{
    public Manager(string name, decimal salary) : base(name, salary) { }
    public override decimal GetSalary()
    {
        return BaseSalary * 1.5m;
    }
}
class Developer : Employee
{
    public Developer(string name, decimal salary) : base(name, salary) { }

    public override decimal GetSalary()
    {
        return BaseSalary * 1.2m;
    }
}
