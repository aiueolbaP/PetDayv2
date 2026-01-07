using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.EnterpriseServices.Internal;

namespace PetDay.Models
{
    public class Usuario
    {
        [Key]
        public int idUser { get; set; }
        [Required]
        public string nombreUser { get; set; }
        [Required]
        public string apellidoUser { get; set; }
        [Required]
        public string emailUser { get; set; }
        [Required]
        public string passUser { get; set; }
        [Required]
        public string telefonoUser { get; set; }
        [Required]
        public string cedulaUser { get; set; }
        public string rol { get; set; } = "User";

        public virtual ICollection<Reserva> reservas { get; set; }

    }
}