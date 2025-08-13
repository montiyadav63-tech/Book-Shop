using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TechnologyKeeda.BookShop.API.Data;
using TechnologyKeeda.BookShop.API.DTOs;

namespace TechnologyKeeda.BookShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public AuthController(UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            IConfiguration config,
            ApplicationDbContext context,
            IMapper mapper)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _config = config;
            _context = context;
            _mapper = mapper;
        }
        [HttpPost("register")]
        public async Task<ActionResult<ResponseDto>> Register([FromBody] RegisterDTO registerDto)
        {
            var user = new IdentityUser { UserName = registerDto.Email, Email = registerDto.Email };
            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (result.Succeeded)
            {
                return await GenerateToken(registerDto);
            }
            else
            {
                return BadRequest(result.Errors);
            }


        }

        [HttpPost("login")]
        public async Task<ActionResult<ResponseDto>> Login([FromBody] RegisterDTO registerDto)
        {

            var result = await _signInManager.PasswordSignInAsync(registerDto.Email, registerDto.Password
                , isPersistent: false, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return await GenerateToken(registerDto);
            }
            else
            {
                return BadRequest("Username and Password are Incorrect");
            }


        }

        private async Task<ActionResult<ResponseDto>> GenerateToken(RegisterDTO registerDto)
        {
            var claims = new List<Claim>()
            {
                new Claim("email",registerDto.Email)
            };
            var user = await _userManager.FindByEmailAsync(registerDto.Email);
            var rolesinDB = await _userManager.GetRolesAsync(user);
            foreach (var role in rolesinDB)
            {
                claims.Add(new Claim("role", role));
            }


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"]));
            var HasedKey = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expiryToken = DateTime.Now.AddMonths(1);
            var token = new JwtSecurityToken(
                issuer: null,
                audience: null,
                claims: claims,
                expires: expiryToken,
                signingCredentials: HasedKey);
            return new ResponseDto()
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiryToken = expiryToken
            };

        }
    }
}
