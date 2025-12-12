using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using UserService.Application.Interfaces;
using UserService.Infrastructure.Data;
using System.Net.Http.Headers;
using UserService.Application.Models;

namespace UserService.Infrastructure.Repositories
{
    public class UserRepository :IUserRepository
    {
        private readonly AppDbContext _appDbContext;
        public UserRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _appDbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task<User> CreateUserAsync(User user)
        {
            _appDbContext.Users.Add(user);
            await _appDbContext.SaveChangesAsync();
            return user;
        }
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _appDbContext.Users.ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _appDbContext.Users.FirstOrDefaultAsync(u => u.Id ==id);
        }

        public async Task<PagedResult<User>> GetUsersAsync(UserQueryParams queryParams)
        {
            var query = _appDbContext.Users.AsQueryable();
                    // Apply filtering
                    if (!string.IsNullOrEmpty(queryParams.Search))
                    {
                        query = query.Where(u => u.FirstName.Contains(queryParams.Search) || u.Email.Contains(queryParams.Search));
                    }
                    // Get total count before pagination
                    var totalCount = await query.CountAsync();
            query = queryParams.SortBy?.ToLower() switch
            {
                "name" => query.OrderBy(u => u.FirstName),
                "name_desc" => query.OrderByDescending(u => u.FirstName),
                "email" => query.OrderBy(u => u.Email),
                "email_desc" => query.OrderByDescending(u => u.Email),
            };
            // Apply pagination
            var users = await query
                        .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                        .Take(queryParams.PageSize)
                        .ToListAsync();
            return new PagedResult<User>(
                    users,
                    totalCount,
                    queryParams.PageNumber,
                    queryParams.PageSize
                    );
        }
    }
}
