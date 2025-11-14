using AutoMapper;
using Lab4.DTOs;
using Lab4.Features;
using Lab4.Mappings.Resolvers;

namespace Lab4.Mappings;

public class AdvancedProductMappingProfile : Profile
{
    public AdvancedProductMappingProfile() {
        CreateMap<CreateProductProfileRequest, Product>()
            .ConstructUsing(src => new Product(
                Guid.NewGuid(),                     
                src.Name,
                src.Brand,
                src.SKU,
                src.Category,
                src.Price,
                src.ReleaseDate,
                DateTime.UtcNow,
                null,
                src.ImageUrl,
                src.StockQuantity > 0,
                src.StockQuantity
                ));

        CreateMap<Product, ProductProFileDto>()
            .ForMember(dest => dest.CategoryDisplayName, opt => opt.MapFrom<CategoryDisplayResolver>())
            .ForMember(dest => dest.FormattedPrice, opt => opt.MapFrom<PriceFormatterResolver>())
            .ForMember(dest => dest.ProductAge, opt => opt.MapFrom<ProductAgeResolver>())
            .ForMember(dest => dest.BrandInitials, opt => opt.MapFrom<BrandInitialsResolver>())
            .ForMember(dest => dest.AvailabilityStatus, opt => opt.MapFrom<AvailabilityStatusResolver>())
            .ForMember(dest => dest.ImageUrl, opt =>
                opt.MapFrom(src => src.Category == ProductCategory.Home ? null : src.ImageUrl))
            .ForMember(dest => dest.Price, opt =>
                opt.MapFrom(src => src.Category == ProductCategory.Home ? src.Price * 0.9m : src.Price));
    }
}