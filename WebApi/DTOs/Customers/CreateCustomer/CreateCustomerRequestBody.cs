namespace WebApi.DTOs.Customers.CreateCustomer;

public record CreateCustomerRequestBody
(
    string Name,
    string Email,
    string Password,
    DateOnly Birth
);
