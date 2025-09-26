
using Estoque.Dados;
using Estoque.Servicos;
using Estoque.Modelos;
using System;

namespace Estoque.App
{
    class Programa
    {
        static ServicoEstoque servico;

        static void Main(string[] args)
        {
            Console.WriteLine("Iniciando sistema...");
            
            // Configurar conexão - mudar para seus dados
            string conn = "Host=localhost;Database=estoque;Username=postgres;Password=123";
            var repo = new RepositorioBanco(conn);
            servico = new ServicoEstoque(repo);
            
            MenuPrincipal();
        }

        static void MenuPrincipal()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== CONTROLE DE ESTOQUE ===");
                Console.WriteLine("1. Cadastrar produto");
                Console.WriteLine("2. Listar produtos");
                Console.WriteLine("3. Sair");
                Console.Write("Opção: ");
                
                var op = Console.ReadLine();
                
                switch (op)
                {
                    case "1": Cadastrar(); break;
                    case "2": Listar(); break;
                    case "3": return;
                    default: Console.WriteLine("Inválido!"); break;
                }
                
                Console.ReadKey();
            }
        }

        static void Cadastrar()
        {
            Console.Write("Nome: ");
            var nome = Console.ReadLine();
            
            Console.Write("Preço: ");
            var preco = decimal.Parse(Console.ReadLine());
            
            Console.Write("Quantidade: ");
            var qtd = int.Parse(Console.ReadLine());
            
            var prod = new Produto { Nome = nome, Preco = preco, Quantidade = qtd };
            var msg = servico.CadastrarProduto(prod);
            
            Console.WriteLine(msg);
        }

        static void Listar()
        {
            var produtos = servico.ListarProdutos();
            
            foreach (var p in produtos)
            {
                Console.WriteLine($"{p.Id} - {p.Nome} - R$ {p.Preco} - Estoque: {p.Quantidade}");
            }
        }
    }
}