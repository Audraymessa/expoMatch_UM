using Microsoft.AspNetCore.Mvc;

namespace Template.Web.Features.Candidature
{
    public partial class CandidatureController : Controller
    {
        public virtual IActionResult Index()
        {
            return View();
        }
    }
}
