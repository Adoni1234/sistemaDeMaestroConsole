using System.Collections.Generic;
using System.Linq;

public class Grupo
{
    public string Nombre { get; set; }

    public List<Estudiante> Estudiantes { get; set; }

    public Grupo()
    {
        Estudiantes = new List<Estudiante>();
    }

    public OperationResult AgregarEstudiante(Estudiante estudiante)
    {
        Estudiantes.Add(estudiante);

        return new OperationResult
        {
            Success = true,
            Message = "Estudiante agregado correctamente",
            Data = estudiante
        };
    }

    public double PorcentajeAprobados()
    {
        if (Estudiantes.Count == 0)
            return 0;

        int aprobados = Estudiantes.Count(e => e.CalcularNotaFinal() >= 70);

        return (double)aprobados * 100 / Estudiantes.Count;
    }

    public void MostrarCalificaciones()
    {
        foreach (var estudiante in Estudiantes)
        {
            estudiante.MostrarDatos();
            Console.WriteLine("---------------------");
        }
    }
}