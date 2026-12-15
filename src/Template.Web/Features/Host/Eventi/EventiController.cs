using Microsoft.AspNetCore.Mvc;

namespace Template.Web.Features.Eventi
{
    public partial class EventiController : Controller
    {
        public virtual IActionResult Index()
        {
            return View();
        }
    }
}
