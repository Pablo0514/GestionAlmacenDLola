using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionAlmacenDLola.Migrations
{
    /// <inheritdoc />
    public partial class MejorasSeguridadEstados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallesIngreso_Materiales_IdMaterial",
                table: "DetallesIngreso");

            migrationBuilder.DropForeignKey(
                name: "FK_DetallesPedido_Materiales_IdMaterial",
                table: "DetallesPedido");

            migrationBuilder.DropForeignKey(
                name: "FK_DetallesSalida_Materiales_IdMaterial",
                table: "DetallesSalida");

            migrationBuilder.DropForeignKey(
                name: "FK_IngresosMaterial_Proveedores_IdProveedor",
                table: "IngresosMaterial");

            migrationBuilder.DropForeignKey(
                name: "FK_IngresosMaterial_Usuarios_IdUsuario",
                table: "IngresosMaterial");

            migrationBuilder.DropForeignKey(
                name: "FK_Materiales_MarcasMaterial_IdMarca",
                table: "Materiales");

            migrationBuilder.DropForeignKey(
                name: "FK_Materiales_Presentaciones_IdPresentacion",
                table: "Materiales");

            migrationBuilder.DropForeignKey(
                name: "FK_Materiales_TiposMaterial_IdTipoMaterial",
                table: "Materiales");

            migrationBuilder.DropForeignKey(
                name: "FK_PedidosMaterial_Usuarios_IdUsuario",
                table: "PedidosMaterial");

            migrationBuilder.DropForeignKey(
                name: "FK_Reportes_Usuarios_IdUsuario",
                table: "Reportes");

            migrationBuilder.DropForeignKey(
                name: "FK_SalidasMaterial_Usuarios_IdUsuario",
                table: "SalidasMaterial");

            migrationBuilder.AddColumn<bool>(
                name: "Estado",
                table: "TiposMaterial",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Estado",
                table: "Presentaciones",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Presentaciones",
                keyColumn: "IdPresentacion",
                keyValue: 1,
                column: "Estado",
                value: true);

            migrationBuilder.UpdateData(
                table: "Presentaciones",
                keyColumn: "IdPresentacion",
                keyValue: 2,
                column: "Estado",
                value: true);

            migrationBuilder.UpdateData(
                table: "Presentaciones",
                keyColumn: "IdPresentacion",
                keyValue: 3,
                column: "Estado",
                value: true);

            migrationBuilder.UpdateData(
                table: "TiposMaterial",
                keyColumn: "IdTipoMaterial",
                keyValue: 1,
                column: "Estado",
                value: true);

            migrationBuilder.UpdateData(
                table: "TiposMaterial",
                keyColumn: "IdTipoMaterial",
                keyValue: 2,
                column: "Estado",
                value: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesIngreso_Materiales_IdMaterial",
                table: "DetallesIngreso",
                column: "IdMaterial",
                principalTable: "Materiales",
                principalColumn: "IdMaterial",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesPedido_Materiales_IdMaterial",
                table: "DetallesPedido",
                column: "IdMaterial",
                principalTable: "Materiales",
                principalColumn: "IdMaterial",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesSalida_Materiales_IdMaterial",
                table: "DetallesSalida",
                column: "IdMaterial",
                principalTable: "Materiales",
                principalColumn: "IdMaterial",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_IngresosMaterial_Proveedores_IdProveedor",
                table: "IngresosMaterial",
                column: "IdProveedor",
                principalTable: "Proveedores",
                principalColumn: "IdProveedor",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_IngresosMaterial_Usuarios_IdUsuario",
                table: "IngresosMaterial",
                column: "IdUsuario",
                principalTable: "Usuarios",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Materiales_MarcasMaterial_IdMarca",
                table: "Materiales",
                column: "IdMarca",
                principalTable: "MarcasMaterial",
                principalColumn: "IdMarca",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Materiales_Presentaciones_IdPresentacion",
                table: "Materiales",
                column: "IdPresentacion",
                principalTable: "Presentaciones",
                principalColumn: "IdPresentacion",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Materiales_TiposMaterial_IdTipoMaterial",
                table: "Materiales",
                column: "IdTipoMaterial",
                principalTable: "TiposMaterial",
                principalColumn: "IdTipoMaterial",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PedidosMaterial_Usuarios_IdUsuario",
                table: "PedidosMaterial",
                column: "IdUsuario",
                principalTable: "Usuarios",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Reportes_Usuarios_IdUsuario",
                table: "Reportes",
                column: "IdUsuario",
                principalTable: "Usuarios",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalidasMaterial_Usuarios_IdUsuario",
                table: "SalidasMaterial",
                column: "IdUsuario",
                principalTable: "Usuarios",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallesIngreso_Materiales_IdMaterial",
                table: "DetallesIngreso");

            migrationBuilder.DropForeignKey(
                name: "FK_DetallesPedido_Materiales_IdMaterial",
                table: "DetallesPedido");

            migrationBuilder.DropForeignKey(
                name: "FK_DetallesSalida_Materiales_IdMaterial",
                table: "DetallesSalida");

            migrationBuilder.DropForeignKey(
                name: "FK_IngresosMaterial_Proveedores_IdProveedor",
                table: "IngresosMaterial");

            migrationBuilder.DropForeignKey(
                name: "FK_IngresosMaterial_Usuarios_IdUsuario",
                table: "IngresosMaterial");

            migrationBuilder.DropForeignKey(
                name: "FK_Materiales_MarcasMaterial_IdMarca",
                table: "Materiales");

            migrationBuilder.DropForeignKey(
                name: "FK_Materiales_Presentaciones_IdPresentacion",
                table: "Materiales");

            migrationBuilder.DropForeignKey(
                name: "FK_Materiales_TiposMaterial_IdTipoMaterial",
                table: "Materiales");

            migrationBuilder.DropForeignKey(
                name: "FK_PedidosMaterial_Usuarios_IdUsuario",
                table: "PedidosMaterial");

            migrationBuilder.DropForeignKey(
                name: "FK_Reportes_Usuarios_IdUsuario",
                table: "Reportes");

            migrationBuilder.DropForeignKey(
                name: "FK_SalidasMaterial_Usuarios_IdUsuario",
                table: "SalidasMaterial");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "TiposMaterial");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Presentaciones");

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesIngreso_Materiales_IdMaterial",
                table: "DetallesIngreso",
                column: "IdMaterial",
                principalTable: "Materiales",
                principalColumn: "IdMaterial",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesPedido_Materiales_IdMaterial",
                table: "DetallesPedido",
                column: "IdMaterial",
                principalTable: "Materiales",
                principalColumn: "IdMaterial",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesSalida_Materiales_IdMaterial",
                table: "DetallesSalida",
                column: "IdMaterial",
                principalTable: "Materiales",
                principalColumn: "IdMaterial",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IngresosMaterial_Proveedores_IdProveedor",
                table: "IngresosMaterial",
                column: "IdProveedor",
                principalTable: "Proveedores",
                principalColumn: "IdProveedor",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IngresosMaterial_Usuarios_IdUsuario",
                table: "IngresosMaterial",
                column: "IdUsuario",
                principalTable: "Usuarios",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Materiales_MarcasMaterial_IdMarca",
                table: "Materiales",
                column: "IdMarca",
                principalTable: "MarcasMaterial",
                principalColumn: "IdMarca",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Materiales_Presentaciones_IdPresentacion",
                table: "Materiales",
                column: "IdPresentacion",
                principalTable: "Presentaciones",
                principalColumn: "IdPresentacion",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Materiales_TiposMaterial_IdTipoMaterial",
                table: "Materiales",
                column: "IdTipoMaterial",
                principalTable: "TiposMaterial",
                principalColumn: "IdTipoMaterial",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PedidosMaterial_Usuarios_IdUsuario",
                table: "PedidosMaterial",
                column: "IdUsuario",
                principalTable: "Usuarios",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reportes_Usuarios_IdUsuario",
                table: "Reportes",
                column: "IdUsuario",
                principalTable: "Usuarios",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SalidasMaterial_Usuarios_IdUsuario",
                table: "SalidasMaterial",
                column: "IdUsuario",
                principalTable: "Usuarios",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
