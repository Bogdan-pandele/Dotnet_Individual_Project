using Lab4.ValidationAttributes;

namespace Lab4.Features;

public record CreateProductProfileRequest
(
    string Name,
    string Brand,
    string SKU,
    ProductCategory Category,
    decimal Price,
    DateTime ReleaseDate,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    string? ImageUrl,
    int StockQuantity = 1
);