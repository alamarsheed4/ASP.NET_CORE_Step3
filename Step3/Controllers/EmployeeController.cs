using Microsoft.AspNetCore.Mvc;
using Step3.Services;
using Step3.Models;
using Step3.Interfaces;

namespace Step3.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class EmployeeController: ControllerBase
    {
        [HttpGet("GetEmployees")]
        public async Task<IActionResult> GetAllEmployees()
        {
            IEmployeeService employeeService = new EmployeeService();
            //var Data = employeeService.GetEmployee();
            List<Employee> Data = employeeService.GetEmployee().ToList();
            return Ok(Data);
        }

    }
}
