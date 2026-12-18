using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wardrobe.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Fase5ProduccionOperativa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TareasProduccion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PedidoPrendaId = table.Column<Guid>(type: "uuid", nullable: false),
                    Actividad = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    Ciclo = table.Column<int>(type: "integer", nullable: false),
                    Orden = table.Column<int>(type: "integer", nullable: false),
                    Estado = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    TareaPredecesoraId = table.Column<Guid>(type: "uuid", nullable: true),
                    MotivoOmision = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                    OmitidaPor = table.Column<Guid>(type: "uuid", nullable: true),
                    OmitidaPorNombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    FechaOmision = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    FechaCompletado = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CompletadaPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TareasProduccion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TareasProduccion_PedidoPrendas_PedidoPrendaId",
                        column: x => x.PedidoPrendaId,
                        principalTable: "PedidoPrendas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SesionesTrabajo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TareaProduccionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Inicio = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Fin = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    MinutosEfectivos = table.Column<int>(type: "integer", nullable: true),
                    Origen = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    RegistradoPorNombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    MotivoCorreccion = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                    CorregidoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    CorregidoPorNombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    FechaCorreccion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<Guid>(type: "uuid", nullable: true),
                    FechaActualizacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ActualizadoPor = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SesionesTrabajo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SesionesTrabajo_TareasProduccion_TareaProduccionId",
                        column: x => x.TareaProduccionId,
                        principalTable: "TareasProduccion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TareasProduccion_PedidoPrendaId",
                table: "TareasProduccion",
                column: "PedidoPrendaId");

            migrationBuilder.CreateIndex(
                name: "IX_TareasProduccion_PedidoPrendaId_Actividad_Ciclo",
                table: "TareasProduccion",
                columns: new[] { "PedidoPrendaId", "Actividad", "Ciclo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SesionesTrabajo_TareaProduccionId",
                table: "SesionesTrabajo",
                column: "TareaProduccionId");

            migrationBuilder.CreateIndex(
                name: "IX_SesionesTrabajo_TareaProduccionId_Activa",
                table: "SesionesTrabajo",
                column: "TareaProduccionId",
                unique: true,
                filter: "\"Fin\" IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "SesionesTrabajo");
            migrationBuilder.DropTable(name: "TareasProduccion");
        }
    }
}
