using System.Collections.Generic;

public class Asignatura
{
    public string Nombre { get; set; }

    public List<Grupo> Grupos { get; set; }

    public Asignatura()
    {
        Grupos = new List<Grupo>();
    }
}