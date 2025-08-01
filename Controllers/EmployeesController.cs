using Microsoft.AspNetCore.Mvc;

namespace ADO.NET_CRUD_Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeRepository _repository;

        public EmployeesController(EmployeeRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_repository.GetAllEmployees());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var emp = _repository.GetEmployeeById(id);
            return emp == null ? NotFound() : Ok(emp);
        }

        [HttpPost]
        public IActionResult Post(Employee emp)
        {
            _repository.AddEmployee(emp);
            return Ok("Inserted");
        }

        [HttpPut]
        public IActionResult Put(Employee emp)
        {
            _repository.UpdateEmployee(emp);
            return Ok("Updated");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _repository.DeleteEmployee(id);
            return Ok("Deleted");
        }
    }
}
