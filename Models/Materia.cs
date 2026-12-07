namespace AvanceFinal_SistemaGestionEstudiante.Models;
public class Materia
{
    public int IdMateria { get; set; }
    public string CodigoMateria { get; set; } = "";
    public string NombreMateria { get; set; } = "";
    public string Carrera { get; set; } = "Ingeniería en Sistemas";
    public int Bloque { get; set; }
}
