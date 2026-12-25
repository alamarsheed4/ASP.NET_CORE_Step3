using Step3.Interfaces;
using Step3.Models;
using System.Xml.Linq;
namespace Step3.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly List<Employee> _employee = new()
        {

               new Employee {Id = 1, Name = "Mohan"},
               new Employee {Id = 2, Name = "Raman"}

        };
        public Employee CreateEmployee(Employee employee)
        {
            employee.Id = _employee.Count == 0 ? 1 : _employee.Max(e => e.Id) + 1;

            _employee.Add(employee);

            return employee;
        }

        public List<Employee> GetEmployee()
        {
            return _employee;
        }

        public bool DeleteEmployee(int id)
        {
            Employee? existionEmployee = _employee.FirstOrDefault(e => e.Id == id);

            if (existionEmployee == null)
            {
                return false;
            }

            _employee.Remove(existionEmployee);
            return true;
        }


        public Employee GetEmployeeById(int id)
        {
            return _employee.Where(e => e.Id == id).FirstOrDefault();
            
        }

        public Employee UpdateEmployee(int id, Employee employee)
        {
            Employee? existingEmployee = _employee.FirstOrDefault(e => employee.Id == id);

            if (existingEmployee == null)
            {
                return null;
            }

            existingEmployee.Name = employee.Name;
           // existingEmployee.Email = employee.Email;
            return existingEmployee;
        }
    }
}
