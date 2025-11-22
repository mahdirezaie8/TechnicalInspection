using App.Domain.Core.Contact.IAppServices;
using App.Domain.Core.Enums;
using Microsoft.AspNetCore.Mvc;

namespace App.EndPoint.MVC.Controllers
{
    public class OperatoreController : Controller
    {
        private readonly IRequestAppService requestApp;

        public OperatoreController(IRequestAppService RequestApp)
        {
            requestApp = RequestApp;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Management()
        {
            var requests = requestApp.GetAllRequest();
            if (requests.IsSuccess)
            {
                return View(requests.Data);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }
        public IActionResult UpdateApprove(int id)
        {
            var information = requestApp.GetInformationByIDForUpdate(id);
            if (information.IsSuccess)
            {
                var up = requestApp.UpdateRequest(information.Data!, StatusEnum.Approved);
                if (up.IsSuccess)
                {
                    return RedirectToAction("Management");
                }
                else
                {
                    var requests = requestApp.GetAllRequest();
                    ViewBag.Error = up.Message;
                    return View("Management",requests.Data);
                }
            }
            else
            {
                return RedirectToAction("Management");
            }
        }
        public IActionResult UpdateReject(int id)
        {
            var information = requestApp.GetInformationByIDForUpdate(id);
            if (information.IsSuccess)
            {
                var up = requestApp.UpdateRequest(information.Data!, StatusEnum.Rejected);
                if (up.IsSuccess)
                {
                    return RedirectToAction("Management");
                }
                else
                {
                    var requests = requestApp.GetAllRequest();
                    ViewBag.Error = up.Message;
                    return View("Management", requests.Data);
                }
            }
            else
            {
                return RedirectToAction("Management");
            }
        }
    }
}
