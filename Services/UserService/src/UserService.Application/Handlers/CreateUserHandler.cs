using AutoMapper;
using MediatR;
using UserService.Domain.Entities;  

namespace UserService.Application.Handlers;
public class CreateUserHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public CreateUserHandler(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {

        if (await _userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
        {
            throw new Exception("User with the given email already exists.");
        }

        var user = new User
        {
            AccountType = request.AccountType,
            Email = request.Email,
            Firstname = request.Firstname,
            Lastname = request.Lastname,
            PhoneNumber = request.PhoneNumber,
            PasswordHash = HashPassword(request.PasswordHash),
            CreatedAt = DateTime.UtcNow
        };

        if (request.AccountType == AccountType.Company)
        {
            user.CompanyName = request.CompanyName;
            user.Role = request.Role;
            user.CompanyAddress = new Address
            {
                Country = request.CompanyAddress.Country,
                City = request.CompanyAddress.City,
                street = request.CompanyAddress.street
            };
        }
        else
        {
            user.PersonalAddress = new Address
            {
                Country = request.PersonalAddress.Country,
                City = request.PersonalAddress.City,
                street = request.PersonalAddress.street
            };
        }

        await _userRepository.AddUserAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);
        return _mapper.Map<UserDto>(user);
    }

    private string HashPassword(string password)
    {
        // Implement a proper password hashing mechanism here
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
    }
}