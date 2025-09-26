using Estoque.Modelos;
using System.Collections.Generic;

namespace Estoque.Dados
{
    public interface IRepositorio
    {
        bool AdicionarProduto(Produto prod);
        List<Produto> BuscarTodos();
        Produto BuscarPorId(int id);
        bool AtualizarProduto(Produto prod);
        bool AdicionarEstoque(int id, int qtd);
        bool RemoverEstoque(int id, int qtd);
    }
}