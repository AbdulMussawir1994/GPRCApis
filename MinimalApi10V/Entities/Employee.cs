namespace MinimalApi10V.Entities;

public class Employee
{
    public long Id { get; private set; }
    public string FirstName { get; private set; } = "";
    public string LastName { get; private set; } = "";
    public string Email { get; private set; } = "";
    public string Position { get; private set; } = "";
    public decimal Salary { get; private set; }

    public Employee() { } // EF

    public Employee(string firstName, string lastName, string email, string position, decimal salary)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Position = position;
        Salary = salary;
    }

    public void Update(string firstName, string lastName, string email, string position, decimal salary)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Position = position;
        Salary = salary;
    }
}