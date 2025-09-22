using Microsoft.EntityFrameworkCore;
using SIH.Contracts.Dtos;
using SIH.Contracts.Soap.Interfaces;
using SIH.Infrastructure.Persistence;

namespace SIH.Api.Soap.Services
{
    public class UserService : IUserService
    {
        private readonly SIHDbContext _db;
        public UserService(SIHDbContext db) { _db = db; }

        public long Create(string fullName, string email, string passwordHash)
        {
            try
            {
                var user = new SIH.Domain.Entities.User
                {
                    FullName = fullName,
                    Email = email,
                    PasswordHash = passwordHash,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _db.Users.Add(user);
                _db.SaveChanges();
                return user.UserId;
            }
            catch
            {
                return 0;
            }
        }

        public bool Delete(long id)
        {
            try
            {
                var entity = _db.Users.Find(id);
                if (entity == null) return false;
                _db.Users.Remove(entity);
                return _db.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public List<UserDto> GetAll(int page, int pageSize)
        {
            try
            {
                if (page < 1) page = 1;
                if (pageSize <= 0 || pageSize > 200) pageSize = 50;
                return _db.Users
                    .AsNoTracking()
                    .OrderBy(u => u.UserId)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new UserDto(u.UserId, u.FullName, u.Email, u.IsActive))
                    .ToList();
            }
            catch
            {
                return new List<UserDto>();
            }
        }

        public UserDto GetById(long id)
        {
            try
            {
                var u = _db.Users.AsNoTracking().FirstOrDefault(x => x.UserId == id);
                if (u == null) return new UserDto(0, string.Empty, string.Empty, false);
                return new UserDto(u.UserId, u.FullName, u.Email, u.IsActive);
            }
            catch
            {
                return new UserDto(0, string.Empty, string.Empty, false);
            }
        }

        public bool Update(long id, string fullName, bool isActive)
        {
            try
            {
                var entity = _db.Users.FirstOrDefault(x => x.UserId == id);
                if (entity == null) return false;
                entity.FullName = fullName;
                entity.IsActive = isActive;
                entity.UpdatedAt = DateTime.UtcNow;
                return _db.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}