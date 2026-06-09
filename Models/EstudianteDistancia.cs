public class EstudianteDistancia : Estudiante
{
    public override double CalcularNotaFinal()
    {
        return (NotaExamen * 0.6) + (NotaPractica * 0.4);
    }

    public override void MostrarDatos()
    {
        Console.WriteLine("\n[A Distancia]");
        base.MostrarDatos();
    }
}