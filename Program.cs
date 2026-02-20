using System;
using System.Collections.Generic;
using System.Linq;

namespace EjercicioAlumnos
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Crear la lista con 8 alumnos
            List<Alumno> lista = new List<Alumno>
            {
                new Alumno { Nombre = "Ramon", Apellido = "Ventura", FechaNacimiento = new DateTime(2000, 1, 10), Nota = 95 },
                new Alumno { Nombre = "Ana", Apellido = "López", FechaNacimiento = new DateTime(2001, 5, 20), Nota = 80 },
                new Alumno { Nombre = "Luis", Apellido = "Perez", FechaNacimiento = new DateTime(2000, 3, 15), Nota = 70 },
                new Alumno { Nombre = "Marta", Apellido = "Ventura", FechaNacimiento = new DateTime(1999, 12, 5), Nota = 88 },
                new Alumno { Nombre = "Jose", Apellido = "García", FechaNacimiento = new DateTime(2002, 7, 30), Nota = 60 },
                new Alumno { Nombre = "Lucía", Apellido = "Torres", FechaNacimiento = new DateTime(2001, 2, 14), Nota = 92 },
                new Alumno { Nombre = "Pedro", Apellido = "Ramírez", FechaNacimiento = new DateTime(2000, 11, 22), Nota = 75 },
                new Alumno { Nombre = "Sofía", Apellido = "Castro", FechaNacimiento = new DateTime(2003, 8, 10), Nota = 100 }
            };

            // 2. Filtro por Apellido (Elegimos "Ventura")
            Console.WriteLine("--- Alumnos con Apellido 'Ventura' ---");
            var filtroApellido = lista.Where(a => a.Apellido == "Ventura");
            foreach (var a in filtroApellido) Console.WriteLine(a);

            // 3. Filtro por Fecha (Elegimos nacidos en el año 2000)
            Console.WriteLine("\n--- Alumnos nacidos en el año 2000 ---");
            var filtroFecha = lista.Where(a => a.FechaNacimiento.Year == 2000);
            foreach (var a in filtroFecha) Console.WriteLine(a);

            // 4. Filtro por Nota (Elegimos notas mayores o iguales a 90)
            Console.WriteLine("\n--- Alumnos con nota de 90 o más ---");
            var filtroNota = lista.Where(a => a.Nota >= 90);
            foreach (var a in filtroNota) Console.WriteLine(a);

            // 5. Promedio de notas
            double promedio = lista.Average(a => a.Nota);
            Console.WriteLine($"\nEl promedio general de la clase es: {promedio}");
            
            // Pausa para que no se cierre la consola rápido
            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}