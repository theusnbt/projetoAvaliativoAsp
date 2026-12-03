using MySql.Data.MySqlClient;
using projetoAvaliativoCidade.Models;

namespace projetoAvaliativoCidade.Repositories
{
    public class LivroRepositorio : ILivroRepositorio
    {
        private readonly string _connectionString;

        public LivroRepositorio(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Connection")
                ?? throw new InvalidOperationException(
                    "Connection string 'Connection' não encontrada.");
        }

        public void Inserir(LivroModel livro)
        {
            using var conexao = new MySqlConnection(_connectionString);
            conexao.Open();

            var sql = @"INSERT INTO livro
                        (isbn, nome, descricao, valor)
                        VALUES
                        (@isbn, @nome, @descricao, @valor)";

            using var cmd = new MySqlCommand(sql, conexao);

            cmd.Parameters.AddWithValue("@isbn", livro.Isbn);
            cmd.Parameters.AddWithValue("@nome", livro.Nome);
            cmd.Parameters.AddWithValue("@descricao",
                (object?)livro.Descricao ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@valor", livro.Valor);

            cmd.ExecuteNonQuery();
        }

        public List<LivroModel> Listar()
        {
            var livros = new List<LivroModel>();

            using var conexao = new MySqlConnection(_connectionString);
            conexao.Open();

            var sql = @"SELECT id, isbn, nome, descricao, valor
                        FROM livro
                        ORDER BY nome";

            using var cmd = new MySqlCommand(sql, conexao);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                livros.Add(new LivroModel
                {
                    Id = reader.GetInt32("id"),
                    Isbn = reader.GetString("isbn"),
                    Nome = reader.GetString("nome"),
                    Descricao = reader.IsDBNull(reader.GetOrdinal("descricao"))
                        ? null
                        : reader.GetString("descricao"),
                    Valor = reader.GetDecimal("valor")
                });
            }

            return livros;
        }

        public bool Atualizar(LivroModel livro)
        {
            using var conexao = new MySqlConnection(_connectionString);
            conexao.Open();

            var sql = @"UPDATE livro
                        SET isbn = @isbn,
                            nome = @nome,
                            descricao = @descricao,
                            valor = @valor
                        WHERE id = @id";

            using var cmd = new MySqlCommand(sql, conexao);

            cmd.Parameters.AddWithValue("@isbn", livro.Isbn);
            cmd.Parameters.AddWithValue("@nome", livro.Nome);
            cmd.Parameters.AddWithValue("@descricao",
                (object?)livro.Descricao ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@valor", livro.Valor);
            cmd.Parameters.AddWithValue("@id", livro.Id);

            return cmd.ExecuteNonQuery() > 0;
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