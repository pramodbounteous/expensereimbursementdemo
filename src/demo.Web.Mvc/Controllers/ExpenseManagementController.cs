using Microsoft.AspNetCore.Mvc;
using demo.Controllers;
using Abp.Authorization;
using demo.Authorization;

namespace demo.Web.Controllers
{
    [AbpAuthorize(PermissionNames.Pages_Users)]
    public class ExpenseManagementController : demoControllerBase
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}