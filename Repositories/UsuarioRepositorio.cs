
using Microsoft.AspNetCore.Identity;
using MySql.Data.MySqlClient;
using projetoAvaliativoCidade.Models;
using System.Data;

namespace projetoAvaliativoCidade.Repositories
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly string _connectionString;
        private readonly PasswordHasher<UsuarioModel> _passwordHasher;

        public UsuarioRepositorio(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Connection")
                ?? throw new InvalidOperationException(
                    "Connection string 'Connection' não encontrada.");

            _passwordHasher = new PasswordHasher<UsuarioModel>();
        }

        public async Task<bool> Cadastrar(UsuarioModel usuario, string senhaPura)
        {
            try
            {
                // Gera o hash da senha
                usuario.SenhaHash = _passwordHasher.HashPassword(
                    usuario, senhaPura);

                using var conexao = new MySqlConnection(_connectionString);

                await conexao.OpenAsync();

                // A tabela se chama usuario (singular)
                var query = @"INSERT INTO usuario
                              (nome, email, senhahash)
                              VALUES
                              (@Nome, @Email, @SenhaHash)";

                using var comando = new MySqlCommand(query, conexao);

                comando.Parameters.AddWithValue("@Nome", usuario.Nome);
                comando.Parameters.AddWithValue("@Email", usuario.Email);
                comando.Parameters.AddWithValue("@SenhaHash", usuario.SenhaHash);

                var linhasAfetadas = await comando.ExecuteNonQueryAsync();

                return linhasAfetadas > 0;
            }
            catch (MySqlException ex)
            {
                throw new Exception(
                    $"Erro ao cadastrar usuário no MySQL: {ex.Message}", ex);
            }
        }

        public async Task<UsuarioModel?> BuscarEmail(string email)
        {
            using var conexao = new MySqlConnection(_connectionString);

            await conexao.OpenAsync();

            var query = @"SELECT id, nome, email, senhahash
                          FROM usuario
                          WHERE email = @Email";

            using var comando = new MySqlCommand(query, conexao);

            comando.Parameters.AddWithValue("@Email", email);

            using var reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new UsuarioModel()
                {
                    Id = Convert.ToInt32(reader["id"]),
                    Nome = reader.GetString("nome"),
                    Email = reader.GetString("email"),
                    SenhaHash = reader.GetString("senhahash")
                };
            }

            return null;
        }
    }
}
