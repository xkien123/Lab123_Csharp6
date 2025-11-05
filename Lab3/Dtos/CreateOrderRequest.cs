namespace Lab3.Dtos;

public class CreateOrderRequest
{
    public string CustomerName { get; set; } = string.Empty;
    public List<int> ProductIds { get; set; } = new();
}


