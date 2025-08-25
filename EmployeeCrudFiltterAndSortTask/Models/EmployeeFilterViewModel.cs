using System.ComponentModel.DataAnnotations;

namespace EmployeeCrudFiltterAndSortTask.Models
{
    public class EmployeeFilterViewModel
    {
        public string? SearchTerm { get; set; } 
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public int? JoiningYear { get; set; }
        public string? SortBy { get; set; }      
        public List<EmployeeViewModel> Employees { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } =10;
        public int TotalPages { get; set; }
    }
    public class EmployeeViewModel
    {
        public int EmployeeID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }

        [Display(Name = "Joining Date")]
        public string JoiningDate { get; set; }
    }
}
