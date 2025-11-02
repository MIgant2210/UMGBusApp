using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using UMGBusApp.Models;

namespace UMGBusApp.Data
{
    public class BoletoRepository
    {
        private readonly string connectionString = "Server=localhost;Database=UMGBusDB;Trusted_Connection=True;";

        public List<Boleto> ObtenerBoletos()
        {
            var lista = new List<Boleto>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Boletos";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Boleto
                    {
                        IdBoleto = (int)reader["IdBoleto"],
                        IdViaje = (int)reader["IdViaje"],
                        NombrePasajero = reader["NombrePasajero"].ToString(),
                        FechaHora = (DateTime)reader["FechaHora"],
                        TarifaAplicada = Convert.ToDecimal(reader["TarifaAplicada"]),
                        Estado = reader["Estado"].ToString()
                    });
                }
            }
            return lista;
        }

        public void InsertarBoleto(Boleto boleto)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Boletos (IdViaje, NombrePasajero, FechaHora, TarifaAplicada, Estado)
                                 VALUES (@IdViaje, @NombrePasajero, @FechaHora, @TarifaAplicada, @Estado)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdViaje", boleto.IdViaje);
                cmd.Parameters.AddWithValue("@NombrePasajero", boleto.NombrePasajero);
                cmd.Parameters.AddWithValue("@FechaHora", boleto.FechaHora);
                cmd.Parameters.AddWithValue("@TarifaAplicada", boleto.TarifaAplicada);
                cmd.Parameters.AddWithValue("@Estado", boleto.Estado);
                cmd.ExecuteNonQuery();
            }
        }
    }
}

