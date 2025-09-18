using LibraryAPI.Answer;
using LibraryAPI.Dtos;
using LibraryAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Services;

public class Account
{
    private readonly ApplicationDbContext _context;
    private readonly GeneratorJwt _generatorJwt;
    
    public Account(ApplicationDbContext context, GeneratorJwt generatorJwt)
    {
        _context = context;
        _generatorJwt = generatorJwt;
    }
    public async Task<AccountInfo> Register(Register register)
    {
            if (await _context.Users.AnyAsync(c=>c.Email == register.Email))
            {
                return new AccountInfo();
            }
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(register.Password);
            var user = new User
            {
                UserName = register.UserName,
                PasswordHash = hashedPassword,
                Email = register.Email,
            };
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var model =  await _context.Roles.SingleOrDefaultAsync(r => r.Name == "User");
            if (model == null)
            {
                return new AccountInfo();
            }

            var userRole = new UserRole
            {
                UserId = user.Id,
                RoleId = model.Id
            };
            await _context.UserRole.AddAsync(userRole);
            await _context.SaveChangesAsync();
            var roles = await _context.UserRole.Where(ur=>ur.UserId == user.Id).Select(ur => ur.Role.Name)
                .ToListAsync();
            var answer = new AccountInfo
            {
                Username = user.UserName,
                Email = user.Email,
                Roles = roles
            };
            return answer;
    }

    public async Task<ServiceAnswer> Login(Login login)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == login.Email);
        if (user == null)
        {
            return (new ServiceAnswer
            {
                Success = false,
                Massage = "Такой пользователь не найден"
            });
        }

        if (!BCrypt.Net.BCrypt.Verify(login.Password, user.PasswordHash))
        {
            return (new ServiceAnswer{
                Success = false,
                Massage = "Неправильный пароль"
            }); 
        }

        return (new ServiceAnswer
        {
            Success = true,
            Token = _generatorJwt.GenerateJwtToken(user)
        });
    }
}