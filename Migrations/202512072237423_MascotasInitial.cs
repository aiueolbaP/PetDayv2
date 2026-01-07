namespace PetDay.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MascotasInitial : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Mascotas", "idUser");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Mascotas", "idUser", c => c.Int(nullable: false));
        }
    }
}
