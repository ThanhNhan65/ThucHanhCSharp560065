using System;
using UsersApp.Api.Models;
using UsersApp.Api.Repositories;

namespace UsersApp.Api.Services
{
    public class UsersService
    {
        private readonly IUsersRepository _userRepo;
        public UsersService(IUsersRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public  IList<User> GetUsers() => _userRepo.GetAll();

        public User GetUserById(long id)
        {
            var user = _userRepo.GetById(id);
            if( user is null)
                throw new KeyNotFoundException($"User not found with id: {id}");
            return user;
        }

        public User AddUser (User user)
        {
            if (string.IsNullOrWhiteSpace(user.Name))
                throw new ArgumentException("Name cannot be empty");

            return _userRepo.Add(user);
        }
    }
}