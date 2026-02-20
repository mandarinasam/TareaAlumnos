using System;

namespace EjercicioAlumnos
{
    public class Alumno
    {
        // Atributos solicitados
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public double Nota { get; set; }

        // Esto sirve para que al hacer Console.WriteLine se vea bonito
        public override string ToString()
        {
            return $"{Nombre} {Apellido} | Nacimiento: {FechaNacimiento.ToShortDateString()} | Nota: {Nota}";
        }
    }
}