using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserService.Application.DTOs;
using UserService.Domain.Entities;

namespace UserService.Application.Interfaces
{
   public interface IUserService
    {
        Task<int> RegisterUserAsync(CreateUserDto createUserDto);
        Task<User?> GetUserByEmailAsync(string email);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(int id);
    }
}
