using Microsoft.AspNetCore.Mvc;

namespace Template.Web.Features.PublicViews
{
    public partial class PublicViewsController : Controller
    {
        public virtual IActionResult Index()
        {
            return View();
        }
    }
}
