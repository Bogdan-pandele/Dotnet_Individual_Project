namespace Lab4.Features;

public record Product(
    Guid Id,
    string Name,
    string Brand,
    string SKU,
    ProductCategory Category,
    decimal Price,
    DateTime ReleaseDate,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    string? ImageUrl,
    bool IsAvailable,
    int StockQuantity = 0
);