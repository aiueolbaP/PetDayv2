using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace PetDay.Models
{
    public class Reserva
    {
        [Key]
        public int idReserva { get; set; }
        [Required]
        public DateTime fecha { get; set; }
        [Required]
        public int duracionHoras { get; set; }
        [Required]
        public string observaciones { get; set; }
        [Required]
        public int idUser { get; set; }
        [Required]
        public int idMascota { get; set; }

        public virtual Usuario Usuario { get; set; }
        public virtual Mascota Mascota { get; set; }

    }
}