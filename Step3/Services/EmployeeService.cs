using Step3.Models;
namespace Step3.Services
{
    public class EmployeeService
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
