namespace PetDay.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateUsuarios : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Usuarios", "documentoVacunasRuta");
            DropColumn("dbo.Usuarios", "preferencias");
            DropColumn("dbo.Usuarios", "activo");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Usuarios", "activo", c => c.Boolean(nullable: false));
            AddColumn("dbo.Usuarios", "preferencias", c => c.String(nullable: false));
            AddColumn("dbo.Usuarios", "documentoVacunasRuta", c => c.String(nullable: false));
        }
    }
}
