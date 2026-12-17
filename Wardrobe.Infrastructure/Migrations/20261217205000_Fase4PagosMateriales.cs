using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wardrobe.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Fase4PagosMateriales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pagos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PedidoId = table.Column<Guid>(type: "uuid", nullable: false),
                    Monto = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    Metodo = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    Estado = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    FechaPago = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Referencia = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Observaciones = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                    RegistradoPorNombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    FechaAnulacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    AnuladoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    AnuladoPorNombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    MotivoAnulacion = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pagos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pagos_Pedidos_PedidoId",
                        column: x => x.PedidoId,
                        principalTable: "Pedidos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ComprasMaterial",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Proveedor = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    NumeroComprobante = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    FechaCompra = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    TotalReal = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    Observaciones = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComprasMaterial", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CompraMaterialDetalles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompraMaterialId = table.Column<Guid>(type: "uuid", nullable: false),
                    NombreMaterial = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Unidad = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Cantidad = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    CostoUnitarioReal = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    SubtotalReal = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompraMaterialDetalles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompraMaterialDetalles_ComprasMaterial_CompraMaterialId",
                        column: x => x.CompraMaterialId,
                        principalTable: "ComprasMaterial",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AsignacionesMaterial",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompraMaterialDetalleId = table.Column<Guid>(type: "uuid", nullable: false),
                    PedidoPrendaId = table.Column<Guid>(type: "uuid", nullable: false),
                    CantidadAsignada = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    CostoRealAsignado = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    CargoCliente = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    Notas = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsignacionesMaterial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsignacionesMaterial_CompraMaterialDetalles_CompraMaterialD~",
                        column: x => x.CompraMaterialDetalleId,
                        principalTable: "CompraMaterialDetalles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AsignacionesMaterial_PedidoPrendas_PedidoPrendaId",
                        column: x => x.PedidoPrendaId,
                        principalTable: "PedidoPrendas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_PedidoId_FechaPago",
                table: "Pagos",
                columns: new[] { "PedidoId", "FechaPago" });

            migrationBuilder.CreateIndex(
                name: "IX_ComprasMaterial_FechaCompra",
                table: "ComprasMaterial",
                column: "FechaCompra");

            migrationBuilder.CreateIndex(
                name: "IX_CompraMaterialDetalles_CompraMaterialId",
                table: "CompraMaterialDetalles",
                column: "CompraMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionesMaterial_CompraMaterialDetalleId",
                table: "AsignacionesMaterial",
                column: "CompraMaterialDetalleId");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionesMaterial_PedidoPrendaId",
                table: "AsignacionesMaterial",
                column: "PedidoPrendaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "AsignacionesMaterial");
            migrationBuilder.DropTable(name: "CompraMaterialDetalles");
            migrationBuilder.DropTable(name: "ComprasMaterial");
            migrationBuilder.DropTable(name: "Pagos");
        }
    }
}
