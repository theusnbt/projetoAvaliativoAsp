using projetoAvaliativoCidade.Models;

namespace projetoAvaliativoCidade.Repositories
{
    public interface ILivroRepositorio
    {
        void Inserir(LivroModel livro);
        List<LivroModel> Listar();
        bool Atualizar(LivroModel livro);
        bool IsbnExiste(string isbn);
    }
}
