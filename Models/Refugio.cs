using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PetDay.Models
{
    public class Refugio
    {
        [Key]
        public int idRefugio { get; set; }
        [Required]
        public string nombreRefugio { get; set; }
        [Required]
        public string direccionRefugio { get; set; }
        [Required]
        public string telefonoRefugio { get; set; }
        public virtual ICollection <Mascota> mascotas { get; set; }


    }
}
        