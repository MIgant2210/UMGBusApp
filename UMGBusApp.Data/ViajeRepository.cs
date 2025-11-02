using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using UMGBusApp.Models;

namespace UMGBusApp.Data
{
    public class ViajeRepository
    {
        private readonly string connectionString = "Server=localhost;Database=UMGBusDB;Trusted_Connection=True;";

        public List<Viaje> ObtenerViajes()
        {
            var lista = new List<Viaje>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Viajes";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Viaje
                    {
                        IdViaje = (int)reader["IdViaje"],
                        IdUnidad = (int)reader["IdUnidad"],
                        IdConductor = (int)reader["IdConductor"],
                        IdRuta = (int)reader["IdRuta"],
                        Fecha = (DateTime)reader["Fecha"],
                        Estado = reader["Estado"].ToString()
                    });
                }
            }
            return lista;
        }

        public void InsertarViaje(Viaje viaje)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Viajes (IdUnidad, IdConductor, IdRuta, Fecha, Estado)
                                 VALUES (@IdUnidad, @IdConductor, @IdRuta, @Fecha, @Estado)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdUnidad", viaje.IdUnidad);
                cmd.Parameters.AddWithValue("@IdConductor", viaje.IdConductor);
                cmd.Parameters.AddWithValue("@IdRuta", viaje.IdRuta);
                cmd.Parameters.AddWithValue("@Fecha", viaje.Fecha);
                cmd.Parameters.AddWithValue("@Estado", viaje.Estado);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
