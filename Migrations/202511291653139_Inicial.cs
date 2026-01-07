namespace PetDay.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Inicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Mascotas",
                c => new
                    {
                        idMascota = c.Int(nullable: false, identity: true),
                        nombreMascota = c.String(nullable: false),
                        razaMascota = c.String(nullable: false),
                        edadMascota = c.String(nullable: false),
                        idUser = c.Int(nullable: false),
                        idRefugio = c.Int(nullable: false),
                        historialMedico = c.String(nullable: false),
                        temperamento = c.String(nullable: false),
                        disponible = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.idMascota)
                .ForeignKey("dbo.Refugios", t => t.idRefugio, cascadeDelete: true)
                .Index(t => t.idRefugio);
            
            CreateTable(
                "dbo.Reservas",
                c => new
                    {
                        idReserva = c.Int(nullable: false, identity: true),
                        fecha = c.DateTime(nullable: false),
                        duracionHoras = c.Int(nullable: false),
                        observaciones = c.String(nullable: false),
                        idUser = c.Int(nullable: false),
                        idMascota = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.idReserva)
                .ForeignKey("dbo.Mascotas", t => t.idMascota, cascadeDelete: true)
                .ForeignKey("dbo.Usuarios", t => t.idUser, cascadeDelete: true)
                .Index(t => t.idUser)
                .Index(t => t.idMascota);
            
            CreateTable(
                "dbo.Usuarios",
                c => new
                    {
                        idUser = c.Int(nullable: false, identity: true),
                        nombreUser = c.String(nullable: false),
                        apellidoUser = c.String(nullable: false),
                        emailUser = c.String(nullable: false),
                        passUser = c.String(nullable: false),
                        telefonoUser = c.String(nullable: false),
                        cedulaUser = c.String(nullable: false),
                        documentoVacunasRuta = c.String(nullable: false),
                        preferencias = c.String(nullable: false),
                        activo = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.idUser);
            
            CreateTable(
                "dbo.Refugios",
                c => new
                    {
                        idRefugio = c.Int(nullable: false, identity: true),
                        nombreRefugio = c.String(nullable: false),
                        direccionRefugio = c.String(nullable: false),
                        telefonoRefugio = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.idRefugio);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Mascotas", "idRefugio", "dbo.Refugios");
            DropForeignKey("dbo.Reservas", "idUser", "dbo.Usuarios");
            DropForeignKey("dbo.Reservas", "idMascota", "dbo.Mascotas");
            DropIndex("dbo.Reservas", new[] { "idMascota" });
            DropIndex("dbo.Reservas", new[] { "idUser" });
            DropIndex("dbo.Mascotas", new[] { "idRefugio" });
            DropTable("dbo.Refugios");
            DropTable("dbo.Usuarios");
            DropTable("dbo.Reservas");
            DropTable("dbo.Mascotas");
        }
    }
}
