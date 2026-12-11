using FlashcardBackend.Data.Interfaces;
using FlashcardBackend.Dtos;
using FlashcardBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlashcardBackend.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserRepository _userRepo;

    public UserController(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    [HttpGet("Data")]
    public async Task<UserProfileDto?> GetUserData()
    {
        return await _userRepo.GetUserData(User);
    }

    [HttpPatch("Update")]
    public async Task<ActionResult<UserProfileDto>> UpdateUser(UserProfileDto userDetails)
    {
        User? user = await _userRepo.GetUserByEmail(userDetails.Email);

        if(user != null)
        {
            return Conflict(new ProblemDetails
            {
                Detail = "Email is already taken!"
            });
        }

        if (await _userRepo.UpdateUser(User, userDetails))
        {
            var response = new UserProfileDto()
            {
                Name = userDetails.Name,
                Email = userDetails.Email
            };

            return Ok(response);
        }

        return NotFound(new ProblemDetails
        {
            Detail = "User not found!"
        });
    }

    [HttpDelete()]
    public async Task<IActionResult> DeleteUser()
    {
        if(await _userRepo.DeleteUser(User))
        {
            return Ok(new {});
        }

        return NotFound(new ProblemDetails
        {
            Detail = "User not found!"
        });
    }
}