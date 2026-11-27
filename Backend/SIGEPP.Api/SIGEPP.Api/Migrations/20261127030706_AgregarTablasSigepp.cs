using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SIGEPP.Api.Migrations
{
    /// <inheritdoc />
    public partial class AgregarTablasSigepp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Obra",
                columns: table => new
                {
                    id_obra = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre_obra = table.Column<string>(type: "text", nullable: false),
                    codigo_unico = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Obra", x => x.id_obra);
                });

            migrationBuilder.CreateTable(
                name: "EppInventario",
                columns: table => new
                {
                    id_epp = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_obra = table.Column<int>(type: "integer", nullable: false),
                    nombre_epp = table.Column<string>(type: "text", nullable: false),
                    stock_actual = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EppInventario", x => x.id_epp);
                    table.ForeignKey(
                        name: "FK_EppInventario_Obra_id_obra",
                        column: x => x.id_obra,
                        principalTable: "Obra",
                        principalColumn: "id_obra",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Prevencionista",
                columns: table => new
                {
                    id_prevencionista = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_obra = table.Column<int>(type: "integer", nullable: false),
                    rut = table.Column<string>(type: "text", nullable: false),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    clave_hash = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prevencionista", x => x.id_prevencionista);
                    table.ForeignKey(
                        name: "FK_Prevencionista_Obra_id_obra",
                        column: x => x.id_obra,
                        principalTable: "Obra",
                        principalColumn: "id_obra",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Trabajador",
                columns: table => new
                {
                    id_trabajador = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_obra = table.Column<int>(type: "integer", nullable: false),
                    rut = table.Column<string>(type: "text", nullable: false),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    cargo = table.Column<string>(type: "text", nullable: false),
                    estado_induccion = table.Column<string>(type: "text", nullable: false),
                    estado_semaforo = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trabajador", x => x.id_trabajador);
                    table.ForeignKey(
                        name: "FK_Trabajador_Obra_id_obra",
                        column: x => x.id_obra,
                        principalTable: "Obra",
                        principalColumn: "id_obra",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Asistencia",
                columns: table => new
                {
                    id_asistencia = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_trabajador = table.Column<int>(type: "integer", nullable: false),
                    fecha_asistencia = table.Column<DateOnly>(type: "date", nullable: false),
                    hora_ingreso = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Asistencia", x => x.id_asistencia);
                    table.ForeignKey(
                        name: "FK_Asistencia_Trabajador_id_trabajador",
                        column: x => x.id_trabajador,
                        principalTable: "Trabajador",
                        principalColumn: "id_trabajador",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Inspeccion",
                columns: table => new
                {
                    id_inspeccion = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_trabajador = table.Column<int>(type: "integer", nullable: false),
                    fecha_inspeccion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    uso_correcto = table.Column<bool>(type: "boolean", nullable: false),
                    estado_fisico = table.Column<string>(type: "text", nullable: false),
                    observacion = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inspeccion", x => x.id_inspeccion);
                    table.ForeignKey(
                        name: "FK_Inspeccion_Trabajador_id_trabajador",
                        column: x => x.id_trabajador,
                        principalTable: "Trabajador",
                        principalColumn: "id_trabajador",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MovimientoEpp",
                columns: table => new
                {
                    id_movimiento = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_trabajador = table.Column<int>(type: "integer", nullable: false),
                    tipo_movimiento = table.Column<string>(type: "text", nullable: false),
                    fecha_movimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    firma_constancia = table.Column<string>(type: "text", nullable: false),
                    semaforo_resultante = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientoEpp", x => x.id_movimiento);
                    table.ForeignKey(
                        name: "FK_MovimientoEpp_Trabajador_id_trabajador",
                        column: x => x.id_trabajador,
                        principalTable: "Trabajador",
                        principalColumn: "id_trabajador",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DetalleMovimientoEpp",
                columns: table => new
                {
                    id_detalle = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_movimiento = table.Column<int>(type: "integer", nullable: false),
                    id_epp = table.Column<int>(type: "integer", nullable: false),
                    cantidad = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetalleMovimientoEpp", x => x.id_detalle);
                    table.ForeignKey(
                        name: "FK_DetalleMovimientoEpp_EppInventario_id_epp",
                        column: x => x.id_epp,
                        principalTable: "EppInventario",
                        principalColumn: "id_epp",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetalleMovimientoEpp_MovimientoEpp_id_movimiento",
                        column: x => x.id_movimiento,
                        principalTable: "MovimientoEpp",
                        principalColumn: "id_movimiento",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Asistencia_id_trabajador",
                table: "Asistencia",
                column: "id_trabajador");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleMovimientoEpp_id_epp",
                table: "DetalleMovimientoEpp",
                column: "id_epp");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleMovimientoEpp_id_movimiento",
                table: "DetalleMovimientoEpp",
                column: "id_movimiento");

            migrationBuilder.CreateIndex(
                name: "IX_EppInventario_id_obra",
                table: "EppInventario",
                column: "id_obra");

            migrationBuilder.CreateIndex(
                name: "IX_Inspeccion_id_trabajador",
                table: "Inspeccion",
                column: "id_trabajador");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoEpp_id_trabajador",
                table: "MovimientoEpp",
                column: "id_trabajador");

            migrationBuilder.CreateIndex(
                name: "IX_Prevencionista_id_obra",
                table: "Prevencionista",
                column: "id_obra");

            migrationBuilder.CreateIndex(
                name: "IX_Trabajador_id_obra",
                table: "Trabajador",
                column: "id_obra");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Asistencia");

            migrationBuilder.DropTable(
                name: "DetalleMovimientoEpp");

            migrationBuilder.DropTable(
                name: "Inspeccion");

            migrationBuilder.DropTable(
                name: "Prevencionista");

            migrationBuilder.DropTable(
                name: "EppInventario");

            migrationBuilder.DropTable(
                name: "MovimientoEpp");

            migrationBuilder.DropTable(
                name: "Trabajador");

            migrationBuilder.DropTable(
                name: "Obra");
        }
    }
}
