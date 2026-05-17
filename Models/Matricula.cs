using System;

namespace AllegroAcademia.Models
{
    public class Matricula
    {
        public int Id { get; set; }
        public string Estudiante { get; set; } = string.Empty;
        public string Instrumento { get; set; } = string.Empty;
        public DateTime FechaMatricula { get; set; }
        public bool Activo { get; set; }
    }
}