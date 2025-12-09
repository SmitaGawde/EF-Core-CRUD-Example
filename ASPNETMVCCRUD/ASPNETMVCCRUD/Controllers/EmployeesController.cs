using ASPNETMVCCRUD.Data;
using ASPNETMVCCRUD.Models;
using ASPNETMVCCRUD.Models.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASPNETMVCCRUD.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly MVCDemoDBContext _mvcDemoDBContext;

        public EmployeesController(MVCDemoDBContext mvcDemoDBContext )
        {
            _mvcDemoDBContext = mvcDemoDBContext;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var employees = await _mvcDemoDBContext.Employees.ToListAsync();
            return View(employees);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddEmployeeViewModel addEmployeeViewModel )
        {
            var employee = new Employee()
            {
                id = Guid.NewGuid(),
                Name = addEmployeeViewModel.Name,
                Email = addEmployeeViewModel.Email,
                Salary = addEmployeeViewModel.Salary,
                Department = addEmployeeViewModel.Department,
                DateOfBirth = addEmployeeViewModel.DateOfBirth
            };
            await _mvcDemoDBContext.Employees.AddAsync(employee);
            await _mvcDemoDBContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id )
        {
            var employee =await _mvcDemoDBContext.Employees.FirstOrDefaultAsync(x => x.id ==id);

            var viewModel = new UpdateEmployeeViewModel()
            {
                id = employee.id,
                Name = employee.Name,
                Email = employee.Email,
                Salary = employee.Salary,
                Department = employee.Department,
                DateOfBirth = employee.DateOfBirth
            };
            return View(viewModel);

        }
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateEmployeeViewModel Model)
        {
            var employee = _mvcDemoDBContext.Employees.Find(Model.id);
            if (employee != null) 
            {
                employee.Name = Model.Name;
                employee.Email = Model.Email;
                employee.Salary = Model.Salary;
                employee.Department = Model.Department;
                employee.DateOfBirth = Model.DateOfBirth;
            }
            await _mvcDemoDBContext.SaveChangesAsync();
            return RedirectToAction("Index");

        }

        [HttpPost]
        public async Task<IActionResult> Remove(Guid id)
        {
            
            var employee = _mvcDemoDBContext.Employees.Find(id);

            if (employee != null)
            {
                _mvcDemoDBContext.Employees.Remove(employee);
                await _mvcDemoDBContext.SaveChangesAsync();
            }
            return RedirectToAction("Index");

        }
    }
}
