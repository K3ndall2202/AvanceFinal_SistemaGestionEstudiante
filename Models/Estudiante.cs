namespace AvanceFinal_SistemaGestionEstudiante.Models;
public class Estudiante
{
    public int IdEstudiante { get; set; }
    public string Cedula { get; set; } = "";
    public string NombreCompleto { get; set; } = "";
    public int Edad { get; set; }
    public string Correo { get; set; } = "";
    public string Carrera { get; set; } = "Ingeniería en Sistemas";
    public int Bloque { get; set; }
}
