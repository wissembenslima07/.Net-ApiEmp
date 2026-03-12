using Crudapp.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Crudapp.Models;
using Crudapp.Models.Entity;


namespace Crudapp.Controllers
 
{
    //localhost:xxx/api/employees
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        public readonly ApplicationDbContext dbContext;
        public EmployeesController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        } 
            
        


        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var allEmployee = dbContext.Employees.ToList();
            return Ok(allEmployee);

        }
        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDto addEmplyeeDto)
        {
            var employeeEntity = new Employee()
            {
                Name = addEmplyeeDto.Name,
                Email= addEmplyeeDto.Email,
                Phone= addEmplyeeDto.Phone,
                Salary= addEmplyeeDto.Salary


            };

            dbContext.Employees.Add(employeeEntity);
            dbContext.SaveChanges();
            return Ok(employeeEntity);
          
        }
        [HttpGet]
        [Route("{id:guid}")]

        public IActionResult GetEmployee(Guid id)
        {

            var employee = dbContext.Employees.Find( id);
            return Ok(employee);
        }
        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateEmployee(Guid id,UpdateDto updateEmployee)
        {
            var employee= dbContext.Employees.Find( id);
            if (employee == null)
            {
                return NotFound();
            }
            else
            {
               employee.Salary = updateEmployee.Salary;
                employee.Name = updateEmployee.Name;
                employee.Phone = updateEmployee.Phone;


                dbContext.Employees.Update(employee);
                dbContext.SaveChanges();
                return Ok(employee.Id);

            }

        }
        [HttpDelete]
        [Route("{id:Guid}")]
        public IActionResult DeleteEmployee(Guid id)
        {
            var employee = dbContext.Employees.Find(id);
            if (employee == null)
            {
                return NotFound();
            }
            else
            {
                dbContext.Employees.Remove(employee);

                dbContext.SaveChanges();
                return Ok(employee.Id);
            }
        }
    }
}
