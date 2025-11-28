using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;

public class Program
{
    public static void Main(string[] args)
    {
        CalcularComissoes();
    }

    public static void CalcularComissoes()
    {
        try
        {
            string filePath = @"C:\Users\Lucas\source\repos\Desafio-Target\C#\DESAFIO VENDAS\vendas.json";
            string jsonString = File.ReadAllText(filePath);


            using JsonDocument document = JsonDocument.Parse(jsonString);
            JsonElement root = document.RootElement;
            JsonElement vendasArray = root.GetProperty("vendas");

            Dictionary<string, double> comissoes = new Dictionary<string, double>();

            foreach (JsonElement venda in vendasArray.EnumerateArray())
            {
                // proteção contra nulos
                string vendedor = venda.GetProperty("vendedor").GetString() ?? "Desconhecido";
                double valor = venda.GetProperty("valor").GetDouble();

                double porcentagem;
                if (valor >= 500)
                    porcentagem = 0.05;
                else if (valor >= 100)
                    porcentagem = 0.01;
                else
                    porcentagem = 0.0;

                double comissao = valor * porcentagem;

                if (comissoes.ContainsKey(vendedor))
                    comissoes[vendedor] += comissao;
                else
                    comissoes[vendedor] = comissao;
            }

            Console.WriteLine("=== Comissão por vendedor ===");
            CultureInfo cultura = new CultureInfo("pt-BR");

            foreach (var item in comissoes)
            {
                Console.WriteLine($"{item.Key}: {item.Value.ToString("C", cultura)}");
            }
            Console.WriteLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao calcular comissões: {ex.Message}");
        }
    }
}
