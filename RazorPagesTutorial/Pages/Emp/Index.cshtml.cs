using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesTutorial.Models;
using RazorPagesTutorial.Services;

namespace RazorPagesTutorial.Pages.Emp
{
    public class IndexModel : PageModel
    {
        private readonly IEmployyyeeRepository employyyeeRepository;

        public IEnumerable<Employee>emp{ get;set; }


        [BindProperty(SupportsGet =true)]
        public string SearchTerm { get; set; }

		public IndexModel(IEmployyyeeRepository employyyeeRepository)

        {
            this.employyyeeRepository = employyyeeRepository;
        }
    public void OnGet()
        {
            emp=employyyeeRepository.Search(SearchTerm);
        }
    }
}
