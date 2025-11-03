using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using UMGBusApp.Models;

namespace UMGBusApp.Data
{
    public class HorarioRepository
    {
        private readonly string connectionString = "Server=localhost;Database=UMGBusDB;Trusted_Connection=True;";

        public List<Horario> ObtenerHorarios()
        {
            var lista = new List<Horario>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Horarios";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Horario
                    {
                        IdHorario = (int)reader["IdHorario"],
                        IdRuta = (int)reader["IdRuta"],
                        HoraSalida = (TimeSpan)reader["HoraSalida"],
                        HoraLlegada = (TimeSpan)reader["HoraLlegada"]
                    });
                }
            }
            return lista;
        }

        public void InsertarHorario(Horario horario)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Horarios (IdRuta, HoraSalida, HoraLlegada)
                                 VALUES (@IdRuta, @HoraSalida, @HoraLlegada)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdRuta", horario.IdRuta);
                cmd.Parameters.AddWithValue("@HoraSalida", horario.HoraSalida);
                cmd.Parameters.AddWithValue("@HoraLlegada", horario.HoraLlegada);
                cmd.ExecuteNonQuery();
            }
        }
    }
}

