using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TurboKartingApp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GokartStatus",
                columns: table => new
                {
                    IdGokartStatus = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GokartStatus", x => x.IdGokartStatus);
                });

            migrationBuilder.CreateTable(
                name: "RideStatus",
                columns: table => new
                {
                    IdRideStatus = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RideStatus", x => x.IdRideStatus);
                });

            migrationBuilder.CreateTable(
                name: "Gokart",
                columns: table => new
                {
                    IdGokart = table.Column<Guid>(type: "uuid", nullable: false),
                    Number = table.Column<int>(type: "integer", nullable: false),
                    HorsePower = table.Column<int>(type: "integer", nullable: false),
                    MechanicalNote = table.Column<string>(type: "text", nullable: false),
                    IdGokartStatus = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gokart", x => x.IdGokart);
                    table.ForeignKey(
                        name: "FK_Gokart_GokartStatus_IdGokartStatus",
                        column: x => x.IdGokartStatus,
                        principalTable: "GokartStatus",
                        principalColumn: "IdGokartStatus",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ride",
                columns: table => new
                {
                    IdRide = table.Column<Guid>(type: "uuid", nullable: false),
                    RideTime = table.Column<int>(type: "integer", nullable: false),
                    RideStartTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EmployeeNote = table.Column<string>(type: "text", nullable: false),
                    IdGokart = table.Column<Guid>(type: "uuid", nullable: false),
                    IdRideStatus = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ride", x => x.IdRide);
                    table.ForeignKey(
                        name: "FK_Ride_Gokart_IdGokart",
                        column: x => x.IdGokart,
                        principalTable: "Gokart",
                        principalColumn: "IdGokart",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ride_RideStatus_IdRideStatus",
                        column: x => x.IdRideStatus,
                        principalTable: "RideStatus",
                        principalColumn: "IdRideStatus",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "GokartStatus",
                columns: new[] { "IdGokartStatus", "Name" },
                values: new object[,]
                {
                    { new Guid("8f68d3bb-b035-432b-a764-5543d6ca86cd"), "At service" },
                    { new Guid("d2201dfa-c798-4183-9c0f-842b45818587"), "Available" }
                });

            migrationBuilder.InsertData(
                table: "RideStatus",
                columns: new[] { "IdRideStatus", "Name" },
                values: new object[,]
                {
                    { new Guid("279f55fc-4a79-44af-beba-e0a264de6e1e"), "In progress" },
                    { new Guid("38eb7ef1-3cf7-4bba-8ed9-9bc4d87fc3f5"), "Finished" },
                    { new Guid("3ab8e956-5329-40af-b0f1-83c5b010e545"), "Waiting for finish" }
                });

            migrationBuilder.InsertData(
                table: "Gokart",
                columns: new[] { "IdGokart", "HorsePower", "IdGokartStatus", "MechanicalNote", "Number" },
                values: new object[,]
                {
                    { new Guid("53a16437-11fc-4b8d-bb23-f0edb2e77b31"), 15, new Guid("d2201dfa-c798-4183-9c0f-842b45818587"), "All good.", 2 },
                    { new Guid("565fc752-e930-417d-b242-30acb1ee3496"), 22, new Guid("d2201dfa-c798-4183-9c0f-842b45818587"), "Minor dents on the bumper, but works, might need repairs in the future.", 1 },
                    { new Guid("710c286b-51a2-4c44-9a0a-57d6355187a6"), 25, new Guid("d2201dfa-c798-4183-9c0f-842b45818587"), "All good.", 4 },
                    { new Guid("72289c38-26bf-4e35-8692-6b794fe617a2"), 10, new Guid("8f68d3bb-b035-432b-a764-5543d6ca86cd"), "Broken bumper.", 3 }
                });

            migrationBuilder.InsertData(
                table: "Ride",
                columns: new[] { "IdRide", "EmployeeNote", "IdGokart", "IdRideStatus", "RideStartTime", "RideTime" },
                values: new object[,]
                {
                    { new Guid("096cd31e-72c7-4987-b998-77e132fca9d8"), "Pregnat women driving.", new Guid("72289c38-26bf-4e35-8692-6b794fe617a2"), new Guid("38eb7ef1-3cf7-4bba-8ed9-9bc4d87fc3f5"), new DateTime(2025, 11, 27, 16, 33, 0, 0, DateTimeKind.Utc), 30 },
                    { new Guid("284d4490-9082-4092-a1af-f83c85398acc"), "Pay attention, reckless driver.", new Guid("565fc752-e930-417d-b242-30acb1ee3496"), new Guid("279f55fc-4a79-44af-beba-e0a264de6e1e"), new DateTime(2025, 11, 27, 12, 35, 0, 0, DateTimeKind.Utc), 60 },
                    { new Guid("75237fb5-e39d-4e3f-8b52-6b405ff833e0"), "None.", new Guid("710c286b-51a2-4c44-9a0a-57d6355187a6"), new Guid("38eb7ef1-3cf7-4bba-8ed9-9bc4d87fc3f5"), new DateTime(2025, 11, 28, 23, 30, 0, 0, DateTimeKind.Utc), 30 },
                    { new Guid("a08735f6-622c-4b8d-bf7d-8bc7fb3331eb"), "Kid driving.", new Guid("53a16437-11fc-4b8d-bb23-f0edb2e77b31"), new Guid("38eb7ef1-3cf7-4bba-8ed9-9bc4d87fc3f5"), new DateTime(2025, 11, 27, 15, 22, 0, 0, DateTimeKind.Utc), 30 },
                    { new Guid("aaa6472b-10ec-4316-8a0f-aa72c8623392"), "Old man driving.", new Guid("53a16437-11fc-4b8d-bb23-f0edb2e77b31"), new Guid("38eb7ef1-3cf7-4bba-8ed9-9bc4d87fc3f5"), new DateTime(2025, 11, 27, 13, 45, 0, 0, DateTimeKind.Utc), 30 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Gokart_IdGokartStatus",
                table: "Gokart",
                column: "IdGokartStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Gokart_MechanicalNote",
                table: "Gokart",
                column: "MechanicalNote")
                .Annotation("Npgsql:IndexMethod", "GIN")
                .Annotation("Npgsql:TsVectorConfig", "english");

            migrationBuilder.CreateIndex(
                name: "IX_Ride_EmployeeNote",
                table: "Ride",
                column: "EmployeeNote")
                .Annotation("Npgsql:IndexMethod", "GIN")
                .Annotation("Npgsql:TsVectorConfig", "english");

            migrationBuilder.CreateIndex(
                name: "IX_Ride_IdGokart",
                table: "Ride",
                column: "IdGokart");

            migrationBuilder.CreateIndex(
                name: "IX_Ride_IdRideStatus",
                table: "Ride",
                column: "IdRideStatus");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Ride");

            migrationBuilder.DropTable(
                name: "Gokart");

            migrationBuilder.DropTable(
                name: "RideStatus");

            migrationBuilder.DropTable(
                name: "GokartStatus");
        }
    }
}
