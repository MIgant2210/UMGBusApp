using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using UMGBusApp.Models;

namespace UMGBusApp.Data
{
    public class ConductorRepository
    {
        private readonly string connectionString = "Server=localhost;Database=UMGBusDB;Trusted_Connection=True;";

        public List<Conductor> ObtenerConductores()
        {
            var lista = new List<Conductor>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Conductores";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Conductor
                    {
                        IdConductor = (int)reader["IdConductor"],
                        NombreCompleto = reader["NombreCompleto"].ToString(),
                        DPI = reader["DPI"].ToString(),
                        Licencia = reader["Licencia"].ToString(),
                        Telefono = reader["Telefono"].ToString(),
                        Direccion = reader["Direccion"].ToString(),
                        FechaIngreso = (DateTime)reader["FechaIngreso"],
                        Estado = reader["Estado"].ToString()
                    });
                }
            }
            return lista;
        }

        public void InsertarConductor(Conductor conductor)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Conductores (NombreCompleto, DPI, Licencia, Telefono, Direccion, FechaIngreso, Estado)
                                 VALUES (@NombreCompleto, @DPI, @Licencia, @Telefono, @Direccion, @FechaIngreso, @Estado)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NombreCompleto", conductor.NombreCompleto);
                cmd.Parameters.AddWithValue("@DPI", conductor.DPI);
                cmd.Parameters.AddWithValue("@Licencia", conductor.Licencia);
                cmd.Parameters.AddWithValue("@Telefono", conductor.Telefono);
                cmd.Parameters.AddWithValue("@Direccion", conductor.Direccion);
                cmd.Parameters.AddWithValue("@FechaIngreso", conductor.FechaIngreso);
                cmd.Parameters.AddWithValue("@Estado", conductor.Estado);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
