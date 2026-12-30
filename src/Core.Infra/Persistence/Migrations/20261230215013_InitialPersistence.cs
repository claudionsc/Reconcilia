using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.Infra.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialPersistence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ImportBatches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    FileHash = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    TotalRecords = table.Column<int>(type: "int", nullable: false),
                    ImportedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportBatches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reconciliations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    InternalBatchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ExternalBatchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reconciliations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reconciliations_ImportBatches_ExternalBatchId",
                        column: x => x.ExternalBatchId,
                        principalTable: "ImportBatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reconciliations_ImportBatches_InternalBatchId",
                        column: x => x.InternalBatchId,
                        principalTable: "ImportBatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReconciliationFiles",
                columns: table => new
                {
                    ReconciliationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InternalFileName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    InternalContent = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    ExternalFileName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    ExternalContent = table.Column<byte[]>(type: "varbinary(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReconciliationFiles", x => x.ReconciliationId);
                    table.ForeignKey(
                        name: "FK_ReconciliationFiles_Reconciliations_ReconciliationId",
                        column: x => x.ReconciliationId,
                        principalTable: "Reconciliations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReconciliationItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransactionIdentifier = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    InternalAmount = table.Column<decimal>(type: "decimal(38,9)", precision: 38, scale: 9, nullable: true),
                    ExternalAmount = table.Column<decimal>(type: "decimal(38,9)", precision: 38, scale: 9, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReconciliationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReconciliationItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReconciliationItems_Reconciliations_ReconciliationId",
                        column: x => x.ReconciliationId,
                        principalTable: "Reconciliations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReconciliationItems_ReconciliationId_TransactionIdentifier",
                table: "ReconciliationItems",
                columns: new[] { "ReconciliationId", "TransactionIdentifier" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reconciliations_CreatedAt",
                table: "Reconciliations",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Reconciliations_ExternalBatchId",
                table: "Reconciliations",
                column: "ExternalBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_Reconciliations_InternalBatchId",
                table: "Reconciliations",
                column: "InternalBatchId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReconciliationFiles");

            migrationBuilder.DropTable(
                name: "ReconciliationItems");

            migrationBuilder.DropTable(
                name: "Reconciliations");

            migrationBuilder.DropTable(
                name: "ImportBatches");
        }
    }
}
