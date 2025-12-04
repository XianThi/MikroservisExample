using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using UserService.Entities;
using UserService.Interfaces;

namespace UserService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IUserService _userService;

        public UserController(IConfiguration configuration, IHttpClientFactory httpClientFactory, IUserService userService)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
            _userService = userService;
        }

        [HttpGet("getProducts")]
        [Authorize]
        public async Task<IActionResult> GetProducts()
        {
            var client = _httpClientFactory.CreateClient("productServiceClient");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Request.Headers["Authorization"].ToString().Split(" ")[1]);
            var response = await client.GetAsync("/api/product/");
            if (response.IsSuccessStatusCode)
            {
                var productsJson = await response.Content.ReadAsStringAsync();
                return Ok(JsonSerializer.Deserialize<List<ProductDto>>(productsJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                }));
            }

            return NotFound();

        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet]
        [Authorize]
        [Route("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] LoginRequest registerRequest)
        {
            var user = await _userService.Register(registerRequest.Username, registerRequest.Password);
            if (user == null)
            {
                return BadRequest("User registration failed.");
            }
            return Ok(user);
        }

        [HttpPut("update/{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] User updateUserRequest)
        {
            if (id != updateUserRequest.Id)
            {
                return BadRequest("User ID mismatch.");
            }
            var updatedUser = await _userService.UpdateUser(new User
            {
                Id = updateUserRequest.Id,
                Username = updateUserRequest.Username,
                Password = updateUserRequest.Password,
                Role = updateUserRequest.Role
            });
            if (updatedUser == null)
            {
                return NotFound("User not found.");
            }
            return Ok(updatedUser);
        }



        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            var user = await _userService.Login(loginRequest.Username, loginRequest.Password);
            if (user == null)
            {
                return Unauthorized();
            }

            var token = GenerateJwtToken(user);
            return Ok(new LoginResponse
            {
                Role = "Administrator",
                UserId = 1,
                Username = "admin",
                Token = token
            });

        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JWT");
            var secretKey = Encoding.UTF8.GetBytes(jwtSettings["Key"] ?? "defaultSecretKey");

            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(1),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(secretKey),
                    SecurityAlgorithms.HmacSha256)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
