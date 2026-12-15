using Microsoft.AspNetCore.Mvc;

namespace Template.Web.Features.DashBoardHost
{
    public partial class DashboardHostController : Controller
    {
        public virtual IActionResult Index()
        {
            return View();
        }
    }
}
