using System;

public class MyApplicationDTO
{
    public int ApplicationId { get; set; }
    public int OrderId { get; set; }
    public string OrderTitle { get; set; }
    public decimal Budget { get; set; }
    public string Status { get; set; }
    public DateTime AppliedAt { get; set; }
    public string Type { get; set; } // Добавьте это свойство
}