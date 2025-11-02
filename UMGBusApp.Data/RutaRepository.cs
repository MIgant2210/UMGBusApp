using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using UMGBusApp.Models;

namespace UMGBusApp.Data
{
    public class RutaRepository
    {
        private readonly string connectionString = "Server=localhost;Database=UMGBusDB;Trusted_Connection=True;";

        public List<Ruta> ObtenerRutas()
        {
            var lista = new List<Ruta>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Rutas";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Ruta
                    {
                        IdRuta = (int)reader["IdRuta"],
                        Origen = reader["Origen"].ToString(),
                        Destino = reader["Destino"].ToString(),
                        TiempoEstimado = reader["TiempoEstimado"].ToString()
                    });
                }
            }
            return lista;
        }

        public void InsertarRuta(Ruta ruta)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Rutas (Origen, Destino, TiempoEstimado)
                                 VALUES (@Origen, @Destino, @TiempoEstimado)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Origen", ruta.Origen);
                cmd.Parameters.AddWithValue("@Destino", ruta.Destino);
                cmd.Parameters.AddWithValue("@TiempoEstimado", ruta.TiempoEstimado);
                cmd.ExecuteNonQuery();
            }
        }
    }
}


