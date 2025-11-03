using System.Collections.Generic;
using System.Data.SqlClient;
using UMGBusApp.Models;

namespace UMGBusApp.Data
{
    public class ParadaRepository
    {
        private readonly string connectionString = "Server=localhost;Database=UMGBusDB;Trusted_Connection=True;";

        public List<Parada> ObtenerParadas()
        {
            var lista = new List<Parada>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Paradas";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Parada
                    {
                        IdParada = (int)reader["IdParada"],
                        IdRuta = (int)reader["IdRuta"],
                        NombreParada = reader["NombreParada"].ToString()
                    });
                }
            }
            return lista;
        }

        public void InsertarParada(Parada parada)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Paradas (IdRuta, NombreParada)
                                 VALUES (@IdRuta, @NombreParada)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdRuta", parada.IdRuta);
                cmd.Parameters.AddWithValue("@NombreParada", parada.NombreParada);
                cmd.ExecuteNonQuery();
            }
        }
    }
}

