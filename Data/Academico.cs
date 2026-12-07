using System.Data;
using AvanceFinal_SistemaGestionEstudiante.Models;

namespace AvanceFinal_SistemaGestionEstudiante.Data;

internal static class Academico
{
    public const string Carrera = "Ingeniería en Sistemas";

    public static DataTable Estudiantes(string filtro = "") => Db.Leer(
        "SELECT IdEstudiante, Cedula, NombreCompleto, Edad, Correo, Carrera, Bloque FROM dbo.Estudiantes " +
        "WHERE Cedula LIKE @f OR NombreCompleto LIKE @f ORDER BY NombreCompleto", Db.P("@f", "%" + filtro + "%"));

    public static void GuardarEstudiante(Estudiante e)
    {
        if (e.IdEstudiante == 0)
            Db.Ejecutar("INSERT INTO dbo.Estudiantes(Cedula,NombreCompleto,Edad,Correo,Carrera,Bloque) VALUES (@c,@n,@e,@m,@ca,@b)",
                Db.P("@c", e.Cedula), Db.P("@n", e.NombreCompleto), Db.P("@e", e.Edad), Db.P("@m", e.Correo), Db.P("@ca", e.Carrera), Db.P("@b", e.Bloque));
        else
            Db.Ejecutar("UPDATE dbo.Estudiantes SET Cedula=@c,NombreCompleto=@n,Edad=@e,Correo=@m,Carrera=@ca,Bloque=@b WHERE IdEstudiante=@id",
                Db.P("@c", e.Cedula), Db.P("@n", e.NombreCompleto), Db.P("@e", e.Edad), Db.P("@m", e.Correo), Db.P("@ca", e.Carrera), Db.P("@b", e.Bloque), Db.P("@id", e.IdEstudiante));
    }
    public static void EliminarEstudiante(int id) => Db.Ejecutar("DELETE FROM dbo.Estudiantes WHERE IdEstudiante=@id", Db.P("@id", id));

    public static DataTable Materias(int? bloque = null) => Db.Leer(
        "SELECT IdMateria,CodigoMateria,NombreMateria,Carrera,Bloque FROM dbo.Materias WHERE (@b IS NULL OR Bloque=@b) ORDER BY Bloque,CodigoMateria",
        Db.P("@b", bloque));
    public static void GuardarMateria(Materia m)
    {
        if (m.IdMateria == 0)
            Db.Ejecutar("INSERT INTO dbo.Materias(CodigoMateria,NombreMateria,Carrera,Bloque) VALUES (@c,@n,@ca,@b)", Db.P("@c", m.CodigoMateria), Db.P("@n", m.NombreMateria), Db.P("@ca", m.Carrera), Db.P("@b", m.Bloque));
        else
            Db.Ejecutar("UPDATE dbo.Materias SET CodigoMateria=@c,NombreMateria=@n,Carrera=@ca,Bloque=@b WHERE IdMateria=@id", Db.P("@c", m.CodigoMateria), Db.P("@n", m.NombreMateria), Db.P("@ca", m.Carrera), Db.P("@b", m.Bloque), Db.P("@id", m.IdMateria));
    }
    public static void EliminarMateria(int id) => Db.Ejecutar("DELETE FROM dbo.Materias WHERE IdMateria=@id", Db.P("@id", id));

    public static DataTable Calificaciones() => Db.Leer(@"
        SELECT c.IdCalificacion,e.NombreCompleto AS Estudiante,m.NombreMateria AS Materia,
               c.Nota,
               CASE WHEN c.Nota >= 70 THEN 'Aprobado' ELSE 'Reprobado' END AS Estado
        FROM dbo.Calificaciones c JOIN dbo.Estudiantes e ON c.IdEstudiante=e.IdEstudiante
        JOIN dbo.Materias m ON c.IdMateria=m.IdMateria
        ORDER BY e.NombreCompleto,m.NombreMateria");

    public static void GuardarNota(int idEstudiante, int idMateria, decimal nota)
    {
        Db.Ejecutar(@"IF EXISTS(SELECT 1 FROM dbo.Calificaciones WHERE IdEstudiante=@e AND IdMateria=@m)
            UPDATE dbo.Calificaciones SET Nota=@n WHERE IdEstudiante=@e AND IdMateria=@m
            ELSE INSERT INTO dbo.Calificaciones(IdEstudiante,IdMateria,Nota) VALUES(@e,@m,@n)",
            Db.P("@e", idEstudiante), Db.P("@m", idMateria), Db.P("@n", nota));
    }
    public static void EliminarNota(int id) => Db.Ejecutar("DELETE FROM dbo.Calificaciones WHERE IdCalificacion=@id", Db.P("@id", id));

    public static DataTable Reporte() => Db.Leer(@"
        SELECT e.Cedula,e.NombreCompleto AS Estudiante,e.Bloque,
               COUNT(c.IdCalificacion) AS MateriasCalificadas,
               CAST(AVG(c.Nota) AS DECIMAL(6,2)) AS Promedio,
               SUM(CASE WHEN c.Nota >= 70 THEN 1 ELSE 0 END) AS Aprobadas,
               SUM(CASE WHEN c.Nota < 70 THEN 1 ELSE 0 END) AS Reprobadas
        FROM dbo.Estudiantes e LEFT JOIN dbo.Calificaciones c ON e.IdEstudiante=c.IdEstudiante
        GROUP BY e.IdEstudiante,e.Cedula,e.NombreCompleto,e.Bloque ORDER BY e.NombreCompleto");

    public static DataTable Historial(string filtro) => Db.Leer(@"
        SELECT e.Cedula,e.NombreCompleto AS Estudiante,m.CodigoMateria,m.NombreMateria,
               c.Nota,CASE WHEN c.Nota IS NULL THEN 'Sin nota' WHEN c.Nota>=70 THEN 'Aprobado' ELSE 'Reprobado' END AS Estado
        FROM dbo.Estudiantes e JOIN dbo.Materias m ON m.Carrera=e.Carrera AND m.Bloque=e.Bloque
        LEFT JOIN dbo.Calificaciones c ON c.IdEstudiante=e.IdEstudiante AND c.IdMateria=m.IdMateria
        WHERE e.Cedula LIKE @f OR e.NombreCompleto LIKE @f ORDER BY e.NombreCompleto,m.NombreMateria",
        Db.P("@f", "%" + filtro + "%"));
}
