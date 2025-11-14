using AutoMapper;
using AutoMapper.Execution;
using Lab4.DTOs;
using Lab4.Features;

namespace Lab4.Mappings.Resolvers;

public class PriceFormatterResolver : IValueResolver<Product, ProductProFileDto, string>
{
    public string Resolve(Product source, ProductProFileDto destination, string destMember, ResolutionContext context)
    {
        return source.Price.ToString("C2");
    }
}