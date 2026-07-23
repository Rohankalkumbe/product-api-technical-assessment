namespace ProductApi.Application.DTOs;

public class CreateItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class UpdateItemDto
{
    public int Quantity { get; set; }
}