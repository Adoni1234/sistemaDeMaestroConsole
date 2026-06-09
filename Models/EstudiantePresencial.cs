public class EstudiantePresencial : Estudiante
{
    public override double CalcularNotaFinal()
    {
        return (NotaExamen * 0.7) + (NotaPractica * 0.3);
    }

    public override void MostrarDatos()
    {
        Console.WriteLine("\n[Presencial]");
        base.MostrarDatos();
    }
}