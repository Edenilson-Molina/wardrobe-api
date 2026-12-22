using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wardrobe.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Fase7EntregasReportes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EntregadoPorNombre",
                table: "Pedidos",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EntregadoPorUsuarioId",
                table: "Pedidos",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "FechaEntregaReal",
                table: "Pedidos",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NotasEntrega",
                table: "Pedidos",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecibidoPorNombre",
                table: "Pedidos",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EventosNotificacion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PedidoId = table.Column<Guid>(type: "uuid", nullable: false),
                    CodigoPlantilla = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Canal = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ContenidoGenerado = table.Column<string>(type: "character varying(1500)", maxLength: 1500, nullable: false),
                    RegistradoPorNombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventosNotificacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlantillasMensaje",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Titulo = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Cuerpo = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Activa = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlantillasMensaje", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventosNotificacion_PedidoId",
                table: "EventosNotificacion",
                column: "PedidoId");

            migrationBuilder.CreateIndex(
                name: "IX_PlantillasMensaje_Codigo",
                table: "PlantillasMensaje",
                column: "Codigo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventosNotificacion");

            migrationBuilder.DropTable(
                name: "PlantillasMensaje");

            migrationBuilder.DropColumn(
                name: "EntregadoPorNombre",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "EntregadoPorUsuarioId",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "FechaEntregaReal",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "NotasEntrega",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "RecibidoPorNombre",
                table: "Pedidos");
        }
    }
}
