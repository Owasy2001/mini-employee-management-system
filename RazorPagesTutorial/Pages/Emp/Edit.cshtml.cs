using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesTutorial.Models;
using RazorPagesTutorial.Services;
using System.Reflection.Metadata.Ecma335;

namespace RazorPagesTutorial.Pages.Emp
{
	public class EditModel : PageModel
	{
		private readonly IEmployyyeeRepository employyyeeRepository;
		private readonly IWebHostEnvironment webHostEnvironment;
		public EditModel(IEmployyyeeRepository employyyeeRepository,
			 IWebHostEnvironment webHostEnvironment)
		{
			this.employyyeeRepository = employyyeeRepository;
			this.webHostEnvironment = webHostEnvironment;

		}
		[BindProperty]
		public Employee Employee { get; set; }
		//for photo edit----------------
		[BindProperty]
		public IFormFile Photo { get; set; }

		//for notification form----------
		[BindProperty]
		public bool Notify { get; set; }
		public string Message { get; set; }

		//for not found employee-----------
		//int? id nullable integer for new  employee creation
		public IActionResult OnGet(int? id)
		{
			if (id.HasValue)
			{
				Employee = employyyeeRepository.GetEmployee(id.Value);

			}
			else
			{
				Employee = new Employee();
			}

			if (Employee == null)
			{
				return RedirectToPage("/NotFound");
			}
			return Page();
		}
		//update button-------------
		public IActionResult OnPost()
		{
			if (ModelState.IsValid)
			{
				if (Photo != null)
				{
					//for dellet previous photo
					if (Employee.PhotoPath != null)
					{
						string filePath = Path.Combine(webHostEnvironment.WebRootPath, "images", Employee.PhotoPath);
						System.IO.File.Delete(filePath);
					}
					Employee.PhotoPath = ProcessUplodedFile();
				}
				if (Employee.Id > 0)
				{
					Employee = employyyeeRepository.Update(Employee);
				}
				else
				{
					Employee = employyyeeRepository.Add(Employee);
				}


				return RedirectToPage("Index");
			}
			return Page();
		}

		//for email notification

		public IActionResult OnPostUpdateNotificationPreferences(int id)
		{
			if (Notify)
			{
				Message = "Thank you for turning on notifications";
			}
			else
			{
				Message = "You have truned off email notifications";
			}

			// return RedirectToPage("Details", new { id = id, message = Message });
			//notification removal by using url and confution removal massage why it shows that email notification is on or off
			//Store the temp data
			TempData["message"] = Message;
			return RedirectToPage("Details", new { id = id });



		}

		// image uploaded unique 
		private string ProcessUplodedFile()
		{

			string uniqueFileName = null;
			if (Photo != null)
			{
				string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "images");
				uniqueFileName = Guid.NewGuid().ToString() + "_" + Photo.FileName;
				string filePath = Path.Combine(uploadsFolder, uniqueFileName);
				using (var fileStream = new FileStream(filePath, FileMode.Create))
				{
					Photo.CopyTo(fileStream);
				}
			}
			return uniqueFileName;
		}
	}
}