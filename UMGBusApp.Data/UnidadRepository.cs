using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using UMGBusApp.Models;

namespace UMGBusApp.Data
{
    public class UnidadRepository
    {
        private readonly string connectionString = "Server=localhost;Database=UMGBusDB;Trusted_Connection=True;";

        public List<Unidad> ObtenerUnidades()
        {
            var lista = new List<Unidad>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Unidades";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Unidad
                    {
                        IdUnidad = (int)reader["IdUnidad"],
                        Placa = reader["Placa"].ToString(),
                        Marca = reader["Marca"].ToString(),
                        Modelo = reader["Modelo"].ToString(),
                        Año = (int)reader["Año"],
                        Capacidad = (int)reader["Capacidad"],
                        Estado = reader["Estado"].ToString(),
                        FechaAdquisicion = (DateTime)reader["FechaAdquisicion"]
                    });
                }
            }
            return lista;
        }

        public void InsertarUnidad(Unidad unidad)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Unidades (Placa, Marca, Modelo, Año, Capacidad, Estado, FechaAdquisicion)
                                 VALUES (@Placa, @Marca, @Modelo, @Año, @Capacidad, @Estado, @FechaAdquisicion)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Placa", unidad.Placa);
                cmd.Parameters.AddWithValue("@Marca", unidad.Marca);
                cmd.Parameters.AddWithValue("@Modelo", unidad.Modelo);
                cmd.Parameters.AddWithValue("@Año", unidad.Año);
                cmd.Parameters.AddWithValue("@Capacidad", unidad.Capacidad);
                cmd.Parameters.AddWithValue("@Estado", unidad.Estado);
                cmd.Parameters.AddWithValue("@FechaAdquisicion", unidad.FechaAdquisicion);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
