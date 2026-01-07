using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace PetDay.Models
{
    public class PetDayContext : DbContext
    {

        public PetDayContext() : base("name=PetDayContext"){}

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Mascota> Mascotas { get; set; }
        public DbSet<Refugio> Refugios { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

    }
}