using System;

namespace Estoque.Modelos
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }

      
        public bool Validar()
        {
            if (string.IsNullOrEmpty(Nome)) return false;
            if (Preco <= 0) return false;
            if (Quantidade < 0) return false;
            
            return true;
        }
    }
}