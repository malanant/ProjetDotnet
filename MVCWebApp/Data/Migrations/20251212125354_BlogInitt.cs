using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVCWebApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class BlogInitt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop FK Articles -> Utilisateurs si elle existe
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Articles_Utilisateurs_AuteurId')
BEGIN
    ALTER TABLE [Articles] DROP CONSTRAINT [FK_Articles_Utilisateurs_AuteurId];
END
");

            // Drop FK Commentaires -> Utilisateurs si elle existe
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Commentaires_Utilisateurs_AuteurId')
BEGIN
    ALTER TABLE [Commentaires] DROP CONSTRAINT [FK_Commentaires_Utilisateurs_AuteurId];
END
");

            // Drop table Utilisateurs si elle existe
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'[dbo].[Utilisateurs]', N'U') IS NOT NULL
BEGIN
    DROP TABLE [dbo].[Utilisateurs];
END
");

            // Drop index IX_Commentaires_AuteurId si existe
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Commentaires_AuteurId' AND object_id = OBJECT_ID('Commentaires'))
BEGIN
    DROP INDEX [IX_Commentaires_AuteurId] ON [Commentaires];
END
");

            migrationBuilder.AlterColumn<string>(
                name: "AuteurId",
                table: "Articles",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Articles_AspNetUsers_AuteurId",
                table: "Articles",
                column: "AuteurId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Articles_AspNetUsers_AuteurId",
                table: "Articles");

            migrationBuilder.AlterColumn<int>(
                name: "AuteurId",
                table: "Articles",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "Utilisateurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MotDePasse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilisateurs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Commentaires_AuteurId",
                table: "Commentaires",
                column: "AuteurId");

            migrationBuilder.AddForeignKey(
                name: "FK_Articles_Utilisateurs_AuteurId",
                table: "Articles",
                column: "AuteurId",
                principalTable: "Utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Commentaires_Utilisateurs_AuteurId",
                table: "Commentaires",
                column: "AuteurId",
                principalTable: "Utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
