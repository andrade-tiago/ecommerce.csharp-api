namespace WebApi.DTOs.Cart.AddItemToCart;

public record AddItemToCartRequestBody
(
    Guid ProductId,
    int Quantity
);
