public class Employee
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public decimal Payment { get; set; } // оплата за проект
    public string GetFormattedPayment() => Payment.ToString("0.00");
}