using Microsoft.AspNetCore.Mvc;

namespace Template.Web.Features.DettagliEvento
{
    public partial class DettagliEventoController : Controller
    {
        public virtual IActionResult Index()
        {
            return View();
        }
    }
}
