using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using UMGBusApp.Models;

namespace UMGBusApp.Data
{
    public class MantenimientoRepository
    {
        private readonly string connectionString = "Server=localhost;Database=UMGBusDB;Trusted_Connection=True;";

        public List<Mantenimiento> ObtenerMantenimientos()
        {
            var lista = new List<Mantenimiento>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Mantenimientos";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Mantenimiento
                    {
                        IdMantenimiento = (int)reader["IdMantenimiento"],
                        IdUnidad = (int)reader["IdUnidad"],
                        FechaServicio = (DateTime)reader["FechaServicio"],
                        Tipo = reader["Tipo"].ToString(),
                        Proveedor = reader["Proveedor"].ToString(),
                        Costo = Convert.ToDecimal(reader["Costo"])
                    });
                }
            }
            return lista;
        }

        public void InsertarMantenimiento(Mantenimiento mantenimiento)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Mantenimientos (IdUnidad, FechaServicio, Tipo, Proveedor, Costo)
                                 VALUES (@IdUnidad, @FechaServicio, @Tipo, @Proveedor, @Costo)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdUnidad", mantenimiento.IdUnidad);
                cmd.Parameters.AddWithValue("@FechaServicio", mantenimiento.FechaServicio);
                cmd.Parameters.AddWithValue("@Tipo", mantenimiento.Tipo);
                cmd.Parameters.AddWithValue("@Proveedor", mantenimiento.Proveedor);
                cmd.Parameters.AddWithValue("@Costo", mantenimiento.Costo);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
