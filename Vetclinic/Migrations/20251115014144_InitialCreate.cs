using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Vetclinic.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VetDoctors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    Specialty = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VetDoctors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MicrochipId = table.Column<string>(type: "TEXT", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    Species = table.Column<string>(type: "TEXT", nullable: true),
                    VetDoctorId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pets_VetDoctors_VetDoctorId",
                        column: x => x.VetDoctorId,
                        principalTable: "VetDoctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PetProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PetId = table.Column<int>(type: "INTEGER", nullable: false),
                    VetNotes = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PetProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PetProfiles_Pets_PetId",
                        column: x => x.PetId,
                        principalTable: "Pets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "VetDoctors",
                columns: new[] { "Id", "Name", "Specialty" },
                values: new object[,]
                {
                    { 1, "Dr. Smith", "Cats" },
                    { 2, "Dr. Lee", "Dogs" },
                    { 3, "Dr. Brown", "Exotics" }
                });

            migrationBuilder.InsertData(
                table: "Pets",
                columns: new[] { "Id", "MicrochipId", "Name", "Species", "VetDoctorId" },
                values: new object[,]
                {
                    { 1, "MC001", "Whiskers", "Cat", 1 },
                    { 2, "MC002", "Rex", "Dog", 2 },
                    { 3, "MC003", "Tweety", "Bird", 3 },
                    { 4, "MC004", "Molly", "Dog", 2 }
                });

            migrationBuilder.InsertData(
                table: "PetProfiles",
                columns: new[] { "Id", "PetId", "VetNotes" },
                values: new object[,]
                {
                    { 1, 1, "Healthy adult cat. Vaccines up to date." },
                    { 2, 2, "Minor skin allergy. Prescribed antihistamines." },
                    { 3, 3, "Wings clipped. Calcium supplement recommended." },
                    { 4, 4, "Annual dental cleaning completed." }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PetProfiles_PetId",
                table: "PetProfiles",
                column: "PetId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pets_VetDoctorId",
                table: "Pets",
                column: "VetDoctorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PetProfiles");

            migrationBuilder.DropTable(
                name: "Pets");

            migrationBuilder.DropTable(
                name: "VetDoctors");
        }
    }
}
