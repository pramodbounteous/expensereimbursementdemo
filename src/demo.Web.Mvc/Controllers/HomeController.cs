using Abp.AspNetCore.Mvc.Authorization;
using demo.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace demo.Web.Controllers;

[AbpMvcAuthorize]
public class HomeController : demoControllerBase
{
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Expenses");
    }
}
