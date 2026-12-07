using System.Data;
using Microsoft.Data.SqlClient;

namespace AvanceFinal_SistemaGestionEstudiante.Data;

internal static class Db
{
    // Cambiar solamente el servidor si la instancia de SQL Server tiene otro nombre.
    private const string Conexion = @"Server=localhost\SQLEXPRESS;Database=BD_GestionEstudiantes_AvanceFinal;Integrated Security=True;TrustServerCertificate=True;";

    public static DataTable Leer(string sql, params SqlParameter[] parametros)
    {
        using var conexion = new SqlConnection(Conexion);
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddRange(parametros);
        using var adaptador = new SqlDataAdapter(comando);
        var tabla = new DataTable();
        adaptador.Fill(tabla);
        return tabla;
    }

    public static int Ejecutar(string sql, params SqlParameter[] parametros)
    {
        using var conexion = new SqlConnection(Conexion);
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddRange(parametros);
        conexion.Open();
        return comando.ExecuteNonQuery();
    }

    public static object? Escalar(string sql, params SqlParameter[] parametros)
    {
        using var conexion = new SqlConnection(Conexion);
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddRange(parametros);
        conexion.Open();
        var resultado = comando.ExecuteScalar();
        return resultado == DBNull.Value ? null : resultado;
    }

    public static SqlParameter P(string nombre, object? valor) => new(nombre, valor ?? DBNull.Value);
}
