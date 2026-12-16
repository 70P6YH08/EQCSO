using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using System.Security.Cryptography;
using Task3.Contexts;
using Task3.Models;
using Task3.Options;

namespace Task3.Services
{
    public class UserService(
        AppDbContext appDbContext,
        KeyService keyService
        )
    {
        private static Dictionary<string, byte[]> _tokens = new();

        public byte[] GetToken(string login)
        {
            var token = keyService.GenerateToken();
            _tokens[login] = token;
            return _tokens[login];
        }

        public async Task<byte[]> GetPublicKeyByUserLogin(string login)
        {
            var publicKey = await appDbContext.Users
                .AsNoTracking()
                .Where(u => u.Login == login)
                .Select(u => u.PublicKey)
                .FirstOrDefaultAsync();

            if (publicKey is null)
                throw new ArgumentNullException("Пользователь не найден");

            return publicKey;
        }

        public async Task<UserDto> GetUserDataAsync(string login)
        {
            if (!_tokens.TryGetValue(login, out byte[] token))
                throw new InvalidOperationException("Токен выдан или использован");

            _tokens.Remove(login);

            var user = await appDbContext.Users
                .AsNoTracking()
                .Where(u => u.Login == login)
                .Select(u => new UserDto
                {
                    Login = u.Login,
                    Name = u.Name,
                    Age = u.Age,
                    Role = u.Role.Name,
                    PublicKey = u.PublicKey
                })
                .FirstOrDefaultAsync();

            if (user is null)
                throw new ArgumentNullException("Пользователь не найден");

            return user;
        }

        public async Task<bool> RegistrationUserAsync(string login, byte[] publicKey, int roleId)
        {
            var isExistsUser = await appDbContext.Users
                .AnyAsync(u => u.Login == login);

            if (isExistsUser)
                throw new InvalidOperationException("Такой логин занят");

            var isExistsRole = await appDbContext.Roles
                .AsNoTracking()
                .AnyAsync(u => u.Id == roleId);

            if (!isExistsRole)
                throw new InvalidOperationException("Такой роли не существует");

            Random randomAge = new();
            int age = randomAge.Next(12, 60);

            string name = Faker.Name.First();

            var user = new User
            {
                Age = age,
                Login = login,
                Name = name,
                PublicKey = publicKey,
                RoleId = roleId,
            };

            await appDbContext.Users.AddAsync(user);
            await appDbContext.SaveChangesAsync();

            return true;
        }
    }
}
