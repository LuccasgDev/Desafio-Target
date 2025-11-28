using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Produto
{
    public int CodigoProduto { get; set; }
    public string DescricaoProduto { get; set; }
    public int Estoque { get; set; }
}

class Movimentacao
{
    public string Id { get; set; }
    public int CodigoProduto { get; set; }
    public string DescricaoProduto { get; set; }
    public int Quantidade { get; set; }
    public string Tipo { get; set; }
}

class Program
{
    static void Main()
    {
        ProcessarMovimentacao();
    }

    public static void ProcessarMovimentacao()
    {
        try
        {
            string filePath = @"C:\Users\Lucas\source\repos\Desafio-Target\C#\DESAFIO ESTOQUE\estoque.json";
            string jsonString = File.ReadAllText(filePath);

            JsonDocument docEstoque = JsonDocument.Parse(jsonString);
            JsonElement estoqueArray = docEstoque.RootElement.GetProperty("estoque");

            List<Produto> produtos = new List<Produto>();

            foreach (JsonElement produtoJson in estoqueArray.EnumerateArray())
            {
                Produto produto = new Produto
                {
                    CodigoProduto = produtoJson.GetProperty("codigoProduto").GetInt32(),
                    DescricaoProduto = produtoJson.GetProperty("descricaoProduto").GetString(),
                    Estoque = produtoJson.GetProperty("estoque").GetInt32()
                };
                produtos.Add(produto);
            }

            string movFilePath = @"C:\Users\Lucas\source\repos\Desafio-Target\C#\DESAFIO ESTOQUE\movimentacoes.json";
            string movsJson = File.ReadAllText(movFilePath);

            JsonDocument docMov = JsonDocument.Parse(movsJson);
            JsonElement movsArray = docMov.RootElement.GetProperty("movimentacoes");

            List<Movimentacao> movimentacoes = new List<Movimentacao>();

            foreach (JsonElement movJson in movsArray.EnumerateArray())
            {
                Movimentacao mov = new Movimentacao
                {
                    Id = movJson.GetProperty("id").GetString(),
                    CodigoProduto = movJson.GetProperty("codigoProduto").GetInt32(),
                    DescricaoProduto = movJson.GetProperty("descricao").GetString(),
                    Quantidade = movJson.GetProperty("quantidade").GetInt32(),
                    Tipo = movJson.GetProperty("tipo").GetString()
                };
                movimentacoes.Add(mov);
            }

            Console.WriteLine("=== Movimentações aplicadas ===");

            foreach (Movimentacao mov in movimentacoes)
            {
                Produto produto = produtos.Find(p => p.CodigoProduto == mov.CodigoProduto);

                if (produto == null)
                {
                    Console.WriteLine($"Produto {mov.CodigoProduto} não encontrado. Mov {mov.Id} pulado.");
                    continue;
                }

                if (mov.Tipo.ToLower() == "entrada")
                {
                    produto.Estoque += mov.Quantidade;
                }
                else if (mov.Tipo.ToLower() == "saida")
                {
                    produto.Estoque -= mov.Quantidade;
                }
                else
                {
                    Console.WriteLine($"Tipo inválido em mov {mov.Id}. Use 'entrada' ou 'saida'");
                    continue;
                }

                Console.WriteLine(
                    $"Mov {mov.Id} | Produto {produto.CodigoProduto} ({produto.DescricaoProduto}) | " +
                    $"Tipo {mov.Tipo} | Quantidade {mov.Quantidade} | Estoque final = {produto.Estoque}"
                );
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao processar movimentações: {ex.Message}");
        }
    }
}
