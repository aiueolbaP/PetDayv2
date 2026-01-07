namespace PetDay.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Inicial2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Usuarios", "rol", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Usuarios", "rol");
        }
    }
}
