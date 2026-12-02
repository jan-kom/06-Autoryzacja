using BeFitAPI.DTOs;
using BeFitAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BeFitAPI.Controllers;

// Registering and logging in work without a token - otherwise nobody could get one.
[AllowAnonymous]
[Route("api/[controller]")]
[ApiController]
public class UsersController(UserManager<IdentityUser> userManager, JwtService jwtService) : ControllerBase
{
    // POST: api/Users
    [HttpPost]
    public async Task<ActionResult<ShowUser>> PostUser(CreateUser input)
    {
        var user = new IdentityUser { UserName = input.Email, Email = input.Email };
        var result = await userManager.CreateAsync(user, input.Password);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        return Created("", new ShowUser(user.Id, input.Email, await userManager.GetRolesAsync(user)));
    }

    // POST: api/Users/BearerToken
    [HttpPost("BearerToken")]
    public async Task<ActionResult<AuthenticationResponse>> CreateBearerToken(LoginUser input)
    {
        var user = await userManager.FindByEmailAsync(input.Email);
        if (user == null || !await userManager.CheckPasswordAsync(user, input.Password))
        {
            return BadRequest("Bad credentials");
        }

        return await jwtService.CreateTokenAsync(user);
    }
}