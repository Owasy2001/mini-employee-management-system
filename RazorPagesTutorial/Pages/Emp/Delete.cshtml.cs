using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesTutorial.Models;
using RazorPagesTutorial.Services;

namespace RazorPagesTutorial.Pages.Emp
{
    public class DeleteModel : PageModel
    {
      private readonly IEmployyyeeRepository employyyeeRepository;
        public DeleteModel(IEmployyyeeRepository employyyeeRepository)
        { 
            this.employyyeeRepository=employyyeeRepository;

		}
        [BindProperty]
        public Employee Employee { get; set; }
        public IActionResult OnGet(int id)
        {
           Employee= employyyeeRepository.GetEmployee(id);
			if (Employee == null)
			{
				return RedirectToPage("/NotFound");
			}
            return Page();
		}
        public IActionResult OnPost()
        {
             Employee deletedEmployyee=employyyeeRepository.Delete(Employee.Id);
			if (deletedEmployyee == null)
			{
				return RedirectToPage("/NotFound");
			}
			return RedirectToPage("/Index");

		}
    }
}
