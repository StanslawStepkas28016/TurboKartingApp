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
                    { new Guid("0c2ed78d-964c-40b9-ab6a-9dd1f07ca9f4"), "Racing enthusiast.", 25, true, 7, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3820), 60 },
                    { new Guid("0c749874-8608-46d6-8805-5c07571b1352"), "VIP customer, priority service.", 25, true, 17, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3850), 60 },
                    { new Guid("224b2f6f-b6c0-4629-853f-e53f2e49f54d"), "Regular customer.", 25, true, 13, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3830), 60 },
                    { new Guid("3b400f6d-6fde-4846-b57e-991d92c8e38a"), "None.", 25, true, 2, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3800), 60 },
                    { new Guid("4854e3c4-46af-4387-8703-17b395d35cc5"), "Special needs accommodation required.", 7, true, 14, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3840), 30 },
                    { new Guid("543700ad-1fe6-4a0d-a072-a78d7295785c"), "Nervous rider, extra safety briefing.", 9, true, 19, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3850), 30 },
                    { new Guid("76ca9c08-1deb-40fd-a1c8-684cf5cdee0f"), "Experienced driver.", 20, true, 5, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3810), 60 },
                    { new Guid("8c118909-cf38-420c-a3dd-8beb3b6aaabd"), "None.", 5, true, 4, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3810), 30 },
                    { new Guid("9d259bac-b818-473d-a439-6ff2a93a793e"), "Tourist, needs track explanation.", 12, true, 12, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3830), 60 },
                    { new Guid("9f6daf0e-b364-410e-9ac5-e87b7dd3e4cf"), "None.", 14, true, 16, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3840), 30 },
                    { new Guid("b16c34e4-6050-4a5a-827e-cbf55a4bfda5"), "None.", 5, true, 3, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3810), 60 },
                    { new Guid("b3d5b729-7cc7-4dbe-ae78-487fd0ada39e"), "Young teenager, cautious.", 8, true, 9, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3820), 30 },
                    { new Guid("b6776a0f-11f1-477e-b86b-75e4470608fe"), "School field trip group.", 16, true, 18, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3850), 30 },
                    { new Guid("c1ad0049-4935-4ffc-806b-fcbbb39b44bc"), "Birthday party group.", 15, true, 8, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3820), 30 },
                    { new Guid("c66d77a3-4b3a-4129-9eac-ec9d0f13666b"), "First time rider.", 10, true, 6, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3810), 30 },
                    { new Guid("d4ba8be0-e4f4-4746-a2c8-812b5d3ad483"), "None.", 22, true, 10, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3820), 60 },
                    { new Guid("df850e94-2aa9-4373-a8fa-2c18b37bfbfd"), "Corporate team building event.", 18, true, 11, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3830), 30 },
                    { new Guid("f0286eb5-cdf0-423a-9738-dafe8bd48262"), "Photography permitted.", 20, true, 15, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3840), 60 },
                    { new Guid("f56bb197-e354-4441-b644-13c734616d7b"), "Kid riding, attention please.", 15, true, 1, new DateTime(2025, 11, 22, 9, 51, 54, 5, DateTimeKind.Utc).AddTicks(3800), 30 }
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
