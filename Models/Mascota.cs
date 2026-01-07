using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;    

namespace PetDay.Models
{
    public class Mascota
    {
        [Key]
        public int idMascota { get; set; }
        [Required]
        public string nombreMascota { get; set; }
        [Required]
        public string razaMascota { get; set; }
        [Required]
        public string edadMascota { get; set; }
        
        [Required]
        public int idRefugio { get; set; }
       

        public string historialMedico { get; set; } //ruta para las vacunas
        [Required]
        public string temperamento { get; set; }
        [Required]

        public bool disponible { get; set; } = true;
        public virtual ICollection<Reserva> reservas { get; set; }

        public virtual Refugio Refugio { get; set; }
    }
}