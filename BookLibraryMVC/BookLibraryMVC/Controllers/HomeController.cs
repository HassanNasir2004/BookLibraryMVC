using System.Web.Mvc;

namespace BookLibraryMVC.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            if (Session["Role"] != null && Session["Role"].ToString() == "Admin")
                return RedirectToAction("Dashboard", "Admin");

            if (Session["UserID"] != null)
                return RedirectToAction("Index", "Borrowing");

            return RedirectToAction("Login", "Account");
        }
    }
}
