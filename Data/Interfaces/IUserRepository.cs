using System.Security.Claims;
using FlashcardBackend.Dtos;
using FlashcardBackend.Models;

namespace FlashcardBackend.Data.Interfaces;

public interface IUserRepository
{
    public Task<UserProfileDto?> GetUserData(ClaimsPrincipal user);
    public Task<UserProfileDto?> GetUserData(int userId);
    public Task<User?> GetUserByEmail(string email);
    public Task<bool> UpdateUser(ClaimsPrincipal user, UserProfileDto userData);
    public Task<bool> DeleteUser(ClaimsPrincipal user);
    public Task<int> AddUser(UserRegistrationDto regForm);
    public Task<bool> RehashPassword(User user, string password);
}