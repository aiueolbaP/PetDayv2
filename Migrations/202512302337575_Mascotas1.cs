namespace PetDay.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Mascotas1 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Mascotas", "historialMedico", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Mascotas", "historialMedico", c => c.String(nullable: false));
        }
    }
}
