using RazorPagesTutorial.Models;
using System;
using System.Collections.Generic;
namespace RazorPagesTutorial.Services
{
	public interface IEmployyyeeRepository
	{
		IEnumerable<Employee> Search(string searchTerm);
		IEnumerable<Employee> GetAllEmployees();
		Employee GetEmployee(int id);
		Employee Update(Employee updatedEmployee);
		// create new Employee  information
		Employee Add(Employee newEmployee);
		// Delete  employee data
		Employee Delete(int id);
		IEnumerable<DeptHeadCount> EmployeeCountByDept(Dept? dept);
	}
}
