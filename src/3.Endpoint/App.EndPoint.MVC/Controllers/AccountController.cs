using App.Domain.Core.Contact.IAppServices;
using App.Domain.Core.Dtos;
using App.Domain.Core.Entities;
using App.EndPoint.MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace App.EndPoint.MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IOperatoreAppService operatoreApp;
        public AccountController(IOperatoreAppService operatoreAppService)
        {
            operatoreApp = operatoreAppService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginViewModel loginViewModel)
        {
           var user= operatoreApp.Login(loginViewModel.UserName, loginViewModel.Password);
            if(user.IsSuccess)
            {
                return RedirectToAction("Index", "Operatore");
            }
            else
            {
                ViewBag.Error=user.Message;
                return View();
            }
        }
       public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(OperatoreRegister operatore)
        {
            var register = operatoreApp.Register(operatore);
            if(register.IsSuccess)
            {
                return RedirectToAction("Login");
            }
            else
            {
                ViewBag.Error = register.Message;
                return View();
            }
        }
    }
}
