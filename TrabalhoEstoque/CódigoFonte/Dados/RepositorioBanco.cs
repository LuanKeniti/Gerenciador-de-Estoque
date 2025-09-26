using Npgsql;
using Estoque.Modelos;
using System.Collections.Generic;

namespace Estoque.Dados
{
    public class RepositorioBanco : IRepositorio
    {
        private string conexao;

        public RepositorioBanco(string conn)
        {
            conexao = conn;
        }

        public bool AdicionarProduto(Produto prod)
        {
            using (var conn = new NpgsqlConnection(conexao))
            {
                conn.Open();
                var sql = "INSERT INTO produto (nome, preco, quantidade) VALUES (@n, @p, @q)";
                
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("n", prod.Nome);
                    cmd.Parameters.AddWithValue("p", prod.Preco);
                    cmd.Parameters.AddWithValue("q", prod.Quantidade);
                    
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<Produto> BuscarTodos()
        {
            var lista = new List<Produto>();
            
            using (var conn = new NpgsqlConnection(conexao))
            {
                conn.Open();
                var sql = "SELECT * FROM produto";
                var cmd = new NpgsqlCommand(sql, conn);
                var reader = cmd.ExecuteReader();
                
                while (reader.Read())
                {
                    lista.Add(new Produto
                    {
                        Id = reader.GetInt32(0),
                        Nome = reader.GetString(1),
                        Preco = reader.GetDecimal(2),
                        Quantidade = reader.GetInt32(3)
                    });
                }
            }
            
            return lista;
        }

        // Outros métodos aqui...
        public Produto BuscarPorId(int id) { /* implementar */ return null; }
        public bool AtualizarProduto(Produto prod) { /* implementar */ return false; }
        public bool AdicionarEstoque(int id, int qtd) { /* implementar */ return false; }
        public bool RemoverEstoque(int id, int qtd) { /* implementar */ return false; }
    }
}