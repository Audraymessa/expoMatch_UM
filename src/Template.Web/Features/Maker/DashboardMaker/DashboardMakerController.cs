using Microsoft.AspNetCore.Mvc;

namespace Template.Web.Features.DashboardMaker
{
    public partial class DashboardMakerController : Controller
    {
        public virtual IActionResult Index()
        {
            return View();
        }
    }
}
