using Microsoft.AspNetCore.Identity;
using Spottr.API.DataAccess.UserDataAccess;
using Spottr.API.Models;
using Spottr.API.Models.Requests.UserRequests;
using Spottr.API.Models.Responses;

namespace Spottr.API.Services;

public interface IUserService
{
    Task<bool> CreateUser(User user);
    Task<User?> ConfirmUserLogin(LoginRequest request);
    Task<List<UserGroupResponse>?> GetUsersGroups(Guid userId);
    Task<List<UserTrophyResponse>?> GetUserTrophies(Guid userId);
}

public class UserService : IUserService
{
    private readonly IUserWriter _userWriter;
    private readonly IUserReader _userReader;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UserService(IUserWriter userWriter, IUserReader userReader, IPasswordHasher<User> passwordHasher)
    {
        _userWriter = userWriter;
        _userReader = userReader;
        _passwordHasher = passwordHasher;
    }
    
    public async Task<bool> CreateUser(User user)
    {
        try
        {
            if (!ValidateUser(user))
            {
                return false;
            }

            user.PasswordHash = _passwordHasher.HashPassword(user, user.PasswordHash);
        
            bool isCreated = await _userWriter.CreateUser(user);
            return isCreated;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<User?> ConfirmUserLogin(LoginRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return null;
            
            var user = await _userReader.GetUserByUsername(request.Username);
            if (user == null)
                return null;
            
            var verificationResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password
            );
            
            return verificationResult != PasswordVerificationResult.Failed ? user : null;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<List<UserGroupResponse>?> GetUsersGroups(Guid userId)
    {
        if (!await _userReader.UserExists(userId))
            return null;

        return await _userReader.GetUsersGroups(userId);
    }

    public async Task<List<UserTrophyResponse>?> GetUserTrophies(Guid userId)
    {
        if (!await _userReader.UserExists(userId))
            return null;

        return await _userReader.GetUserTrophies(userId);
    }

    //private helper methods
    private bool ValidateUser(User user)
    {
        if (string.IsNullOrWhiteSpace(user.Username) || user.Username.Length > 20)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(user.Email) || !user.Email.Contains('@'))
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(user.PasswordHash))
        {
            return false;
        }

        return true;
    }
}