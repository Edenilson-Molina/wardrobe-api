using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wardrobe.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Fase6PlanificacionSemanal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConfiguracionesCapacidad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CapacidadPuntosSemanal = table.Column<int>(type: "integer", nullable: false),
                    MetaPrendasSemanal = table.Column<int>(type: "integer", nullable: false),
                    PuntosBasica = table.Column<int>(type: "integer", nullable: false),
                    PuntosMedia = table.Column<int>(type: "integer", nullable: false),
                    PuntosAlta = table.Column<int>(type: "integer", nullable: false),
                    MinutosBasica = table.Column<int>(type: "integer", nullable: false),
                    MinutosMedia = table.Column<int>(type: "integer", nullable: false),
                    MinutosAlta = table.Column<int>(type: "integer", nullable: false),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracionesCapacidad", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DisponibilidadesEtapa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Actividad = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    DiaSemana = table.Column<int>(type: "integer", nullable: false),
                    MinutosDisponibles = table.Column<int>(type: "integer", nullable: false),
                    Activa = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DisponibilidadesEtapa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlanesProduccion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SemanaInicio = table.Column<DateOnly>(type: "date", nullable: false),
                    SemanaFin = table.Column<DateOnly>(type: "date", nullable: false),
                    CapacidadPuntos = table.Column<int>(type: "integer", nullable: false),
                    MetaPrendas = table.Column<int>(type: "integer", nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Notas = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    FechaConfirmacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ConfirmadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanesProduccion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlanPrendas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PlanProduccionId = table.Column<Guid>(type: "uuid", nullable: false),
                    PedidoPrendaId = table.Column<Guid>(type: "uuid", nullable: false),
                    PuntosAsignados = table.Column<int>(type: "integer", nullable: false),
                    Prioridad = table.Column<int>(type: "integer", nullable: false),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanPrendas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanPrendas_PedidoPrendas_PedidoPrendaId",
                        column: x => x.PedidoPrendaId,
                        principalTable: "PedidoPrendas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlanPrendas_PlanesProduccion_PlanProduccionId",
                        column: x => x.PlanProduccionId,
                        principalTable: "PlanesProduccion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BloquesPlanificados",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PlanProduccionId = table.Column<Guid>(type: "uuid", nullable: false),
                    TareaProduccionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    MinutosPlanificados = table.Column<int>(type: "integer", nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Notas = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BloquesPlanificados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BloquesPlanificados_PlanesProduccion_PlanProduccionId",
                        column: x => x.PlanProduccionId,
                        principalTable: "PlanesProduccion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BloquesPlanificados_TareasProduccion_TareaProduccionId",
                        column: x => x.TareaProduccionId,
                        principalTable: "TareasProduccion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BloquesPlanificados_PlanProduccionId_Fecha",
                table: "BloquesPlanificados",
                columns: new[] { "PlanProduccionId", "Fecha" });

            migrationBuilder.CreateIndex(
                name: "IX_BloquesPlanificados_TareaProduccionId",
                table: "BloquesPlanificados",
                column: "TareaProduccionId");

            migrationBuilder.CreateIndex(
                name: "IX_DisponibilidadesEtapa_Actividad_DiaSemana",
                table: "DisponibilidadesEtapa",
                columns: new[] { "Actividad", "DiaSemana" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlanesProduccion_SemanaInicio",
                table: "PlanesProduccion",
                column: "SemanaInicio",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlanPrendas_PedidoPrendaId",
                table: "PlanPrendas",
                column: "PedidoPrendaId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanPrendas_PlanProduccionId_PedidoPrendaId",
                table: "PlanPrendas",
                columns: new[] { "PlanProduccionId", "PedidoPrendaId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BloquesPlanificados");

            migrationBuilder.DropTable(
                name: "ConfiguracionesCapacidad");

            migrationBuilder.DropTable(
                name: "DisponibilidadesEtapa");

            migrationBuilder.DropTable(
                name: "PlanPrendas");

            migrationBuilder.DropTable(
                name: "PlanesProduccion");
        }
    }
}
