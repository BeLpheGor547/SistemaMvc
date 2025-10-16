using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SisremaPrueba.Migrations
{
    /// <inheritdoc />
    public partial class Migraion2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Grado",
                columns: table => new
                {
                    IDGRADO = table.Column<byte>(type: "tinyint", nullable: false),
                    NOMBRE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grado", x => x.IDGRADO);
                });

            migrationBuilder.CreateTable(
                name: "Periodo",
                columns: table => new
                {
                    IDPERIODO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Periodo", x => x.IDPERIODO);
                });

            migrationBuilder.CreateTable(
                name: "Seccion",
                columns: table => new
                {
                    IDSECCION = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seccion", x => x.IDSECCION);
                });

            migrationBuilder.CreateTable(
                name: "Matricula",
                columns: table => new
                {
                    IDMATRICULA = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IDPERIODO = table.Column<int>(type: "int", nullable: false),
                    FECHAINICIO = table.Column<DateTime>(type: "datetime", nullable: false),
                    FECHAFIN = table.Column<DateTime>(type: "datetime", nullable: false),
                    IDGRADO = table.Column<byte>(type: "tinyint", nullable: false),
                    IDSECCION = table.Column<int>(type: "int", nullable: false),
                    IIDALUMNO = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Matricula", x => x.IDMATRICULA);
                    table.ForeignKey(
                        name: "FK_Matricula_Alumno_IIDALUMNO",
                        column: x => x.IIDALUMNO,
                        principalTable: "Alumno",
                        principalColumn: "IIDALUMNO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Matricula_Grado_IDGRADO",
                        column: x => x.IDGRADO,
                        principalTable: "Grado",
                        principalColumn: "IDGRADO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Matricula_Periodo_IDPERIODO",
                        column: x => x.IDPERIODO,
                        principalTable: "Periodo",
                        principalColumn: "IDPERIODO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Matricula_Seccion_IDSECCION",
                        column: x => x.IDSECCION,
                        principalTable: "Seccion",
                        principalColumn: "IDSECCION",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Grado",
                columns: new[] { "IDGRADO", "NOMBRE" },
                values: new object[,]
                {
                    { (byte)1, "PRIMERO" },
                    { (byte)2, "SEGUNDO" },
                    { (byte)3, "TERCERO" }
                });

            migrationBuilder.InsertData(
                table: "Periodo",
                columns: new[] { "IDPERIODO", "NOMBRE" },
                values: new object[,]
                {
                    { 1, "2025" },
                    { 2, "2026" },
                    { 3, "2027" }
                });

            migrationBuilder.InsertData(
                table: "Seccion",
                columns: new[] { "IDSECCION", "NOMBRE" },
                values: new object[,]
                {
                    { 1, "A" },
                    { 2, "B" },
                    { 3, "C" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Matricula_IDGRADO",
                table: "Matricula",
                column: "IDGRADO");

            migrationBuilder.CreateIndex(
                name: "IX_Matricula_IDPERIODO",
                table: "Matricula",
                column: "IDPERIODO");

            migrationBuilder.CreateIndex(
                name: "IX_Matricula_IDSECCION",
                table: "Matricula",
                column: "IDSECCION");

            migrationBuilder.CreateIndex(
                name: "IX_Matricula_IIDALUMNO",
                table: "Matricula",
                column: "IIDALUMNO");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Matricula");

            migrationBuilder.DropTable(
                name: "Grado");

            migrationBuilder.DropTable(
                name: "Periodo");

            migrationBuilder.DropTable(
                name: "Seccion");
        }
    }
}
