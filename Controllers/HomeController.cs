using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Authorization;

namespace EmployeeManagement.Controllers;

[Authorize]
public class HomeController : Controller
{

    private readonly List<EmployeeModel> Employees = new()
    {
        new EmployeeModel { Id = 1, Name = "John Doe", Position = "Software Engineer", Salary = 60000 },
        new EmployeeModel { Id = 2, Name = "Jane Smith", Position = "Project Manager", Salary = 75000 },
        new EmployeeModel { Id = 3, Name = "Mike Johnson", Position = "QA Analyst", Salary = 50000 }
    };


    // public IActionResult Index()
    // {
    //     return View(Employees);
    // }

     private readonly EmployeeRepository _repository;

    public HomeController(EmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        var employees = await _repository.GetEmployees();
        return View(employees);
    }


    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
