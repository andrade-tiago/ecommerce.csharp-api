namespace WebApi.DTOs.Products.CreateProduct;

public record CreateProductRequestBody
(
    string Name,
    decimal UnitPrice,
    int Stock
);
