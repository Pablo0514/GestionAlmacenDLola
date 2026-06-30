namespace GestionAlmacenDLola.Helpers
{
    public static class Roles
    {
        public const string Administrador = "Administrador";
        public const string JefeAlmacen = "Jefe de Almacén";
        public const string JefeProduccion = "Jefe de Producción";
        public const string InspectorCalidad = "Inspector de Calidad";

        public static readonly string[] Todos =
        {
            Administrador, JefeAlmacen, JefeProduccion, InspectorCalidad
        };
    }
}