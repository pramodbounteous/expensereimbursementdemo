using Abp.AspNetCore.Mvc.Authorization;
using demo.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace demo.Web.Controllers;

[AbpMvcAuthorize]
public class AboutController : demoControllerBase
{
    public ActionResult Index()
    {
        return View();
    }
}
