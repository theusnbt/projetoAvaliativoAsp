using projetoAvaliativoCidade.Models;
using MySql.Data.MySqlClient;

namespace projetoAvaliativoCidade.Repositories
{
    public class LivroRepositorio
    {
        private readonly string _connectionString;
        public LivroRepositorio(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void Inserir(LivroModel livro)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var query = "INSERT INTO livros (Isbn, Nome, Descricao, Valor) VALUES (@Isbn, @Nome, @Descricao, @Valor)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Isbn", livro.Isbn);
                    command.Parameters.AddWithValue("@Nome", livro.Nome);
                    command.Parameters.AddWithValue("@Descricao", livro.Descricao ?? string.Empty);
                    command.Parameters.AddWithValue("@Valor", livro.Valor);
                    command.ExecuteNonQuery();
                }
            }
        }
        public List<LivroModel> Listar()
        {
            var livros = new List<LivroModel>();
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var query = "SELECT Id, Isbn, Nome, Descricao, Valor FROM livros";
                using (var command = new MySqlCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var livro = new LivroModel
                            {
                                Id = reader.GetInt32("Id"),
                                Isbn = reader.GetString("Isbn"),
                                Nome = reader.GetString("Nome"),
                                Descricao = reader.IsDBNull(reader.GetOrdinal("Descricao")) ? null : reader.GetString("Descricao"),
                                Valor = reader.GetDecimal("Valor")
                            };
                            livros.Add(livro);
                        }
                    }
                }
            }
            return livros;
        }
        public bool IsbnExiste(string isbn)
        {
            using var conexao = new MySqlConnection(_connectionString);
            conexao.Open();

            var sql = "SELECT COUNT(*) FROM livro WHERE isbn = @isbn";
            using var cmd = new MySqlCommand(sql, conexao);
            cmd.Parameters.AddWithValue("@isbn", isbn);

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }
}
