public class Order
{
    public int Id { get; set; }
    public string? Title { get; set; } // название проекта
    public string? Customer { get; set; } // заказчик
    public int? EmployeeId { get; set; } // исполнитель (сотрудник)
}