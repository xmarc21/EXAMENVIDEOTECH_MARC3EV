using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

public class GestorBD
{
    private MySqlConnection conexion;

    // 🔹 3.1 CONEXIÓN
    public GestorBD()
    {
        var builder = new MySqlConnectionStringBuilder
        {
            Server = "localhost",
            UserID = "root",
            Password = "",
            Database = "videotech"
        };