using Step3.Models;
using Step3.Interfaces;
namespace Step3.Services
{
    public class EmployeeService : IEmployeeService
    {
        public List<Employee> GetEmployee() 
        {
            return new List<Employee>
           {
               new Employee {Id = 1, Name = "Mohan"},
               new Employee {Id = 2, Name = "Raman"}
           };
        }
    }
}
