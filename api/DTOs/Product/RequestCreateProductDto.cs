using Api.model;

namespace Api.DTOs.Product;

public record RequestCreateProductDto(
    string Name,
    string Description,
    decimal Price,
    int StockQuantity
)
{
    public ProductModel ToProductModel()
    {
        return new ProductModel(Name, Description, Price, StockQuantity);
    }
}
