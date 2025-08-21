
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RazorPagesTutorial.Models
{
	public class Employee
	{
		public int Id { get; set; }
		[Required(ErrorMessage = "Name is required")]
		[MinLength(3, ErrorMessage = "Name should contain at least 3 characters")]
		public string Name { get; set; }
		[Required]
		//for email 2 email match
		[RegularExpression(@"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$",
			ErrorMessage = "Invalid Email Format")]
		//for display which email required
		[Display(Name = "Office Email")]
		public string Email { get; set; }

		public string? PhotoPath { get; set; } // PhotoPath is now optional

		[Required(ErrorMessage = "Department is required")]
		public Dept? Department { get; set; }
	}
}