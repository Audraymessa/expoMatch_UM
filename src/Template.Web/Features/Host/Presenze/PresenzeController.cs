using Microsoft.AspNetCore.Mvc;

namespace Template.Web.Features.Presenze
{
    public partial class PresenzeController : Controller
    {
        public virtual IActionResult Index()
        {
            return View();
        }
    }
}
