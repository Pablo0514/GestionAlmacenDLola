# GestionAlmacenDLola 🍞📦

*Sistema de gestión de almacén para control de inventario, movimientos y trazabilidad en una panadería.*

GestionAlmacenDLola es una aplicación web desarrollada para la Panadería y Pastelería D'Lola, pensada para resolver un problema muy concreto: controlar el ingreso y salida de materiales (insumos y empaques), mantener el stock siempre actualizado, y dar a cada trabajador acceso únicamente a lo que su rol necesita dentro del almacén.

## 🚀 Características Principales

* **Control de Inventario:** registro de materiales con actualización automática de stock en cada ingreso o salida, validado mediante transacciones para evitar inconsistencias.
* **Seguridad por Roles:** sistema de autenticación y autorización a la medida (Administrador, Jefe de Almacén, Jefe de Producción, Inspector de Calidad), implementado con un atributo personalizado `[AutorizarRol]` que restringe el acceso a controladores y vistas según el rol de sesión.
* **Catálogos sin Borrado Físico:** Marcas, Tipos de Material, Presentaciones, Proveedores y Materiales nunca se eliminan; solo se activan o desactivan, protegiendo la integridad referencial de la base de datos.
* **Movimientos Inmutables:** los Ingresos, Salidas y Pedidos quedan registrados como historial permanente, sin opción de edición o borrado, garantizando trazabilidad y auditoría real del almacén.
* **Gestión de Pedidos de Producción:** los Jefes de Producción pueden generar pedidos de materiales, visibles únicamente para ellos y para el equipo de Almacén.
* **Reportería:** reportes de inventario general, materiales con bajo stock, e historial de ingresos/salidas filtrable por fecha.
* **Interfaz a medida:** diseño con identidad propia (paleta marrón/crema inspirada en panadería), modales de confirmación personalizados y menú lateral dinámico según el rol del usuario.

## 🛠️ Stack Tecnológico

* **Lenguaje:** C#
* **Framework Web:** ASP.NET Core MVC
* **ORM:** Entity Framework Core (Code First)
* **Base de Datos:** SQL Server
* **Vistas:** Razor Views + Bootstrap 5 + Bootstrap Icons
* **Arquitectura:** MVC (Modelo - Vista - Controlador), con capas adicionales de `Filters` (seguridad transversal) y `Helpers` (reglas de negocio compartidas)
* **Autenticación:** Sesiones de ASP.NET Core con control de roles personalizado (sin ASP.NET Identity, dado el alcance interno del sistema)

Proyecto académico desarrollado para el curso de Diseño y Arquitectura de Software.

Desarrollado por Daniel Salcedo - Estudiante de Ingeniería de Sistemas en UPN.
