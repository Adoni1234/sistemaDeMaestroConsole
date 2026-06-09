using System;

class Program
{
    static void Main()
    {
        Asignatura programacion = new Asignatura
        {
            Nombre = "Programacion I"
        };

        Grupo grupoA = new Grupo
        {
            Nombre = "Grupo A"
        };

        programacion.Grupos.Add(grupoA);

        int cantidad;

        Console.Write("Cantidad de estudiantes: ");
        cantidad = int.Parse(Console.ReadLine());

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"\nEstudiante #{i + 1}");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Matricula: ");
            string matricula = Console.ReadLine();

            Console.Write("Tipo (1=Presencial, 2=Distancia): ");
            int tipo = int.Parse(Console.ReadLine());

            Console.Write("Nota examen: ");
            double examen = double.Parse(Console.ReadLine());

            Console.Write("Nota practica: ");
            double practica = double.Parse(Console.ReadLine());

            Estudiante estudiante;

            if (tipo == 1)
            {
                estudiante = new EstudiantePresencial();
            }
            else
            {
                estudiante = new EstudianteDistancia();
            }

            estudiante.Nombre = nombre;
            estudiante.Matricula = matricula;
            estudiante.NotaExamen = examen;
            estudiante.NotaPractica = practica;

            grupoA.AgregarEstudiante(estudiante);
        }

        Console.WriteLine("\n===== LISTADO DE ESTUDIANTES =====");

        grupoA.MostrarCalificaciones();

        Console.WriteLine(
            $"\nPorcentaje de aprobados: {grupoA.PorcentajeAprobados():F2}%");

        Console.ReadKey();
    }
}