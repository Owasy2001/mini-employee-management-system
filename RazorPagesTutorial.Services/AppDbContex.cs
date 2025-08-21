
using Microsoft.EntityFrameworkCore;
using RazorPagesTutorial.Models;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;


using RazorPagesTutorial.Models;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace RazorPagesTutorial.Services
{
	public class AppDbContex : DbContext
	{
		public AppDbContex(DbContextOptions<AppDbContex> options)
			: base(options)
		{

		}

		public DbSet<Employee>emp{ get;set;}
	}
}
