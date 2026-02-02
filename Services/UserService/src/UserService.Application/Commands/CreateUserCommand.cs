using MediatR;
using UserService.Domain.Entities;  
public record CreateUserCommand(
    string Firstname,
    string Lastname,
    string Email,
    string PhoneNumber,
    Address PersonalAddress,
    Address CompanyAddress,
    AccountType AccountType,
    string PasswordHash,
    string? CompanyName,
    string? Role
    
) : IRequest<UserDto>;