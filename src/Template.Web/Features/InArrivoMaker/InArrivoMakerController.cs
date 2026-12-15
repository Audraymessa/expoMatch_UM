using Microsoft.AspNetCore.Mvc;

namespace Template.Web.Features.InArrivoMaker
{
    public partial class InArrivoMakerController : Controller
    {
        public virtual IActionResult Index()
        {
            return View();
        }
    }
}
