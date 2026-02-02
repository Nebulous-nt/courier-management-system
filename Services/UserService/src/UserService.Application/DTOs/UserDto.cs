using Microsoft.AspNetCore.Identity;
using UserService.Domain.Entities;
public record UserDto
(
    Guid Id,
    string Firstname,
    string Lastname,
    string Email,
    string PhoneNumber,
    Address PersonalAddress,
    Address? CompanyAddress,
    DateTime CreatedAt,
    string? CompanyName,
    string? Role,
    AccountType AccountType,
    string PasswordHash
);