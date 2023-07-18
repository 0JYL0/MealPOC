using MealBL.IRepository;
using MealModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.Metadata;
using System.Security.Claims;
using System.Text;
using Constants = MealCommon.Constants;

namespace MealPOC.Controllers
{
    [Route(Constants.APICONTROLLER)]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMealRepoBL mealRepo;
        IConfiguration _configuration;
        public AuthController(IConfiguration configuration, IMealRepoBL mealRepo)
        {
            _configuration = configuration;
            this.mealRepo = mealRepo;
        }

        [HttpPost(Constants.AUTHENTICATION)]
        public IActionResult Auth(Auth auth)
        {
            var employee = mealRepo.Authenticate(auth.Username, auth.Password);

            if (employee != null)
            {
                return Ok(new
                {
                    StatusCode = 200,
                    Employee = employee.Result,
                    Token = CreateToken(employee.Result)
                });
            }

            return BadRequest();

        }
        private string CreateToken(EmployeeBE employeeBE)
        {
            var issuer = _configuration[Constants.ISSUER];
            var audience = _configuration[Constants.AUDIENCE];
            var key = Encoding.UTF8.GetBytes(_configuration[Constants.SECRETKEY]);
            var signingCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha512Signature);

            var subject = new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, employeeBE.Name),
                new Claim(JwtRegisteredClaimNames.Email, employeeBE.UserName),
            });

            var expires = DateTime.UtcNow.AddMinutes(Convert.ToInt32(_configuration[Constants.EXPIRATION]));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = subject,
                Expires = expires,
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = signingCredentials
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var jwtToken = tokenHandler.WriteToken(token);

            return jwtToken;
        }
    }
}