using Microsoft.AspNetCore.Mvc;
using RazorPagesTutorial.Models;
using RazorPagesTutorial.Services;

namespace RazorPagesTutorial.ViewComponents
{
	public class HeadCountViewComponent : ViewComponent
	{
		private readonly IEmployyyeeRepository employyyeeRepository;
		public HeadCountViewComponent(IEmployyyeeRepository employyyeeRepository) 
		{
			this.employyyeeRepository = employyyeeRepository;
		}
		// Invoke() its like a controller Action
		public IViewComponentResult Invoke(Dept? departmentName = null)
		{
			var result=employyyeeRepository.EmployeeCountByDept(departmentName);
			return View(result);
		}
	}
}
