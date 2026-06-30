namespace GestionAlmacenDLola.Helpers
{
    public static class EstadosCalidad
    {
        public const string Bueno = "Bueno";
        public const string PorVencer = "Por Vencer"; // etiqueta calculada, nunca se guarda en BD
        public const string Vencido = "Vencido";
        public const string Danado = "Dañado";

        // Estados que el Inspector o Admin puede asignar manualmente
        public static readonly string[] Asignables = { Bueno, Vencido, Danado };
    }
}
