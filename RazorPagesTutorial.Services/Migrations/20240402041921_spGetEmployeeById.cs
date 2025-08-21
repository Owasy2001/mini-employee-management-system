using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RazorPagesTutorial.Services.Migrations
{
    /// <inheritdoc />
    public partial class spGetEmployeeById : Migration
    {
        /// <inheritdoc />
        /// up method create a procedure
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            string procedure = @"Create Procedure spGetEmployeeById
                                    @Id int
                                    as Begin

                                    select * from emp
                                     where Id=@Id

                                      End ";
            migrationBuilder.Sql(procedure);

		}

        /// <inheritdoc />
        /// down method drop the procedure
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            string procedure = @"Drop Procedure spGetEmployeeById";
                                    
			migrationBuilder.Sql(procedure);

		}
    }
}
