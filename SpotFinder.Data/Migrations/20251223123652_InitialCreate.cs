using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SpotFinder.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Immatriculation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ParkingSpots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Etage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TarifHoraire = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParkingSpots", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroReservation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    ParkingSpotId = table.Column<int>(type: "int", nullable: false),
                    DateDebut = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MontantTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    QRCodeData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservations_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_ParkingSpots_ParkingSpotId",
                        column: x => x.ParkingSpotId,
                        principalTable: "ParkingSpots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReservationId = table.Column<int>(type: "int", nullable: false),
                    Montant = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Methode = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DatePaiement = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Reservations_ReservationId",
                        column: x => x.ReservationId,
                        principalTable: "Reservations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ParkingSpots",
                columns: new[] { "Id", "DateCreation", "Description", "Etage", "Numero", "Status", "TarifHoraire", "Type" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 12, 23, 10, 0, 1, 0, DateTimeKind.Local), "Place moto", "RDC", "M01", 1, 5.00m, 2 },
                    { 2, new DateTime(2025, 12, 23, 10, 0, 2, 0, DateTimeKind.Local), "Place moto", "RDC", "M02", 1, 5.00m, 2 },
                    { 3, new DateTime(2025, 12, 23, 10, 0, 3, 0, DateTimeKind.Local), "Place moto", "RDC", "M03", 1, 5.00m, 2 },
                    { 4, new DateTime(2025, 12, 23, 10, 0, 4, 0, DateTimeKind.Local), "Place moto", "RDC", "M04", 1, 5.00m, 2 },
                    { 5, new DateTime(2025, 12, 23, 10, 0, 5, 0, DateTimeKind.Local), "Place moto", "RDC", "M05", 1, 5.00m, 2 },
                    { 6, new DateTime(2025, 12, 23, 10, 0, 6, 0, DateTimeKind.Local), "Place handicapé - Accès facilité", "RDC", "H01", 1, 8.00m, 3 },
                    { 7, new DateTime(2025, 12, 23, 10, 0, 7, 0, DateTimeKind.Local), "Place handicapé - Accès facilité", "RDC", "H02", 1, 8.00m, 3 },
                    { 8, new DateTime(2025, 12, 23, 10, 0, 8, 0, DateTimeKind.Local), "Place handicapé - Accès facilité", "RDC", "H03", 1, 8.00m, 3 },
                    { 9, new DateTime(2025, 12, 23, 10, 0, 9, 0, DateTimeKind.Local), "Place VIP - Proche entrée", "RDC", "V01", 1, 20.00m, 4 },
                    { 10, new DateTime(2025, 12, 23, 10, 0, 10, 0, DateTimeKind.Local), "Place VIP - Proche entrée", "RDC", "V02", 1, 20.00m, 4 },
                    { 11, new DateTime(2025, 12, 23, 10, 0, 11, 0, DateTimeKind.Local), "Place VIP - Proche entrée", "RDC", "V03", 1, 20.00m, 4 },
                    { 12, new DateTime(2025, 12, 23, 10, 0, 12, 0, DateTimeKind.Local), "Place VIP - Proche entrée", "RDC", "V04", 1, 20.00m, 4 },
                    { 13, new DateTime(2025, 12, 23, 10, 0, 13, 0, DateTimeKind.Local), "Place standard", "RDC", "S01", 1, 10.00m, 1 },
                    { 14, new DateTime(2025, 12, 23, 10, 0, 14, 0, DateTimeKind.Local), "Place standard", "RDC", "S02", 1, 10.00m, 1 },
                    { 15, new DateTime(2025, 12, 23, 10, 0, 15, 0, DateTimeKind.Local), "Place standard", "RDC", "S03", 1, 10.00m, 1 },
                    { 16, new DateTime(2025, 12, 23, 10, 0, 16, 0, DateTimeKind.Local), "Place standard", "RDC", "S04", 1, 10.00m, 1 },
                    { 17, new DateTime(2025, 12, 23, 10, 0, 17, 0, DateTimeKind.Local), "Place standard", "RDC", "S05", 1, 10.00m, 1 },
                    { 18, new DateTime(2025, 12, 23, 10, 0, 18, 0, DateTimeKind.Local), "Place standard", "RDC", "S06", 1, 10.00m, 1 },
                    { 19, new DateTime(2025, 12, 23, 10, 0, 19, 0, DateTimeKind.Local), "Place standard", "RDC", "S07", 1, 10.00m, 1 },
                    { 20, new DateTime(2025, 12, 23, 10, 0, 20, 0, DateTimeKind.Local), "Place standard", "RDC", "S08", 1, 10.00m, 1 },
                    { 21, new DateTime(2025, 12, 23, 10, 0, 21, 0, DateTimeKind.Local), "Place standard", "RDC", "S09", 1, 10.00m, 1 },
                    { 22, new DateTime(2025, 12, 23, 10, 0, 22, 0, DateTimeKind.Local), "Place standard", "RDC", "S10", 1, 10.00m, 1 },
                    { 23, new DateTime(2025, 12, 23, 10, 0, 23, 0, DateTimeKind.Local), "Place standard", "RDC", "S11", 1, 10.00m, 1 },
                    { 24, new DateTime(2025, 12, 23, 10, 0, 24, 0, DateTimeKind.Local), "Place standard", "RDC", "S12", 1, 10.00m, 1 },
                    { 25, new DateTime(2025, 12, 23, 10, 0, 25, 0, DateTimeKind.Local), "Place standard", "RDC", "S13", 1, 10.00m, 1 },
                    { 26, new DateTime(2025, 12, 23, 10, 0, 26, 0, DateTimeKind.Local), "Place standard", "RDC", "S14", 1, 10.00m, 1 },
                    { 27, new DateTime(2025, 12, 23, 10, 0, 27, 0, DateTimeKind.Local), "Place standard", "RDC", "S15", 1, 10.00m, 1 },
                    { 28, new DateTime(2025, 12, 23, 10, 0, 28, 0, DateTimeKind.Local), "Place standard", "Etage 1", "S16", 1, 10.00m, 1 },
                    { 29, new DateTime(2025, 12, 23, 10, 0, 29, 0, DateTimeKind.Local), "Place standard", "Etage 1", "S17", 1, 10.00m, 1 },
                    { 30, new DateTime(2025, 12, 23, 10, 0, 30, 0, DateTimeKind.Local), "Place standard", "Etage 1", "S18", 1, 10.00m, 1 },
                    { 31, new DateTime(2025, 12, 23, 10, 0, 31, 0, DateTimeKind.Local), "Place standard", "Etage 1", "S19", 1, 10.00m, 1 },
                    { 32, new DateTime(2025, 12, 23, 10, 0, 32, 0, DateTimeKind.Local), "Place standard", "Etage 1", "S20", 1, 10.00m, 1 },
                    { 33, new DateTime(2025, 12, 23, 10, 0, 33, 0, DateTimeKind.Local), "Place standard", "Etage 1", "S21", 1, 10.00m, 1 },
                    { 34, new DateTime(2025, 12, 23, 10, 0, 34, 0, DateTimeKind.Local), "Place standard", "Etage 1", "S22", 1, 10.00m, 1 },
                    { 35, new DateTime(2025, 12, 23, 10, 0, 35, 0, DateTimeKind.Local), "Place standard", "Etage 1", "S23", 1, 10.00m, 1 },
                    { 36, new DateTime(2025, 12, 23, 10, 0, 36, 0, DateTimeKind.Local), "Place standard", "Etage 1", "S24", 1, 10.00m, 1 },
                    { 37, new DateTime(2025, 12, 23, 10, 0, 37, 0, DateTimeKind.Local), "Place standard", "Etage 1", "S25", 1, 10.00m, 1 },
                    { 38, new DateTime(2025, 12, 23, 10, 0, 38, 0, DateTimeKind.Local), "Place standard", "Etage 1", "S26", 1, 10.00m, 1 },
                    { 39, new DateTime(2025, 12, 23, 10, 0, 39, 0, DateTimeKind.Local), "Place standard", "Etage 1", "S27", 1, 10.00m, 1 },
                    { 40, new DateTime(2025, 12, 23, 10, 0, 40, 0, DateTimeKind.Local), "Place standard", "Etage 1", "S28", 1, 10.00m, 1 },
                    { 41, new DateTime(2025, 12, 23, 10, 0, 41, 0, DateTimeKind.Local), "Place standard", "Etage 1", "S29", 1, 10.00m, 1 },
                    { 42, new DateTime(2025, 12, 23, 10, 0, 42, 0, DateTimeKind.Local), "Place standard", "Etage 1", "S30", 1, 10.00m, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Payments_ReservationId",
                table: "Payments",
                column: "ReservationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CustomerId",
                table: "Reservations",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_ParkingSpotId",
                table: "Reservations",
                column: "ParkingSpotId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "ParkingSpots");
        }
    }
}
