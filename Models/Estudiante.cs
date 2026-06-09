public abstract class Estudiante
{
    public string Matricula { get; set; }
    public string Nombre { get; set; }
    public double NotaExamen { get; set; }
    public double NotaPractica { get; set; }

    public abstract double CalcularNotaFinal();

    public virtual void MostrarDatos()
    {
        Console.WriteLine($"Matricula: {Matricula}");
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Nota Final: {CalcularNotaFinal()}");
    }
}