namespace DTOs
{
    // Returned by GET and POST api/Order.
    public record OrderItemDTO(string ProductName, int Quantity, int Price);
    public record OrderDTO(int Id, DateOnly Date, int Sum, string UserName, List<OrderItemDTO> Items);

    // Sent by the client to POST api/Order. The server sets the date and calculates the sum.
    public record OrderItemPostDTO(int ProductId, int Quantity);
    public record OrderPostDTO(int UserId, List<OrderItemPostDTO> Items);
}
