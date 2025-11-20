using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;
using System.Threading.Tasks;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly ITokenRepository repository;

        public AuthController(UserManager<IdentityUser> userManager,ITokenRepository repository)
        {
            this.userManager = userManager;
            this.repository = repository;
        }

        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {

            var user = new IdentityUser(dto.Username);

            var result = await userManager.CreateAsync(user, dto.Password);

            if (result.Succeeded)
                if (dto.Roles != null && dto.Roles.Any())
                {
                    result = await userManager.AddToRolesAsync(user, dto.Roles);

                    if (result.Succeeded)
                        return Ok("Register Successful");
                }

            return BadRequest();
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await userManager.FindByNameAsync(dto.Username);

            if (user == null)
                return NotFound();

            var isMatching = await userManager.CheckPasswordAsync(user, dto.Password);

            if (isMatching)
            {
                var roles = await userManager.GetRolesAsync(user);

                if (roles != null)
                {

                    var reponse = new LoginResponseDto
                    {
                        Token = repository.CreateToken(user, roles.ToList())
                    };

                    return Ok(reponse);
                }
            }

            return BadRequest();
        }
    }
}
