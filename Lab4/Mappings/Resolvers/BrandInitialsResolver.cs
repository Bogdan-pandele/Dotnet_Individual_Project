using AutoMapper;
using Lab4.DTOs;
using Lab4.Features;

namespace Lab4.Mappings.Resolvers;

public class BrandInitialsResolver : IValueResolver<Product, ProductProFileDto, string>
{
    public string Resolve(Product source, ProductProFileDto dto, string destMember, ResolutionContext context)
    {
        if (string.IsNullOrEmpty(source.Brand))
        {
            return "?";
        }
        
        var words = source.Brand.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 1)
        {
            return words[0][0].ToString().ToUpper();
        }
        
        return $"{words[0][0]}{words[0][1]}".ToUpper();
    }
}