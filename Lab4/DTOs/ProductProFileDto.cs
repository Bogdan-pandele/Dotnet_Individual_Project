namespace Lab4.DTOs;

public record ProductProFileDto(
    Guid Id,
    string Name,
    string Brand,
    string SKU,
    string CategoryDisplayName,
    decimal Price,
    string FormattedPrice,
    DateTime ReleaseDate,
    DateTime CreatedAt,
    string ImageUrl,
    bool IsAvailable,
    int StockQuantity,
    string ProductAge,
    string BrandInitials,
    string AvailabilityStatus
);