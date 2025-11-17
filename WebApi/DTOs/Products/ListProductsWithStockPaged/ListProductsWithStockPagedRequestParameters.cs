namespace WebApi.DTOs.Products.ListProductsWithStockPaged;

public record ListProductsWithStockPagedRequestParameters
(
    int PageSize,
    int PageNumber
);
