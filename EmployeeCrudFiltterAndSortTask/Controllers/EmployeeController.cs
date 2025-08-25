using EmployeeCrudFiltterAndSortTask.Models;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EmployeeCrudFiltterAndSortTask.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ILogger<EmployeeController> _logger;
        private readonly AppDbContext _context;

        public EmployeeController(ILogger<EmployeeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet]
        public IActionResult Index(EmployeeFilterViewModel filter)
        {
           
            var user = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(user))
                return RedirectToAction("Index", "Home");

            @ViewBag.username = user;

            IQueryable<Employeecs> emp = _context.Employees;

            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                string term = filter.SearchTerm.ToLower();
                emp = emp.Where(e => e.Name.ToLower().Contains(term) ||
                                     e.Department.ToLower().Contains(term));
            }

            if (filter.MinSalary.HasValue)
                emp = emp.Where(e => e.Salary >= filter.MinSalary.Value);

            if (filter.MaxSalary.HasValue)
                emp = emp.Where(e => e.Salary <= filter.MaxSalary.Value);

            if (filter.JoiningYear.HasValue)
                emp = emp.Where(e => e.JoiningDate.Year == filter.JoiningYear.Value);

          
            emp = filter.SortBy switch
            {
                "NameAsc" => emp.OrderBy(e => e.Name),
                "NameDesc" => emp.OrderByDescending(e => e.Name),
                "SalaryAsc" => emp.OrderBy(e => e.Salary),
                "SalaryDesc" => emp.OrderByDescending(e => e.Salary),
                _ => emp.OrderBy(e => e.EmployeeID) 
            };

        
            int totalRecords = emp.Count();
            filter.TotalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize);

            var pagedData = emp
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(e => new EmployeeViewModel
                {
                    EmployeeID = e.EmployeeID,
                    Name = e.Name,
                    Email = e.Email,
                    Department = e.Department,
                    Salary = e.Salary,
                    JoiningDate = e.JoiningDate.ToString("dd-MMM-yyyy")
                })
                .ToList();

            filter.Employees = pagedData;

            return View(filter);
        }

        [HttpGet("Create")]
        public IActionResult AddEmployee()
        {
            // Session validation
            var user = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(user))
                return RedirectToAction("Index", "Home");

            return View();
        }
     
        [HttpPost("Create")]
        public IActionResult Create(EmployeeCreateDto dto)
        {
            // Session validation
            var user = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(user))
                return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var employee = new Employeecs
            {
                Name = dto.Name,
                Email = dto.Email,
                Department = dto.Department,
                Salary = dto.Salary,
                JoiningDate = dto.JoiningDate
            };

            _context.Employees.Add(employee);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Update(int? id)
        {
            // Session validation
            var user = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(user))
                return RedirectToAction("Index", "Home");

            if (id == null)
            {
                return BadRequest("Employee ID is required");
            }

            var emp = _context.Employees.FirstOrDefault(x => x.EmployeeID == id);
            if (emp == null)
            {
                return NotFound("Employee not found");
            }

          
            var dto = new EmployeeUpdateDto
            {
                EmployeeID = emp.EmployeeID,
                Name = emp.Name,
                Email = emp.Email,
                Department = emp.Department,
                Salary = emp.Salary,
                JoiningDate = emp.JoiningDate
            };

            return View(dto);
        }

        [HttpPost]
        public IActionResult Update(EmployeeUpdateDto dto)
        {
            // Session validation
            var user = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(user))
                return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var employee = _context.Employees.FirstOrDefault(e => e.EmployeeID == dto.EmployeeID);

            if (employee == null)
                return NotFound("Employee not found");

            // Update fields
            employee.Name = dto.Name;
            employee.Email = dto.Email;
            employee.Department = dto.Department;
            employee.Salary = dto.Salary;
            employee.JoiningDate = dto.JoiningDate;

            _context.Employees.Update(employee);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            // Session validation
            var user = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(user))
                return RedirectToAction("Index", "Home");

            if (id == null)
            {
                return BadRequest("Employee ID is required");
            }

            var emp = _context.Employees.FirstOrDefault(x => x.EmployeeID == id);
            if (emp == null)
            {
                return NotFound("Employee not found");
            }

            // Map Entity → DTO
            var dto = new EmployeeUpdateDto
            {
                EmployeeID = emp.EmployeeID,
                Name = emp.Name,
                Email = emp.Email,
                Department = emp.Department,
                Salary = emp.Salary,
                JoiningDate = emp.JoiningDate
            };

            return View(dto);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            // Session validation
            var user = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(user))
                return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var employee = _context.Employees.FirstOrDefault(e => e.EmployeeID == id);

            if (employee == null)
                return NotFound("Employee not found");

            _context.Employees.Remove(employee);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }




    }

}
