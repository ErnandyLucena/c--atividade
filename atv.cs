using System;
using System.Collections.Generic;

class Produto
{
   public int Id;
   public string Nome;
   public int Quantidade;
   public double PrecoCusto;
   public double PrecoVenda;
 
   public Produto(int id, string nome, int quantidade, double precoCusto, double precoVenda)
   {
       Id = id;
       Nome = nome;
       Quantidade = quantidade;
       PrecoCusto = precoCusto;
       PrecoVenda = precoVenda;
   }
}
 
class Program
{
   static void ReporEstoque(Produto p, int quantidadeAdicional)
   {
       p.Quantidade = p.Quantidade + quantidadeAdicional;
   }
 
   static double CalcularLucroPotencial(List<Produto> lista)
   {
       double lucroTotal = 0.0;
       foreach (Produto produto in lista)        {
           double lucroProduto = (produto.PrecoVenda - produto.PrecoCusto) * produto.Quantidade;
           lucroTotal = lucroTotal + lucroProduto;
       }
       return lucroTotal;
   }
 
   static Produto IdentificarMaiorEstoque(List<Produto> lista)
   {
       Produto produtoLider = lista[0];
       for (int i = 1; i < lista.Count; i++)
       {
           if (lista[i].Quantidade > produtoLider.Quantidade)
           {
               produtoLider = lista[i];
           }
       }
       return produtoLider;
   }
 
   static void ExibirCabecalho()
   {
       Console.WriteLine("=== SISTEMA DE CONTROLE DE ESTOQUE ===");
   }
 
   static void ExibirEstoque(List<Produto> lista)
   {
       foreach (Produto p in lista)
       {
           Console.WriteLine($"[{p.Id}] {p.Nome} | Qtd: {p.Quantidade} | Custo: {p.PrecoCusto:F2} | Venda: {p.PrecoVenda:F2}");
       }
   }
 
   static void Main()
   {
       ExibirCabecalho();
 
       List<Produto> estoque = new List<Produto>
       {
           new Produto(1, "Caneta Azul",     50,  1.50,   3.00),
           new Produto(2, "Caderno 96fl",    30,  8.00,  15.00),
           new Produto(3, "Mochila Escolar", 12, 60.00, 120.00)
       };
 
       Console.WriteLine("\n--- Estoque inicial ---");
       ExibirEstoque(estoque);
 
       Console.WriteLine("\n--- Reposicao: +25 unidades no produto 1 ---");
       ReporEstoque(estoque[0], 25);
       ExibirEstoque(estoque);
 
       double lucro = CalcularLucroPotencial(estoque);
       Console.WriteLine($"\nLucro potencial total: R$ {lucro:F2}");
 
       Produto lider = IdentificarMaiorEstoque(estoque);
       Console.WriteLine($"Lider de estoque: {lider.Nome} ({lider.Quantidade} unidades)");
   }
}
