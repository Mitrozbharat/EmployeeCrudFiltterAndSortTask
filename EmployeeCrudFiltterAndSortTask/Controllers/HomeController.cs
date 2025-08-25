using System.Diagnostics;
using EmployeeCrudFiltterAndSortTask.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeCrudFiltterAndSortTask.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context; 
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger, AppDbContext context  )
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet]
        public IActionResult Index() {
        
          return View();
        }

        [HttpPost]
        public IActionResult Index( UserDto loginDto)
        {
            if (loginDto == null)
               return BadRequest("User data is required");

            var existingUser = _context.Users
                .FirstOrDefault(u => u.Username == loginDto.Username || u.Email == loginDto.Username && u.Password == loginDto.Password);

            if (existingUser == null)
            {
                ViewBag.ErrorMessage = "Invalid username or password";
                return View();
            }

            HttpContext.Session.SetString("Username", existingUser.Name);

            return RedirectToAction("Index", "Employee");
        }

        [HttpGet]
        public IActionResult register()
        {
           return View();  
        }

        [HttpPost]
        public IActionResult register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var employee = new Users
            {
                Name = dto.Name,
                Email = dto.Email,
                Username = dto.Username,
                Password = dto.Password, 
            };

            _context.Users.Add(employee);
            _context.SaveChanges();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
