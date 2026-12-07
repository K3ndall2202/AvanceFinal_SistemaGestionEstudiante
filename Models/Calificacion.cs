namespace AvanceFinal_SistemaGestionEstudiante.Models;
public class Calificacion
{
    public int IdCalificacion { get; set; }
    public int IdEstudiante { get; set; }
    public int IdMateria { get; set; }
    public decimal Nota { get; set; }
    public string Estado => Nota >= 70 ? "Aprobado" : "Reprobado";
}
