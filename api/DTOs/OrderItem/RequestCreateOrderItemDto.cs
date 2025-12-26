namespace Api.DTOs.OrderItem;

public record RequestCreateOrderItemDto(
    long ProductId,
    int Quantity
);

