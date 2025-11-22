using App.Domain.Core.Contact.IAppServices;
using App.Domain.Core.Dtos;
using App.EndPoint.MVC.Models;
using ClassLibrary1;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace App.EndPoint.MVC.Controllers
{
    public class RequestController : Controller
    {
        private readonly ICarModelAppService carModelAppService;
        private readonly ICarAppService carAppService;
        private readonly IUserAppService userAppService;
        private readonly IRequestAppService requestAppService;
        private readonly IOldCarRequestAppService oldCarRequestAppService;

        public RequestController(ICarModelAppService CarModelApp
            ,ICarAppService CarAppService
            ,IUserAppService UserAppService
            ,IRequestAppService RequestAppService
            ,IOldCarRequestAppService OldCarRequestAppService)
        {
            carModelAppService = CarModelApp;
            carAppService = CarAppService;
            userAppService = UserAppService;
            requestAppService = RequestAppService;
            oldCarRequestAppService = OldCarRequestAppService;
        }
        public IActionResult Index()
        {
            var models = carModelAppService.GetAllModel();
            ViewBag.Models = models.Data;
            return View();
        }
        [HttpPost]
        public IActionResult Index(RequestViewModel requestView)
        {
            var userdto = new CreateUserDto
            {
                FullName = requestView.FullName,
                Address = requestView.Address,
                PhoneNumber = requestView.PhoneNumber,
                NationalCode = requestView.NationalCode,
            };
            var userid = userAppService.CreateUser(userdto);
            if (userid.IsSuccess)
            {
                var cardto = new CreateCarDto
                {
                    UserId = userid.Data,
                    carModelId = requestView.CarModelId,
                    PlateNumber = requestView.PlateNumber,
                    ProductionYear = requestView.ProductionYear,
                };
                var carid=carAppService.CreateCar(cardto);
                if (carid.IsSuccess)
                {
                    var productyearcar = carAppService.GetProductYearCar(carid.Data);
                     var thisyear = new PersianCalendar().GetYear(DateTime.Now);
                    var newrequest = new CreateRequestDto
                    {
                        CarId = carid.Data,
                        UserId = userid.Data,
                        CreateAt=requestView.CreateAt,
                    };
                    if (thisyear-productyearcar>5)
                    {
                        var result=oldCarRequestAppService.CreateOldCarRequest(newrequest);
                        ViewBag.Error = result.Message;
                    }
                    else
                    {
                        var company=carAppService.GetCompanyByCarID(carid.Data);
                        var result=requestAppService.CreateRequest(newrequest,company);
                        ViewBag.Error = result.Message;
                    }
                }
                else
                {
                    ViewBag.Error = carid.Message;
                }
            }
            else
            {
                ViewBag.Error =userid.Message;
            }
            var models = carModelAppService.GetAllModel();
            ViewBag.Models = models.Data;
            return View();
        }
        public IActionResult Track()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Track(string nationalCode, string plateNumber)
        {
            var requestsuser=requestAppService.GetAllRequestUser(nationalCode, plateNumber);
            if (requestsuser.IsSuccess)
            {
                return View(requestsuser.Data);
            }
            else
            {
                ViewBag.Error=requestsuser.Message;  
                return View();
            }
        }
    }
}
