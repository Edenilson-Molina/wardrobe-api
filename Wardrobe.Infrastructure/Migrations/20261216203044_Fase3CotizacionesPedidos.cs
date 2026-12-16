using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wardrobe.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Fase3CotizacionesPedidos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cotizaciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Correlativo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ClienteId = table.Column<Guid>(type: "uuid", nullable: false),
                    Estado = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    FechaVencimiento = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    MargenMaterialesPorcentaje = table.Column<decimal>(type: "numeric(5,2)", nullable: false),
                    TotalManoObra = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    TotalMaterialesCliente = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    TotalCotizado = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    Observaciones = table.Column<string>(type: "character varying(600)", maxLength: 600, nullable: true),
                    PedidoConvertidoId = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cotizaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cotizaciones_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pedidos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Correlativo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CotizacionId = table.Column<Guid>(type: "uuid", nullable: true),
                    ClienteId = table.Column<Guid>(type: "uuid", nullable: false),
                    Estado = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    FechaPrometida = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    FechaEstimada = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    AnticipoAcordado = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    TotalAcordado = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    Observaciones = table.Column<string>(type: "character varying(600)", maxLength: 600, nullable: true),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pedidos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pedidos_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CotizacionDetalles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CotizacionId = table.Column<Guid>(type: "uuid", nullable: false),
                    DestinatarioId = table.Column<Guid>(type: "uuid", nullable: false),
                    TipoPrendaId = table.Column<Guid>(type: "uuid", nullable: false),
                    Cantidad = table.Column<int>(type: "integer", nullable: false),
                    PrecioBaseUnitario = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    TipoAjuste = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ValorAjuste = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    PrecioUnitarioManoObra = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    Complejidad = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    TelaPorCliente = table.Column<bool>(type: "boolean", nullable: false),
                    CostoMaterialesReal = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    CargoMaterialesCliente = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    Notas = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CotizacionDetalles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CotizacionDetalles_Cotizaciones_CotizacionId",
                        column: x => x.CotizacionId,
                        principalTable: "Cotizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CotizacionDetalles_Destinatarios_DestinatarioId",
                        column: x => x.DestinatarioId,
                        principalTable: "Destinatarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CotizacionDetalles_TiposPrenda_TipoPrendaId",
                        column: x => x.TipoPrendaId,
                        principalTable: "TiposPrenda",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PedidoPrendas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PedidoId = table.Column<Guid>(type: "uuid", nullable: false),
                    DestinatarioId = table.Column<Guid>(type: "uuid", nullable: false),
                    TipoPrendaId = table.Column<Guid>(type: "uuid", nullable: false),
                    NombreTipoPrendaSnapshot = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    NombreDestinatarioSnapshot = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Estado = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    Complejidad = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    TelaPorCliente = table.Column<bool>(type: "boolean", nullable: false),
                    PrecioManoObraAcordado = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    CargoMaterialesAcordado = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    PrecioTotalAcordado = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    MedidasSnapshotJson = table.Column<string>(type: "jsonb", nullable: true),
                    Notas = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PedidoPrendas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PedidoPrendas_Destinatarios_DestinatarioId",
                        column: x => x.DestinatarioId,
                        principalTable: "Destinatarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PedidoPrendas_Pedidos_PedidoId",
                        column: x => x.PedidoId,
                        principalTable: "Pedidos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CotizacionDetalles_CotizacionId",
                table: "CotizacionDetalles",
                column: "CotizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_CotizacionDetalles_DestinatarioId",
                table: "CotizacionDetalles",
                column: "DestinatarioId");

            migrationBuilder.CreateIndex(
                name: "IX_CotizacionDetalles_TipoPrendaId",
                table: "CotizacionDetalles",
                column: "TipoPrendaId");

            migrationBuilder.CreateIndex(
                name: "IX_Cotizaciones_ClienteId",
                table: "Cotizaciones",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Cotizaciones_Correlativo",
                table: "Cotizaciones",
                column: "Correlativo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PedidoPrendas_DestinatarioId",
                table: "PedidoPrendas",
                column: "DestinatarioId");

            migrationBuilder.CreateIndex(
                name: "IX_PedidoPrendas_PedidoId",
                table: "PedidoPrendas",
                column: "PedidoId");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_ClienteId",
                table: "Pedidos",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_Correlativo",
                table: "Pedidos",
                column: "Correlativo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CotizacionDetalles");

            migrationBuilder.DropTable(
                name: "PedidoPrendas");

            migrationBuilder.DropTable(
                name: "Cotizaciones");

            migrationBuilder.DropTable(
                name: "Pedidos");
        }
    }
}
