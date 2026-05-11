using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

public class GestorBD
{
    private MySqlConnection conexion;

    //  3.1 CONEXIÓN
    public GestorBD()
    {
        var builder = new MySqlConnectionStringBuilder
        {
            Server = "localhost",
            UserID = "root",
            Password = "",
            Database = "videotech"
        };

        conexion = new MySqlConnection(builder.ConnectionString);
    }

    // 3.2 INSERTAR
    public void Insertar(Pelicula p)
    {
        try
        {
            conexion.Open();

            string sql = "INSERT INTO pelicula (titulo, director, anyo, disponible) " +
                         "VALUES (@titulo, @director, @anyo, @disponible)";

            MySqlCommand cmd = new MySqlCommand(sql, conexion); cmd.Parameters.AddWithValue("@titulo", p.Titulo);
            cmd.Parameters.AddWithValue("@director", p.Director);
            cmd.Parameters.AddWithValue("@anyo", p.Anyo);
            cmd.Parameters.AddWithValue("@disponible", p.Disponible);

            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al insertar: " + ex.Message);
        }
        finally
        {
            conexion.Close();
        }
    }

