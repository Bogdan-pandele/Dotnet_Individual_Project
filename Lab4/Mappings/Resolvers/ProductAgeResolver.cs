using AutoMapper;
using Lab4.DTOs;
using Lab4.Features;

namespace Lab4.Mappings.Resolvers;

public class ProductAgeResolver : IValueResolver<Product, ProductProFileDto, string>
{
    public string Resolve(Product source, ProductProFileDto dto, string destMember, ResolutionContext context)
    {
        var days = (DateTime.UtcNow - source.ReleaseDate).TotalDays;
        switch (days)
        {
            case < 30:
                return "New Release";
            case < 365:
                var months = (int)(days / 30);
                return $"{months} months old";
            case < 1825:
                var years = (int) (days / 365);
                return $"{years} years old";
            case 1825:
                return "Classic";
            default:
                return "Old";   
        }
    }
}