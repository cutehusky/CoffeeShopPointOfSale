using DTO;
using System.Linq;
using System.Collections.Generic;
using Backend.Models;

namespace Backend.Models.DTOMapping;

public class ProductDTOMapper : IDTOMapper<Product, ProductDTO>
{
    public ProductDTO ConvertTo(Product product)
    {
        return new ProductDTO
        {
            ProductId = product.ProductId,
            Category = product.Category,
            Name = product.Name,
            Price = product.Price,
            Description = product.Description,
            ImageUrl = product.ImageUrl,
            EstimatedPrepTime = product.EstimatedPrepTime,
            ProductIngredients = (ICollection<Tuple<Guid, float>>)(product.ProductIngredients?.Select(pi => new ProductIngredientDTO
            {
                IngredientId = pi.IngredientId,
                Quantity = pi.Quantity
            }).ToList())
        };
    }

    public Product ConvertFrom(ProductDTO productDto)
    {
        return new Product
        {
            ProductId = productDto.ProductId,
            Category = productDto.Category,
            Name = productDto.Name ?? "",
            Price = productDto.Price ?? 0,
            Description = productDto.Description,
            ImageUrl = productDto.ImageUrl,
            EstimatedPrepTime = productDto.EstimatedPrepTime ?? 0,
            ProductIngredients = productDto.ProductIngredients?.Select(pi => new Product_Ingredient
            {
                IngredientId = pi.Item1,
                Quantity = pi.Item2
            }).ToList()
        };
    }

    public void CopyTo(Product source, ProductDTO target)
    {
        target.ProductId = source.ProductId;
        target.Category = source.Category;
        target.Name = source.Name;
        target.Price = source.Price;
        target.Description = source.Description;
        target.ImageUrl = source.ImageUrl;
        target.EstimatedPrepTime = source.EstimatedPrepTime;
        target.ProductIngredients = (ICollection<Tuple<Guid, float>>?)(source.ProductIngredients?.Select(pi => new ProductIngredientDTO
        {
            IngredientId = pi.IngredientId,
            Quantity = pi.Quantity
        }).ToList());
    }

    public void CopyFrom(Product source, ProductDTO target)
    {
        source.ProductId = target.ProductId;
        if (target.Category != null)
            source.Category = target.Category;
        if (target.Name != null)
            source.Name = target.Name;
        if (target.Price != null)
            source.Price = target.Price.Value;
        if (target.Description != null)
            source.Description = target.Description;
        if (target.ImageUrl != null)
            source.ImageUrl = target.ImageUrl;
        if (target.EstimatedPrepTime != null)
            source.EstimatedPrepTime = target.EstimatedPrepTime.Value;
        if (target.ProductIngredients != null)
        {
            source.ProductIngredients = target.ProductIngredients.Select(pi => new Product_Ingredient
            {
                IngredientId = pi.Item1,
                Quantity = pi.Item2
            }).ToList();
        }
    }
}
