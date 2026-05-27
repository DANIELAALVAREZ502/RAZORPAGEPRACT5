namespace ProyectoWeb5.Models
{
    public class EmpleadoDeveloper
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad {  get; set; }
        public string Email { get; set; }
        public string Direccion {  get; set; }
        public string Telefono { get; set; }
        public string Departamento { get; set; }
        public int BugsReparados { get; set; }
        public int AplicacionesCreadas { get; set; }
    }
}
