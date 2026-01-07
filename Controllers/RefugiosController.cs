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
    [Authorize(Roles = "Admin")]
    public class RefugiosController : Controller
    {
        private PetDayContext db = new PetDayContext();

        // GET: Refugios
        public ActionResult Index()
        {
            return View(db.Refugios.ToList());
        }

       
        public ActionResult IndexAdmin()
        {
            return View(db.Refugios.ToList());
        }

        // GET: Refugios/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Refugio refugio = db.Refugios.Find(id);
            if (refugio == null)
            {
                return HttpNotFound();
            }
            return View(refugio);
        }

        // GET: Refugios/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Refugios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "idRefugio,nombreRefugio,direccionRefugio,telefonoRefugio")] Refugio refugio)
        {
            if (ModelState.IsValid)
            {
                db.Refugios.Add(refugio);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(refugio);
        }

        // GET: Refugios/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Refugio refugio = db.Refugios.Find(id);
            if (refugio == null)
            {
                return HttpNotFound();
            }
            return View(refugio);
        }

        // POST: Refugios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "idRefugio,nombreRefugio,direccionRefugio,telefonoRefugio")] Refugio refugio)
        {
            if (ModelState.IsValid)
            {
                db.Entry(refugio).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(refugio);
        }

        // GET: Refugios/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Refugio refugio = db.Refugios.Find(id);
            if (refugio == null)
            {
                return HttpNotFound();
            }
            return View(refugio);
        }

        // POST: Refugios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Refugio refugio = db.Refugios.Find(id);
            db.Refugios.Remove(refugio);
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
