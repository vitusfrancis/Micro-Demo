using AutoMapper;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserService.Application.DTOs;
using UserService.Application.Exceptions;
using UserService.Application.Interfaces;
using UserService.Domain.Entities;
//using UserService.infrastructure.Data;
namespace UserService.Infrastructure.Services
{
    public class UserServiceImpl : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateUserDto> _validator;
        //private readonly appdbcontext _userRepository;
        public UserServiceImpl( IUserRepository userRepository,IMapper mapper,IValidator<CreateUserDto> validator)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _validator = validator;
        }
        public async Task<int> RegisterUserAsync(CreateUserDto createUserDto)
        {
            var validatedResult = await _validator.ValidateAsync(createUserDto);
            if (!validatedResult.IsValid)
            {
                throw new ValidationException(validatedResult.Errors);
            }
            var user=_mapper.Map<User>(createUserDto);
            var existingUser = await _userRepository.GetByEmailAsync(user.Email);
            if (existingUser != null)
            {
                throw new InvalidOperationException("User with this email already exists.");
            }
            return user.Id;
        }
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _userRepository.GetByEmailAsync(email);
        }
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllUsersAsync();
        }
        public async Task<UserDto> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
            {
                throw new UserNotFoundException(id);
            }
            return _mapper.Map<UserDto>(user);
        }

        //public async Task<PagedResultDto<UserDto>> GetUsersAsync(UserQueryParamsDto queryParamsDto)
        //{
             

        //    var result=await _userRepository.GetUsersAsync();
        //    return new PagedResultDto<UserDto>
        //    {
        //        Items = userDtos,
        //        TotalCount = pagedResult.TotalCount
        //    };
        //}
    }
}
