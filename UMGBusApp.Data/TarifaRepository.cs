using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using UMGBusApp.Models;

namespace UMGBusApp.Data
{
    public class TarifaRepository
    {
        private readonly string connectionString = "Server=localhost;Database=UMGBusDB;Trusted_Connection=True;";

        public List<Tarifa> ObtenerTarifas()
        {
            var lista = new List<Tarifa>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Tarifas";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Tarifa
                    {
                        IdTarifa = (int)reader["IdTarifa"],
                        TipoPasajero = reader["TipoPasajero"].ToString(),
                        Precio = Convert.ToDecimal(reader["Precio"])
                    });
                }
            }
            return lista;
        }

        public void InsertarTarifa(Tarifa tarifa)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Tarifas (TipoPasajero, Precio)
                                 VALUES (@TipoPasajero, @Precio)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TipoPasajero", tarifa.TipoPasajero);
                cmd.Parameters.AddWithValue("@Precio", tarifa.Precio);
                cmd.ExecuteNonQuery();
            }
        }
    }
}

