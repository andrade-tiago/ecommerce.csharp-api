namespace WebApi.DTOs.Auth.GetAccessToken;

public record GetAccessTokenRequestBody
(
    string Email,
    string Password
);
