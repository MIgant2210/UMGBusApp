using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using UMGBusApp.Models;

namespace UMGBusApp.Data
{
    public class BitacoraRepository
    {
        private readonly string connectionString = "Server=localhost;Database=UMGBusDB;Trusted_Connection=True;";

        public void RegistrarAccion(Bitacora log)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Bitacora (IdUsuario, FechaHora, Accion)
                                 VALUES (@IdUsuario, @FechaHora, @Accion)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdUsuario", log.IdUsuario);
                cmd.Parameters.AddWithValue("@FechaHora", log.FechaHora);
                cmd.Parameters.AddWithValue("@Accion", log.Accion);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Bitacora> ObtenerTodos()
        {
            var lista = new List<Bitacora>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Bitacora ORDER BY FechaHora DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Bitacora
                    {
                        IdLog = (int)reader["IdLog"],
                        IdUsuario = (int)reader["IdUsuario"],
                        FechaHora = (DateTime)reader["FechaHora"],
                        Accion = reader["Accion"].ToString()
                    });
                }
            }
            return lista;
        }

        public List<Bitacora> ObtenerFiltrados(int idUsuario, DateTime desde, DateTime hasta)
        {
            var lista = new List<Bitacora>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT * FROM Bitacora 
                         WHERE (@IdUsuario = 0 OR IdUsuario = @IdUsuario)
                         AND FechaHora BETWEEN @Desde AND @Hasta
                         ORDER BY FechaHora DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                cmd.Parameters.AddWithValue("@Desde", desde);
                cmd.Parameters.AddWithValue("@Hasta", hasta);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Bitacora
                    {
                        IdLog = (int)reader["IdLog"],
                        IdUsuario = (int)reader["IdUsuario"],
                        FechaHora = (DateTime)reader["FechaHora"],
                        Accion = reader["Accion"].ToString()
                    });
                }
            }
            return lista;
        }

    }
}

