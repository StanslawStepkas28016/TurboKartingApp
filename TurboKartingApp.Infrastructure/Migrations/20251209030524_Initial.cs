using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TurboKartingApp.Infrastructure.Migrations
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
                    HorsePowerPerRide = table.Column<int>(type: "integer", nullable: false),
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
                    { new Guid("f10676d9-c0b7-4a8e-8443-7f2908761d67"), "At service" },
                    { new Guid("fbe9747a-beb3-42f7-89c3-e17624e74e61"), "Available" }
                });

            migrationBuilder.InsertData(
                table: "RideStatus",
                columns: new[] { "IdRideStatus", "Name" },
                values: new object[,]
                {
                    { new Guid("0cada350-c11c-4016-a317-a4c08d6d6646"), "Waiting for finish" },
                    { new Guid("18d40771-99ac-41b8-9943-c273fa0c0e20"), "In progress" },
                    { new Guid("6d7ae285-a83f-4ca8-ba86-b7c19b51f9f4"), "Finished" }
                });

            migrationBuilder.InsertData(
                table: "Gokart",
                columns: new[] { "IdGokart", "HorsePower", "IdGokartStatus", "MechanicalNote", "Number" },
                values: new object[,]
                {
                    { new Guid("31183006-9045-4e8e-82b2-e82556b51a39"), 15, new Guid("fbe9747a-beb3-42f7-89c3-e17624e74e61"), "Good tires.", 2 },
                    { new Guid("5744e180-5f52-4818-af69-37ea3548e4a0"), 13, new Guid("fbe9747a-beb3-42f7-89c3-e17624e74e61"), "None.", 8 },
                    { new Guid("86bbc4a1-ce83-43d1-91b7-1413759df01d"), 13, new Guid("fbe9747a-beb3-42f7-89c3-e17624e74e61"), "Will need repairs soon.", 5 },
                    { new Guid("951cd403-49ed-4782-99bc-d8ca6ca4dfe2"), 25, new Guid("fbe9747a-beb3-42f7-89c3-e17624e74e61"), "Everything good.", 6 },
                    { new Guid("97134e22-ce6a-4d98-bed8-b1d66a7cf13a"), 13, new Guid("fbe9747a-beb3-42f7-89c3-e17624e74e61"), "None.", 9 },
                    { new Guid("a866bedf-dadf-45e3-8840-36527cfe3075"), 10, new Guid("f10676d9-c0b7-4a8e-8443-7f2908761d67"), "Broken bumper.", 3 },
                    { new Guid("ae60132e-d071-4215-8834-20c0d619ffa6"), 22, new Guid("fbe9747a-beb3-42f7-89c3-e17624e74e61"), "Minor dents on the bumper, but works, might need repairs in the future.", 1 },
                    { new Guid("dfb309df-a6f9-4db0-8733-5d0b5ab32c97"), 13, new Guid("fbe9747a-beb3-42f7-89c3-e17624e74e61"), "New gokart from factory.", 10 },
                    { new Guid("f181ccea-7930-4e24-9c68-00555fe428a2"), 13, new Guid("fbe9747a-beb3-42f7-89c3-e17624e74e61"), "Bumper fixed recently, otherwise good.", 7 },
                    { new Guid("f55f5797-f1f9-4d5b-b63f-06ffc94075e4"), 25, new Guid("f10676d9-c0b7-4a8e-8443-7f2908761d67"), "Broken gearbox.", 4 }
                });

            migrationBuilder.InsertData(
                table: "Ride",
                columns: new[] { "IdRide", "EmployeeNote", "HorsePowerPerRide", "IdGokart", "IdRideStatus", "RideStartTime", "RideTime" },
                values: new object[,]
                {
                    { new Guid("3fa4f076-c208-480b-bb11-0d963dc65a2d"), "Old man driving.", 15, new Guid("31183006-9045-4e8e-82b2-e82556b51a39"), new Guid("6d7ae285-a83f-4ca8-ba86-b7c19b51f9f4"), new DateTime(2025, 11, 27, 13, 45, 0, 0, DateTimeKind.Utc), 30 },
                    { new Guid("46a53ba8-f388-491d-9648-cee3e7a6c913"), "None.", 5, new Guid("86bbc4a1-ce83-43d1-91b7-1413759df01d"), new Guid("6d7ae285-a83f-4ca8-ba86-b7c19b51f9f4"), new DateTime(2025, 11, 28, 23, 30, 0, 0, DateTimeKind.Utc), 30 },
                    { new Guid("47fb3282-14c8-47bb-8454-ca82ae52b3aa"), "Destroyed barriers, reckless driver.", 15, new Guid("97134e22-ce6a-4d98-bed8-b1d66a7cf13a"), new Guid("6d7ae285-a83f-4ca8-ba86-b7c19b51f9f4"), new DateTime(2025, 11, 27, 16, 33, 0, 0, DateTimeKind.Utc), 30 },
                    { new Guid("5331f501-a850-4986-9891-718c8b14ec26"), "None.", 15, new Guid("dfb309df-a6f9-4db0-8733-5d0b5ab32c97"), new Guid("6d7ae285-a83f-4ca8-ba86-b7c19b51f9f4"), new DateTime(2025, 11, 28, 23, 30, 0, 0, DateTimeKind.Utc), 30 },
                    { new Guid("5fadcc80-7f07-4c27-ab2a-00d960ae26dd"), "Pregnat women driving.", 11, new Guid("f55f5797-f1f9-4d5b-b63f-06ffc94075e4"), new Guid("6d7ae285-a83f-4ca8-ba86-b7c19b51f9f4"), new DateTime(2025, 11, 27, 16, 33, 0, 0, DateTimeKind.Utc), 30 },
                    { new Guid("6240df94-ef10-41d3-8dda-4fce139c4bf4"), "Kid driving.", 17, new Guid("a866bedf-dadf-45e3-8840-36527cfe3075"), new Guid("6d7ae285-a83f-4ca8-ba86-b7c19b51f9f4"), new DateTime(2025, 11, 27, 15, 22, 0, 0, DateTimeKind.Utc), 30 },
                    { new Guid("6ddacb5f-26c4-4ef1-aad3-eb8c7c31562c"), "Pay attention, reckless driver.", 12, new Guid("ae60132e-d071-4215-8834-20c0d619ffa6"), new Guid("6d7ae285-a83f-4ca8-ba86-b7c19b51f9f4"), new DateTime(2025, 11, 27, 12, 35, 0, 0, DateTimeKind.Utc), 60 },
                    { new Guid("b5d7eb40-4882-45cf-8605-b5aa0eaf1584"), "Reckless driver.", 15, new Guid("5744e180-5f52-4818-af69-37ea3548e4a0"), new Guid("6d7ae285-a83f-4ca8-ba86-b7c19b51f9f4"), new DateTime(2025, 11, 27, 15, 22, 0, 0, DateTimeKind.Utc), 30 },
                    { new Guid("e128d154-272c-4cab-8ebf-5b04655eda97"), "None.", 7, new Guid("951cd403-49ed-4782-99bc-d8ca6ca4dfe2"), new Guid("6d7ae285-a83f-4ca8-ba86-b7c19b51f9f4"), new DateTime(2025, 11, 27, 15, 33, 0, 0, DateTimeKind.Utc), 60 },
                    { new Guid("e459c4af-a9e4-4ce6-a7e7-c65daf216809"), "None.", 12, new Guid("f181ccea-7930-4e24-9c68-00555fe428a2"), new Guid("6d7ae285-a83f-4ca8-ba86-b7c19b51f9f4"), new DateTime(2025, 11, 27, 13, 45, 0, 0, DateTimeKind.Utc), 30 }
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
