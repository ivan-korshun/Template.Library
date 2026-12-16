using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Template.Library.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "authors",
                columns: table => new
                {
                    serialnumber = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    fullname = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    country = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    birthday = table.Column<DateOnly>(type: "date", precision: 0, nullable: true),
                    famous = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_authors", x => x.serialnumber);
                });

            migrationBuilder.CreateTable(
                name: "books",
                columns: table => new
                {
                    serialnumber = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    pagecount = table.Column<short>(type: "smallint", nullable: false),
                    genre = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    available = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    addedat = table.Column<DateTime>(type: "timestamp(0) with time zone", precision: 0, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_books", x => x.serialnumber);
                });

            migrationBuilder.CreateTable(
                name: "bookauthors",
                columns: table => new
                {
                    booksn = table.Column<int>(type: "integer", nullable: false),
                    authorsn = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bookauthors", x => new { x.booksn, x.authorsn });
                    table.ForeignKey(
                        name: "fk_bookauthors_authors_authorsn",
                        column: x => x.authorsn,
                        principalTable: "authors",
                        principalColumn: "serialnumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_bookauthors_books_booksn",
                        column: x => x.booksn,
                        principalTable: "books",
                        principalColumn: "serialnumber",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_authors_fullname",
                table: "authors",
                column: "fullname",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_authors_id",
                table: "authors",
                column: "id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_bookauthors_authorsn",
                table: "bookauthors",
                column: "authorsn");

            migrationBuilder.CreateIndex(
                name: "ix_books_id",
                table: "books",
                column: "id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_books_title",
                table: "books",
                column: "title");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bookauthors");

            migrationBuilder.DropTable(
                name: "authors");

            migrationBuilder.DropTable(
                name: "books");
        }
    }
}
