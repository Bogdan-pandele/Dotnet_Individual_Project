using AutoMapper;
using Lab4.DTOs;
using Lab4.Features;

namespace Lab4.Mappings.Resolvers;

public class AvailabilityStatusResolver : IValueResolver<Product, ProductProFileDto, string>
{
    public string Resolve(Product source, ProductProFileDto dto, string destMember, ResolutionContext context) {

        if (!source.IsAvailable)
        {
            return "Out of stock";
        }
        
        switch (source.StockQuantity)
        {
            case 0:
                return "Unavailable";
            case 1:
                return "Last item";
            case <= 5:
                return "Limited stock";
            default:
                return "In stock";
        }
        
    }
    
}