using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RazorPagesTutorial.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RazorPagesTutorial.Services
{
	public class SQLEmployeeRepository : IEmployyyeeRepository
	{
		private readonly AppDbContex context;

		public SQLEmployeeRepository(AppDbContex context) 
		{
			this.context = context;
		}
		public Employee Add(Employee newEmployee)
		{
			context.Database.ExecuteSqlRaw("spInsertEmployee {0},{1},{2},{3}",
				newEmployee.Name,
				newEmployee.Email,
				newEmployee.PhotoPath,
				newEmployee.Department);




			return newEmployee;	
		}

		public Employee Delete(int id)
		{
			Employee employee=context.emp.Find( id);
			if(employee != null) 
			{
				context.emp.Remove(employee);
				context.SaveChanges();
			}
			return employee;
		}

		public IEnumerable<DeptHeadCount> EmployeeCountByDept(Dept? dept)
		{

			IEnumerable<Employee> query = context.emp;
			if (dept.HasValue)
			{
				query = query.Where(e => e.Department == dept.Value);
			}
			return query.GroupBy(e => e.Department)
				.Select(g => new DeptHeadCount()
				{
					Department = g.Key.Value,
					Count = g.Count()
				}).ToList();
		}

		public IEnumerable<Employee> GetAllEmployees()
		{
			return context.emp
				.FromSqlRaw<Employee>("Select * FROM emp")
				.ToList();
		}

		public Employee GetEmployee(int id)
		{
			SqlParameter parameter=new SqlParameter("@Id",id);
			return context.emp
				.FromSqlRaw<Employee>("spGetEmployeeById @Id", parameter)
				.ToList()
				.FirstOrDefault();
		}

		public IEnumerable<Employee> Search(string searchTerm)
		{
			if (string.IsNullOrEmpty(searchTerm))
			{
				return context.emp;
			}
			return context.emp.Where(e => e.Name.Contains(searchTerm) ||
										   e.Email.Contains(searchTerm));
		}

		public Employee Update(Employee updatedEmployee)
		{
			var employee = context.emp.Attach(updatedEmployee);
			employee.State=Microsoft.EntityFrameworkCore.EntityState.Modified;
			context.SaveChanges();
			return updatedEmployee;
		}
	}
}
