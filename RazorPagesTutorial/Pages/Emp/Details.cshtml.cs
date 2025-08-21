using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesTutorial.Models;
using RazorPagesTutorial.Services;
using System.Reflection.Metadata.Ecma335;

namespace RazorPagesTutorial.Pages.Emp
{
    public class DetailsModel : PageModel
    {
       private readonly IEmployyyeeRepository employyyeeRepository;
		public DetailsModel(IEmployyyeeRepository employyyeeRepository) 
        {
            this.employyyeeRepository = employyyeeRepository;      
        }

		public Employee Employee { get; private set; }
        [BindProperty(SupportsGet =true)]
        public string Message  { get;  set; }
		

		public IActionResult OnGet(int id)
        {
        Employee=employyyeeRepository.GetEmployee(id);
            if(Employee == null)
            {
                return RedirectToPage("/NotFound");
            }
           return Page();
		}
    }
}
