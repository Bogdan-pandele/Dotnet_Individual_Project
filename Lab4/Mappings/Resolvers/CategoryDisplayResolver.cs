using AutoMapper;
using AutoMapper.Execution;
using Lab4.DTOs;
using Lab4.Features;

namespace Lab4.Mappings.Resolvers;

public class CategoryDisplayResolver : IValueResolver<Product, ProductProFileDto, string>
{
    public string Resolve(Product source, ProductProFileDto destination, string destMember, ResolutionContext context)
    {
        return source.Category switch
        {
            ProductCategory.Electronics => "Electronics & Technology",
            ProductCategory.Clothing => "Clothing & Fashion",
            ProductCategory.Books => "Books & Media",
            ProductCategory.Home => "Home & Garden",
            _ => "Uncategorized"
        };
        
    }
}