using FlashcardBackend.Data;
using FlashcardBackend.Data.Interfaces;
using FlashcardBackend.Dtos;
using FlashcardBackend.Helpers;
using FlashcardBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FlashcardBackend.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly AuthHelper _authHelper;
    private readonly IUserRepository _userRepo;
    private readonly ICardRepository _cardRepo;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IConfiguration config, IPasswordHasher<User> passwordHasher, IUserRepository userRepo, ICardRepository cardRepo, ILogger<AuthController> logger)
    {
        _passwordHasher = passwordHasher;
        _authHelper = new AuthHelper(config);
        _userRepo = userRepo;
        _cardRepo = cardRepo;
        _logger = logger;
    }

    [AllowAnonymous]
    [HttpPost("Register")]
    public async Task<ActionResult<AuthResponseDto>> RegisterUser(UserRegistrationDto regForm)
    {
        if(regForm.Password != regForm.PasswordConfirm)
        {
            return BadRequest(new ProblemDetails
            {
                Detail = "Passwords don't match!"
            });
        }

        User? user = await _userRepo.GetUserByEmail(regForm.Email);

        if(user == null)
        {
            int userId = await _userRepo.AddUser(regForm);

            var userData = new UserProfileDto()
            {
                Name = regForm.Name,
                Email = regForm.Email
            };

            var response = new AuthResponseDto()
            {
                UserData = userData,
                Token = _authHelper.CreateToken(userId)
            };

            return Ok(response);

            throw new Exception("Failed to register user!");
        }
        else
        {
            return Conflict(new ProblemDetails
            {
                Detail = "Email already exists!"
            });
        }
    }

    [AllowAnonymous]
    [HttpPost("Login")]
    public async Task<ActionResult<AuthResponseDto>> LoginUser(UserLoginDto loginForm)
    {        
        User? user = await _userRepo.GetUserByEmail(loginForm.Email);

        if(user == null)
        {
            return NotFound(new ProblemDetails
            {
                Detail = "Email not found!"
            });
        }

        var userData = new UserProfileDto()
        {
            Name = user.Name,
            Email = user.Email
        };

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginForm.Password);

        if(result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new ProblemDetails
            {
                Detail = "Email or Password doesn't match!"
            });
        }

        var response = new AuthResponseDto()
        {
            UserData = userData,
            Token = _authHelper.CreateToken(user.UserId)
        };

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            if(await _userRepo.RehashPassword(user, loginForm.Password))
            {
                return Ok(response);
            }
            
            throw new Exception("Password match but failed to rehash!");
        }

        return Ok(response);
    }

    [HttpPost("DemoLogin")]
    public async Task<ActionResult<AuthResponseDto>> DemoLogin()
    {
        int demoUserId = 1;
        UserProfileDto? userData = await _userRepo.GetUserData(demoUserId);

        if(userData == null)
        {
            NotFound("Demo account not found.");
        }

        if(!await _cardRepo.ResetDemoCards())
        {
            _logger.LogWarning("Failed to reset demo cards!");
        }

        var response = new AuthResponseDto()
        {
            UserData = userData,
            Token = _authHelper.CreateToken(demoUserId)
        };

        return Ok(response);
    }
}