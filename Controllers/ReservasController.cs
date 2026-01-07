using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using PetDay.Models;

namespace PetDay.Controllers
{
    [Authorize]
    public class ReservasController : Controller
    {
        private PetDayContext db = new PetDayContext();

        // GET: Reservas
        public ActionResult Index()
        {
            var reservas = db.Reservas.Include(r => r.Mascota).Include(r => r.Usuario);
            return View(reservas.ToList());
        }

        public ActionResult MisReservas()
        {
            var user = db.Usuarios.FirstOrDefault(u => u.emailUser == User.Identity.Name);
            if (user == null)
            {
                
                return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
            }
            var reservas = db.Reservas.Where(r => r.idUser == user.idUser)
                                      .Include(r => r.Mascota)
                                      .Include(r => r.Usuario);
            return View(reservas.ToList());
        }

        // GET: Reservas/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Reserva reserva = db.Reservas.Find(id);
            if (reserva == null)
            {
                return HttpNotFound();
            }
            return View(reserva);
        }

        //GET
        public ActionResult Cancelar(int? id)
        {



            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var user = db.Usuarios.FirstOrDefault(u => u.emailUser == User.Identity.Name);
            if (user == null)
            {

                return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
            }
            var reserva = db.Reservas.FirstOrDefault(r => r.idUser == user.idUser && r.idReserva == id);

          
            if (reserva == null)
            {
                return HttpNotFound();
            }
           
            return View(reserva);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
