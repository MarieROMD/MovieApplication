
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieApplication.Migrations
{
    public partial class RenameTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Supprimer temporairement les clés étrangères
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerMovie_Customers_CustomersId",
                table: "CustomerMovie");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerMovie_Movies_MoviesId",
                table: "CustomerMovie");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Membershipstypes_MembershipstypeId",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Movies_Genres_GenreId",
                table: "Movies");

            // Supprimer temporairement les clés primaires
            migrationBuilder.DropPrimaryKey(
                name: "PK_Movies",
                table: "Movies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Membershipstypes",
                table: "Membershipstypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Genres",
                table: "Genres");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Customers",
                table: "Customers");

            migrationBuilder.EnsureSchema(name: "dbo");

            // Renommer les tables existantes sans supprimer leurs données
            migrationBuilder.RenameTable(
                name: "CustomerMovie",
                newName: "T_CustomerMovie",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "Movies",
                newName: "T_Movie",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "Membershipstypes",
                newName: "T_Membershipstype",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "Genres",
                newName: "T_Genre",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "Customers",
                newName: "T_Customer",
                newSchema: "dbo");

            // Renommer les index
            migrationBuilder.RenameIndex(
                name: "IX_Movies_GenreId",
                schema: "dbo",
                table: "T_Movie",
                newName: "IX_T_Movie_GenreId");

            migrationBuilder.RenameIndex(
                name: "IX_Customers_MembershipstypeId",
                schema: "dbo",
                table: "T_Customer",
                newName: "IX_T_Customer_MembershipstypeId");

            // Recréer les clés primaires
            migrationBuilder.AddPrimaryKey(
                name: "PK_T_Movie",
                schema: "dbo",
                table: "T_Movie",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_T_Membershipstype",
                schema: "dbo",
                table: "T_Membershipstype",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_T_Genre",
                schema: "dbo",
                table: "T_Genre",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_T_Customer",
                schema: "dbo",
                table: "T_Customer",
                column: "Id");

            // Recréer les clés étrangères
            migrationBuilder.AddForeignKey(
                name: "FK_T_Customer_T_Membershipstype_MembershipstypeId",
                schema: "dbo",
                table: "T_Customer",
                column: "MembershipstypeId",
                principalSchema: "dbo",
                principalTable: "T_Membershipstype",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_T_CustomerMovie_T_Customer_CustomersId",
                schema: "dbo",
                table: "T_CustomerMovie",
                column: "CustomersId",
                principalSchema: "dbo",
                principalTable: "T_Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_T_CustomerMovie_T_Movie_MoviesId",
                schema: "dbo",
                table: "T_CustomerMovie",
                column: "MoviesId",
                principalSchema: "dbo",
                principalTable: "T_Movie",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_T_Movie_T_Genre_GenreId",
                schema: "dbo",
                table: "T_Movie",
                column: "GenreId",
                principalSchema: "dbo",
                principalTable: "T_Genre",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Supprimer les clés étrangères créées par Up()
            migrationBuilder.DropForeignKey(
                name: "FK_T_Customer_T_Membershipstype_MembershipstypeId",
                schema: "dbo",
                table: "T_Customer");

            migrationBuilder.DropForeignKey(
                name: "FK_T_CustomerMovie_T_Customer_CustomersId",
                schema: "dbo",
                table: "T_CustomerMovie");

            migrationBuilder.DropForeignKey(
                name: "FK_T_CustomerMovie_T_Movie_MoviesId",
                schema: "dbo",
                table: "T_CustomerMovie");

            migrationBuilder.DropForeignKey(
                name: "FK_T_Movie_T_Genre_GenreId",
                schema: "dbo",
                table: "T_Movie");

            // Supprimer les clés primaires
            migrationBuilder.DropPrimaryKey(
                name: "PK_T_Movie",
                schema: "dbo",
                table: "T_Movie");

            migrationBuilder.DropPrimaryKey(
                name: "PK_T_Membershipstype",
                schema: "dbo",
                table: "T_Membershipstype");

            migrationBuilder.DropPrimaryKey(
                name: "PK_T_Genre",
                schema: "dbo",
                table: "T_Genre");

            migrationBuilder.DropPrimaryKey(
                name: "PK_T_Customer",
                schema: "dbo",
                table: "T_Customer");

            // Restaurer les noms d'origine
            migrationBuilder.RenameTable(
                name: "T_CustomerMovie",
                schema: "dbo",
                newName: "CustomerMovie");

            migrationBuilder.RenameTable(
                name: "T_Movie",
                schema: "dbo",
                newName: "Movies");

            migrationBuilder.RenameTable(
                name: "T_Membershipstype",
                schema: "dbo",
                newName: "Membershipstypes");

            migrationBuilder.RenameTable(
                name: "T_Genre",
                schema: "dbo",
                newName: "Genres");

            migrationBuilder.RenameTable(
                name: "T_Customer",
                schema: "dbo",
                newName: "Customers");

            // Restaurer les index
            migrationBuilder.RenameIndex(
                name: "IX_T_Movie_GenreId",
                schema: "dbo",
                table: "Movies",
                newName: "IX_Movies_GenreId");

            migrationBuilder.RenameIndex(
                name: "IX_T_Customer_MembershipstypeId",
                schema: "dbo",
                table: "Customers",
                newName: "IX_Customers_MembershipstypeId");

            // Restaurer les clés primaires
            migrationBuilder.AddPrimaryKey(
                name: "PK_Movies",
                table: "Movies",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Membershipstypes",
                table: "Membershipstypes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Genres",
                table: "Genres",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Customers",
                table: "Customers",
                column: "Id");

            // Restaurer les clés étrangères
            migrationBuilder.AddForeignKey(
                name: "FK_CustomerMovie_Customers_CustomersId",
                table: "CustomerMovie",
                column: "CustomersId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerMovie_Movies_MoviesId",
                table: "CustomerMovie",
                column: "MoviesId",
                principalTable: "Movies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Membershipstypes_MembershipstypeId",
                table: "Customers",
                column: "MembershipstypeId",
                principalTable: "Membershipstypes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Movies_Genres_GenreId",
                table: "Movies",
                column: "GenreId",
                principalTable: "Genres",
                principalColumn: "Id");
        }
    }
}
