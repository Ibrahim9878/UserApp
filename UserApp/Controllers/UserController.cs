using Microsoft.AspNetCore.Mvc;
using User_DAL.Repositories.Abstracts;

namespace UserApp.Controllers;

public class UserController : Controller
{
    private readonly IUserRepo _userRepo;
    public UserController(IUserRepo userRepo)
    {
        _userRepo = userRepo;
    }
    [HttpGet]
    public IActionResult GetAll()
    {
        var users = _userRepo.GetAllAsync().Result;
        return View(users);
    }
    public IActionResult GetById(int id)
    {
        return View();
    }
    public IActionResult Create()
    {

        return View();
    }
    public IActionResult Update(int id)
    {
        return View();
    }
    public IActionResult Delete(int id)
    {
        return View();
    }
}
