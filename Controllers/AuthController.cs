using PetDay.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace PetDay.Controllers
{
    public class AuthController : Controller
    {

        private PetDayContext db = new PetDayContext();
            
        // GET: Auth

        public ActionResult Login() {

            if (User.Identity.IsAuthenticated){
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction("IndexAdmin", "Home");
                }
                else
                {
                    return RedirectToAction("IndexUsuario", "Home");
                }
            }
            return View();
        }

        // POST
        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            if(string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Por favor, ingrese correo y contraseña.";
                return View();
            }
            // Hash de la contraseña para comparar

            string hash = Hash(password);

            // Verificar credenciales

            var user = db.Usuarios.FirstOrDefault(u => u.emailUser == email && u.passUser == hash);

            if (user == null)
            {
                ViewBag.Error = "Correo o contraseña incorrectos.";
                return View();
            }

            //Crear cookie de autenticación con el rol del usuario

            var authTicket = new FormsAuthenticationTicket(
                1, //version
                user.emailUser, //correo de usuario
                DateTime.Now, //fecha de emisión
                DateTime.Now.AddHours(1), //fecha de expiración
                false, //persistencia
                user.rol //datos de usuario (rol)
                );
            // Encriptar el ticket
            string encryptedTicket = FormsAuthentication.Encrypt(authTicket);
            // Crear la cookie de autenticación http
            var authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
            // Agregar la cookie a la respuesta del navegador
            Response.Cookies.Add(authCookie);
            if (user.rol == "Admin")
            {
                return RedirectToAction("IndexAdmin", "Home");
            }
            else
            {
                return RedirectToAction("IndexUsuario", "Home");
            }
           

                
            
        }

        public ActionResult Register()
        {
            return RedirectToAction("Create", "Usuarios");
        }


        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login", "Auth");
        }

        // Función para hashear contraseñas para comparar
        private string Hash(string input)
        {
            using (SHA256 sha = SHA256.Create()) {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }
    }
}
