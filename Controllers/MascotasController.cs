using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using PetDay.Models;

namespace PetDay.Controllers
{
   
    public class MascotasController : Controller
    {
        private PetDayContext db = new PetDayContext();

        // GET: Mascotas
        [Authorize]
        public ActionResult Index()
        {
            var mascotas = db.Mascotas.Include(m => m.Refugio);
            return View(db.Mascotas.ToList());
        }

        [Authorize(Roles = "Admin")]
        public ActionResult IndexAdmin()
        {
            var mascotas = db.Mascotas.Include(m => m.Refugio);
            return View(db.Mascotas.ToList());
        }

        // GET: Mascotas/Details/5
        [Authorize]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Mascota mascota = db.Mascotas.Find(id);
            if (mascota == null)
            {
                return HttpNotFound();
            }
            return View(mascota);
        }

        // GET: Mascotas/Create
        [Authorize(Roles = "Admin")]
        public ActionResult Create()
        {
            ViewBag.idRefugio = new SelectList(db.Refugios, "idRefugio", "nombreRefugio");
            return View();
        }

        // POST: Mascotas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult Create([Bind(Include = "idMascota,nombreMascota,razaMascota,edadMascota,temperamento,disponible,idRefugio")] Mascota mascota, HttpPostedFileBase vacunaFile)
        {
            if (ModelState.IsValid)
            {

                if (vacunaFile != null && vacunaFile.ContentLength > 0)
                {
                    //validar el formato del archivo
                    string ext = Path.GetExtension(vacunaFile.FileName).ToLower();
                    if (ext != ".pdf" && ext != ".jpg" && ext != ".png")
                    {
                        ModelState.AddModelError("", "Formato no permitido.");
                        ViewBag.idRefugio = new SelectList(db.Refugios, "idRefugio", "nombreRefugio", mascota.idRefugio);
                        return View(mascota);
                    }


                    string folder = Server.MapPath("~/Uploads/Vacunas/");
                    Directory.CreateDirectory(folder); // Ensure the directory exists

                    string fileName = Guid.NewGuid() + Path.GetExtension(vacunaFile.FileName);
                    string fullPath = Path.Combine(folder, fileName);

                    vacunaFile.SaveAs(fullPath);



                    mascota.historialMedico = "/Uploads/Vacunas/" + fileName;
                }

                db.Mascotas.Add(mascota);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.idRefugio = new SelectList(db.Refugios, "idRefugio", "nombreRefugio", mascota.idRefugio);
            return View(mascota);
        }

        // GET: Mascotas/Edit/5
        [Authorize(Roles ="Admin")]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Mascota mascota = db.Mascotas.Find(id);
            if (mascota == null)
            {
                return HttpNotFound();
            }
            ViewBag.idRefugio = new SelectList(db.Refugios, "idRefugio", "nombreRefugio");
            return View(mascota);
        }

        // POST: Mascotas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize (Roles ="Admin")]
        public ActionResult Edit([Bind(Include = "idMascota,nombreMascota,razaMascota,edadMascota,idRefugio,temperamento,disponible")] Mascota mascota, HttpPostedFileBase vacunaFile)
        {

                if (ModelState.IsValid)
                {

                    if (vacunaFile != null && vacunaFile.ContentLength > 0)
                    {
                        //validar el formato del archivo
                        string ext = Path.GetExtension(vacunaFile.FileName).ToLower();
                        if (ext != ".pdf" && ext != ".jpg" && ext != ".png")
                        {
                            ModelState.AddModelError("", "Formato no permitido.");
                            ViewBag.idRefugio = new SelectList(db.Refugios, "idRefugio", "nombreRefugio", mascota.idRefugio);
                            return View(mascota);
                        }


                        string folder = Server.MapPath("~/Uploads/Vacunas/");
                        Directory.CreateDirectory(folder); // Ensure the directory exists

                        string fileName = Guid.NewGuid() + Path.GetExtension(vacunaFile.FileName);
                        string fullPath = Path.Combine(folder, fileName);

                        vacunaFile.SaveAs(fullPath);



                        mascota.historialMedico = "/Uploads/Vacunas/" + fileName;
                    }

                    db.Entry(mascota).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                ViewBag.idRefugio = new SelectList(db.Refugios, "idRefugio", "nombreRefugio", mascota.idRefugio);
                return View(mascota);


         
        }

        // GET: Mascotas/Delete/5
        [Authorize(Roles = "Admin")]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Mascota mascota = db.Mascotas.Find(id);
            if (mascota == null)
            {
                return HttpNotFound();
            }
            return View(mascota);
        }

        // POST: Mascotas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult DeleteConfirmed(int id)
        {
            Mascota mascota = db.Mascotas.Find(id);
            db.Mascotas.Remove(mascota);
            db.SaveChanges();
            return RedirectToAction("Index");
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
