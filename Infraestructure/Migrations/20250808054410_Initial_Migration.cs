using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial_Migration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Role",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RegisterDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Role", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangePasswordRequired = table.Column<bool>(type: "bit", nullable: false),
                    RegisterDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                    table.ForeignKey(
                        name: "FK_User_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Subject",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Credits = table.Column<int>(type: "int", nullable: false),
                    RegisterDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subject", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subject_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SubjectInscription",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Observation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubjectInscription", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubjectInscription_Subject_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subject",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubjectInscription_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Role",
                columns: new[] { "Id", "Name", "RegisterDate" },
                values: new object[,]
                {
                    { 1, "Administrador", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Estudiante", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Maestro", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "ChangePasswordRequired", "Email", "FirstName", "LastName", "Password", "RegisterDate", "RoleId" },
                values: new object[,]
                {
                    { 1, false, "joseCastro@gmail.com", "José", "Castro", "AQAAAAIAAYagAAAAEFwW5jqLBqC/LEy9SL6abwWPAxYH4cWIoCmj4hOT9DavoD4xVocYuDXPdJp1q8qaoA==", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, false, "andresPerdomo@gmail.com", "Andrés", "Perdomo", "AQAAAAIAAYagAAAAEH6CI1ukag+2KnwX/turJtD13E/3WFDVLDYSYCqVGTvl6s3B1E114TzAJfy6I0cDJA==", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 3, false, "sofiaGomez@gmail.com", "Sofia", "Gomez", "AQAAAAIAAYagAAAAEArBJLABDijIqzd5t+Uzwg1fxTybUmAlqaUTNJN5rzMDKW5Fd7e4RbbNJhitx8EztQ==", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 4, false, "lauraCardenas@gmail.com", "Laura", "Cardenas", "AQAAAAIAAYagAAAAEArBJLABDijIqzd5t+Uzwg1fxTybUmAlqaUTNJN5rzMDKW5Fd7e4RbbNJhitx8EztQ==", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 5, false, "germanCaldas@gmail.com", "German", "Caldas", "AQAAAAIAAYagAAAAEArBJLABDijIqzd5t+Uzwg1fxTybUmAlqaUTNJN5rzMDKW5Fd7e4RbbNJhitx8EztQ==", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 6, false, "fernandoDiaz@gmail.com", "Fernando", "Diaz", "AQAAAAIAAYagAAAAEArBJLABDijIqzd5t+Uzwg1fxTybUmAlqaUTNJN5rzMDKW5Fd7e4RbbNJhitx8EztQ==", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 7, false, "valentinaDaza@gmail.com", "Valentina", "Daza", "AQAAAAIAAYagAAAAEArBJLABDijIqzd5t+Uzwg1fxTybUmAlqaUTNJN5rzMDKW5Fd7e4RbbNJhitx8EztQ==", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 }
                });

            migrationBuilder.InsertData(
                table: "Subject",
                columns: new[] { "Id", "Credits", "Name", "RegisterDate", "UserId" },
                values: new object[,]
                {
                    { 1, 3, "Matemáticas", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 2, 3, "Ciencias", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 3, 3, "Sociales", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 4, 3, "Física", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 5, 3, "Química", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 6, 3, "Electricidad", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 7, 3, "Programación", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 8, 3, "Inglés", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 9, 3, "Español", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7 },
                    { 10, 3, "Economía", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Subject_UserId",
                table: "Subject",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_SubjectInscription_SubjectId",
                table: "SubjectInscription",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_SubjectInscription_UserId",
                table: "SubjectInscription",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_User_RoleId",
                table: "User",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SubjectInscription");

            migrationBuilder.DropTable(
                name: "Subject");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "Role");
        }
    }
}
