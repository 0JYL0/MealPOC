using MealBL.IRepository;
using MealModel;
using MealPOC.Services;
using Microsoft.AspNetCore.Mvc;
using Constants = MealCommon.Constants;
using MealPOC.Helpers;

namespace MealPOC.Controllers
{
    [Route(Constants.APICONTROLLER)]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMealRepoBL mealRepo;
        private readonly ITokenService _tokenService;

        public AuthController(IMealRepoBL mealRepo, ITokenService tokenService)
        {
            this.mealRepo = mealRepo;
            _tokenService = tokenService;
        }

        [HttpPost(Constants.AUTHENTICATION)]
        public async Task<IActionResult> Auth(Auth auth)
        {
            var employee = await mealRepo.Authenticate(auth.Username, auth.Password);

            if (employee != null)
            {
                return Ok(new ApiResponse(200, "Login successful", new { Employee = employee, Token = _tokenService.CreateToken(employee) }));
            }

            return Unauthorized(new ApiResponse(401, "Invalid credentials"));

        }
    }
}
