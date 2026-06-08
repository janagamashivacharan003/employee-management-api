using EmployeeManagement.Api.Controllers;
using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EmployeeManagement.Tests;

[TestClass]
public class EmployeesControllerTests
{
    private AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [TestMethod]
    public async Task GetAll_ReturnsActiveEmployees()
    {
        using var context = CreateInMemoryContext();
        context.Employees.Add(new Employee { FirstName = "Alice", LastName = "A", Email = "a@a.com", Department = "Eng", Designation = "Dev", IsActive = true });
        context.Employees.Add(new Employee { FirstName = "Bob", LastName = "B", Email = "b@b.com", Department = "HR", Designation = "HR", IsActive = false });
        await context.SaveChangesAsync();

        var controller = new EmployeesController(context);
        var result = await controller.GetAll();

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        var list = ok.Value as List<Employee>;
        Assert.AreEqual(1, list!.Count);
    }

    [TestMethod]
    public async Task GetById_ReturnsNotFound_WhenMissing()
    {
        using var context = CreateInMemoryContext();
        var controller = new EmployeesController(context);
        var result = await controller.GetById(999);
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Create_AddsEmployee()
    {
        using var context = CreateInMemoryContext();
        var controller = new EmployeesController(context);
        var employee = new Employee { FirstName = "Test", LastName = "User", Email = "t@t.com", Department = "IT", Designation = "Analyst" };

        var result = await controller.Create(employee);

        Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        Assert.AreEqual(1, context.Employees.Count());
    }
}