using System;
using Estacionamento.Data;
using Estacionamento.Models;
using Microsoft.Data.SqlClient;

namespace Estacionamento.Repositories
{
    public class VeiculoRepository
    {
        public Veiculo CadastrarOuBuscar(Veiculo veiculo)
        {
            Conexao db = new Conexao();
            SqlConnection conexao = db.PegarConexao();
            conexao.Open();

            string queryBusca = "SELECT Id FROM Veiculos WHERE Placa = @Placa";
            SqlCommand cmdBusca = new SqlCommand(queryBusca, conexao);
            cmdBusca.Parameters.AddWithValue("@Placa", veiculo.Placa.Trim().ToUpper());

            SqlDataReader leitor = cmdBusca.ExecuteReader();

            if (leitor.Read())
            {
                veiculo.Id = Convert.ToInt32(leitor["Id"]);
                leitor.Close();
                conexao.Close();
                return veiculo;
            }
            leitor.Close();

            string queryInsert = "INSERT INTO Veiculos (Placa, Modelo, Cor, Tipo) VALUES (@Placa, @Modelo, @Cor, @Tipo); SELECT SCOPE_IDENTITY();";
            SqlCommand cmdInsert = new SqlCommand(queryInsert, conexao);
            cmdInsert.Parameters.AddWithValue("@Placa", veiculo.Placa.Trim().ToUpper());
            cmdInsert.Parameters.AddWithValue("@Modelo", veiculo.Modelo ?? (object)DBNull.Value);
            cmdInsert.Parameters.AddWithValue("@Cor", veiculo.Cor ?? (object)DBNull.Value);
            cmdInsert.Parameters.AddWithValue("@Tipo", (int)veiculo.Tipo);

            veiculo.Id = Convert.ToInt32(cmdInsert.ExecuteScalar());
            conexao.Close();
            return veiculo;
        }
    }
}