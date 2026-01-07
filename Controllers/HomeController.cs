using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PetDay.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        public ActionResult IndexUsuario()
        {
            return View();
        }

        public ActionResult IndexAdmin()
        {
            return View();
        }


    }
}