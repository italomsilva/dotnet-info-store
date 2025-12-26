namespace Api.DTOs.Product;

public record RequestUpdateProductDto(
    string? Name,
    string? Description,
    decimal? Price,
    int? StockQuantity
);
