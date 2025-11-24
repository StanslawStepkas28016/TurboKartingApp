using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GokartsApp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Gokart",
                columns: table => new
                {
                    IdGokart = table.Column<Guid>(type: "uuid", nullable: false),
                    Number = table.Column<int>(type: "integer", nullable: false),
                    HorsePower = table.Column<int>(type: "integer", nullable: false),
                    RideTime = table.Column<int>(type: "integer", nullable: false),
                    RideStartTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsRiding = table.Column<bool>(type: "boolean", nullable: false),
                    AdditionalNote = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gokart", x => x.IdGokart);
                });

            migrationBuilder.InsertData(
                table: "Gokart",
                columns: new[] { "IdGokart", "AdditionalNote", "HorsePower", "IsRiding", "Number", "RideStartTime", "RideTime" },
                values: new object[,]
                {
                    { new Guid("00aea2a2-af5c-46b2-9870-eab65b8eadbf"), "None.", 25, true, 2, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4780), 60 },
                    { new Guid("01dc0632-c97a-4249-b3ff-ed4637222919"), "Regular customer.", 25, true, 13, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4800), 60 },
                    { new Guid("0595a74a-0393-4296-8629-068cfc10c8c7"), "Corporate team building event.", 18, true, 11, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4800), 30 },
                    { new Guid("09907737-f00a-4a10-81dc-8122f53ffc80"), "School field trip group.", 16, false, 18, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4820), 30 },
                    { new Guid("18097301-6f94-4e93-9512-cbc44aa3de10"), "Nervous rider, extra safety briefing.", 9, false, 19, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4820), 30 },
                    { new Guid("30492e79-8c8c-4de6-8de2-dafd1e578bed"), "None.", 5, true, 4, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4780), 30 },
                    { new Guid("371c5b5e-3366-4de1-90c9-08a274aba5b8"), "First time rider.", 10, true, 6, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4790), 30 },
                    { new Guid("49e9bb78-9097-48af-ad49-50e9fd274b31"), "Racing enthusiast.", 25, true, 7, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4790), 60 },
                    { new Guid("5563e78d-0ae7-4e3b-ad4d-b360557467d7"), "Experienced driver.", 20, true, 5, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4780), 60 },
                    { new Guid("96d4cc9c-c6e0-4240-9435-7a9e000013a1"), "None.", 14, false, 16, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4810), 30 },
                    { new Guid("a83ab242-9aef-4940-a2e6-98b4dbf5fb8b"), "Special needs accommodation required.", 7, true, 14, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4810), 30 },
                    { new Guid("b03788d9-d865-44fe-8f72-59dc2c648852"), "Tourist, needs track explanation.", 12, true, 12, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4800), 60 },
                    { new Guid("c4870ffa-19b2-4aca-a620-5161b80c132c"), "Photography permitted.", 20, false, 15, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4810), 60 },
                    { new Guid("cc45e130-d93e-455a-b3f0-c33cc2f4924f"), "None.", 5, true, 3, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4780), 60 },
                    { new Guid("ea5827ee-0758-4509-9e80-548a7246a7bf"), "Young teenager, cautious.", 8, true, 9, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4790), 30 },
                    { new Guid("ef842b5e-4ea2-478d-bac1-397878b396c9"), "Birthday party group.", 15, true, 8, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4790), 30 },
                    { new Guid("f14827fe-b6b9-45b1-9ddc-85d34f5deebe"), "None.", 22, true, 10, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4800), 60 },
                    { new Guid("f1dbeca3-4299-4ac0-b6dd-5d838b732ba9"), "VIP customer, priority service.", 25, false, 17, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4810), 60 },
                    { new Guid("f56b6021-dc61-4406-b082-626de0209a4c"), "Kid riding, attention please.", 15, true, 1, new DateTime(2025, 11, 25, 0, 17, 49, 442, DateTimeKind.Utc).AddTicks(4770), 30 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Gokart_AdditionalNote",
                table: "Gokart",
                column: "AdditionalNote")
                .Annotation("Npgsql:IndexMethod", "GIN")
                .Annotation("Npgsql:TsVectorConfig", "english");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Gokart");
        }
    }
}
