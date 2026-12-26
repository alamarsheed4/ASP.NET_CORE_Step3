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
        //IEmployeeService Service;

        //public EmployeeController(IEmployeeService _Service)
        //{
        //    // _service (instance of the EmployeeService)
        //    // Service = new EmployeeService();

        //    Service = _Service;

        //    //1.problem of code  

        //    //what if i am goign the assign this work to the asp.ent core so then i can reduce my headache
        //    //2. i want to assign this work new EmployeeService() to the asp.net core

        //}

        [HttpGet("GetEmployees")]
        public async Task<IActionResult> GetAllEmployees([FromServices] IEmployeeService Service)
        {
            //var Data = employeeService.GetEmployee();
            List<Employee> Data = Service.GetEmployee().ToList();
            return Ok(Data);
        }

        [HttpPost("CreateEmployee")]
        public IActionResult CreateEmployee([FromServices] IEmployeeService Service, Employee employee)
        { 

            var newEmployee = Service.CreateEmployee(employee);

            return Created("Data Created Successfully",newEmployee);

        }

        [HttpGet("GetEmployeeById/{id}")]
        public IActionResult GetEmployeeById([FromServices] IEmployeeService Service, int id)
        {       

            var data = Service.GetEmployeeById(id);

            return Ok(data);
        }

        [HttpPut("UpdateEmployee/{id}")]
        public IActionResult UpdateEmployee([FromServices] IEmployeeService Service, int id, Employee employee)
        {

            var data = Service.UpdateEmployee(id, employee);

            return Ok(data);
        }

        [HttpDelete("DeleteEmployee/{id}")]
        public IActionResult DeleteEmployee([FromServices] IEmployeeService Service, int id)
        {

            Service.DeleteEmployee(id);

            return Ok("Employee Deleted Successfully");

        }
    }
}
