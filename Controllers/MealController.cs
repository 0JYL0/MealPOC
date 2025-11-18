using MealBL.IRepository;
using MealCommon;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MealPOC.Controllers
{
    //Review my commits
    [Route(Constants.APICONTROLLER)]
    [ApiController]
    [Authorize]
    public class MealController : ControllerBase
    {
        private readonly IMealRepoBL mealRepo;
        public MealController(IMealRepoBL mealRepo)
        {
            this.mealRepo = mealRepo;
        }
        [HttpGet(Constants.EMPLOYEES)]
        public IActionResult GetEmployees()
        {
            var employees = mealRepo.GetEmployees();
            return Ok(new
            {
                StatusCode = 200,
                Employees = employees.Result
            });
        }
        [HttpGet(Constants.EMPLOYEESBYID)]
        public IActionResult GetEmployeesById(int id)
        {
            var employee = mealRepo.GetEmployeeById(id);
            return Ok(new
            {
                StatusCode = 200,
                Employees = employee.Result
            });
        }
    }
}
