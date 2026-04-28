using Microsoft.AspNetCore.Mvc;
using demo.Controllers;
using Abp.Authorization;

namespace demo.Web.Controllers
{
    [AbpAuthorize]
    public class ExpensesController : demoControllerBase
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}