using System.ComponentModel;
using System.Net.Sockets;

namespace UserService.Domain.Entities;
public enum AccountType
{
    Personal,
    Company
}
public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public AccountType AccountType { get; set; }
    public string? Email { get; set; }
    public string Firstname { get; set; } = null!;
    public string Lastname { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string Address { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    // Authentication(delegated to keycloak) 
    public String PasswordHash { get; set; } = null!;
    
    public Address? PersonalAddress { get; set; }

    //Company specific fields
    public string? CompanyName { get; set; }
    public string? Role { get; set; }
    public Address? CompanyAddress { get; set; }
    
}

    public class Address{
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? street { get; set; }
    }