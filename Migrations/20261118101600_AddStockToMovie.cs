using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieApplication.Migrations
{
    /// <inheritdoc />
    public partial class AddStockToMovie : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customer_Membershipstype_MembershipstypeId",
                schema: "dbo",
                table: "Customer");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerMovie_Customer_CustomersId",
                schema: "dbo",
                table: "CustomerMovie");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerMovie_Movie_MoviesId",
                schema: "dbo",
                table: "CustomerMovie");

            migrationBuilder.DropForeignKey(
                name: "FK_Movie_Genre_GenreId",
                schema: "dbo",
                table: "Movie");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Movie",
                schema: "dbo",
                table: "Movie");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Membershipstype",
                schema: "dbo",
                table: "Membershipstype");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Genre",
                schema: "dbo",
                table: "Genre");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Customer",
                schema: "dbo",
                table: "Customer");

            migrationBuilder.RenameTable(
                name: "Movie",
                schema: "dbo",
                newName: "T_Movie",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "Membershipstype",
                schema: "dbo",
                newName: "T_Membershipstype",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "Genre",
                schema: "dbo",
                newName: "T_Genre",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "Customer",
                schema: "dbo",
                newName: "T_Customer",
                newSchema: "dbo");

            migrationBuilder.RenameIndex(
                name: "IX_Movie_GenreId",
                schema: "dbo",
                table: "T_Movie",
                newName: "IX_T_Movie_GenreId");

            migrationBuilder.RenameIndex(
                name: "IX_Customer_MembershipstypeId",
                schema: "dbo",
                table: "T_Customer",
                newName: "IX_T_Customer_MembershipstypeId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "dbo",
                table: "T_Movie",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "Stock",
                schema: "dbo",
                table: "T_Movie",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsSubscribed",
                schema: "dbo",
                table: "T_Customer",
                type: "bit",
                nullable: false,
                defaultValue: false);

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

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerMovie_T_Customer_CustomersId",
                schema: "dbo",
                table: "CustomerMovie",
                column: "CustomersId",
                principalSchema: "dbo",
                principalTable: "T_Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerMovie_T_Movie_MoviesId",
                schema: "dbo",
                table: "CustomerMovie",
                column: "MoviesId",
                principalSchema: "dbo",
                principalTable: "T_Movie",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_T_Customer_T_Membershipstype_MembershipstypeId",
                schema: "dbo",
                table: "T_Customer",
                column: "MembershipstypeId",
                principalSchema: "dbo",
                principalTable: "T_Membershipstype",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_T_Movie_T_Genre_GenreId",
                schema: "dbo",
                table: "T_Movie",
                column: "GenreId",
                principalSchema: "dbo",
                principalTable: "T_Genre",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerMovie_T_Customer_CustomersId",
                schema: "dbo",
                table: "CustomerMovie");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerMovie_T_Movie_MoviesId",
                schema: "dbo",
                table: "CustomerMovie");

            migrationBuilder.DropForeignKey(
                name: "FK_T_Customer_T_Membershipstype_MembershipstypeId",
                schema: "dbo",
                table: "T_Customer");

            migrationBuilder.DropForeignKey(
                name: "FK_T_Movie_T_Genre_GenreId",
                schema: "dbo",
                table: "T_Movie");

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

            migrationBuilder.DropColumn(
                name: "Stock",
                schema: "dbo",
                table: "T_Movie");

            migrationBuilder.DropColumn(
                name: "IsSubscribed",
                schema: "dbo",
                table: "T_Customer");

            migrationBuilder.RenameTable(
                name: "T_Movie",
                schema: "dbo",
                newName: "Movie",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "T_Membershipstype",
                schema: "dbo",
                newName: "Membershipstype",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "T_Genre",
                schema: "dbo",
                newName: "Genre",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "T_Customer",
                schema: "dbo",
                newName: "Customer",
                newSchema: "dbo");

            migrationBuilder.RenameIndex(
                name: "IX_T_Movie_GenreId",
                schema: "dbo",
                table: "Movie",
                newName: "IX_Movie_GenreId");

            migrationBuilder.RenameIndex(
                name: "IX_T_Customer_MembershipstypeId",
                schema: "dbo",
                table: "Customer",
                newName: "IX_Customer_MembershipstypeId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "dbo",
                table: "Movie",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Movie",
                schema: "dbo",
                table: "Movie",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Membershipstype",
                schema: "dbo",
                table: "Membershipstype",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Genre",
                schema: "dbo",
                table: "Genre",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Customer",
                schema: "dbo",
                table: "Customer",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Customer_Membershipstype_MembershipstypeId",
                schema: "dbo",
                table: "Customer",
                column: "MembershipstypeId",
                principalSchema: "dbo",
                principalTable: "Membershipstype",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerMovie_Customer_CustomersId",
                schema: "dbo",
                table: "CustomerMovie",
                column: "CustomersId",
                principalSchema: "dbo",
                principalTable: "Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerMovie_Movie_MoviesId",
                schema: "dbo",
                table: "CustomerMovie",
                column: "MoviesId",
                principalSchema: "dbo",
                principalTable: "Movie",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Movie_Genre_GenreId",
                schema: "dbo",
                table: "Movie",
                column: "GenreId",
                principalSchema: "dbo",
                principalTable: "Genre",
                principalColumn: "Id");
        }
    }
}
