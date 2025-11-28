using System;
using System.Globalization;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main()
    {
        try
        {
            string filePath = @"C:\Users\Lucas\source\repos\Desafio-Target\C#\DESAFIO JUROS\juros.json";

            
            string json = File.ReadAllText(filePath);

            
            using var document = JsonDocument.Parse(json);
            JsonElement root = document.RootElement;

            
            double valor = root.GetProperty("valor").GetDouble();
            string dataVencimentoStr = root.GetProperty("dataVencimento").GetString();

            
            if (!DateTime.TryParseExact(dataVencimentoStr, "yyyy-MM-dd",
                                      CultureInfo.InvariantCulture,
                                      DateTimeStyles.None, out DateTime dataVencimento))
            {
                Console.WriteLine("Formato de data inválido em juros.json (use yyyy-MM-dd).");
                return;
            }

            DateTime hoje = DateTime.Today;
            TimeSpan diferenca = hoje - dataVencimento;
            int diasAtraso = diferenca.Days;

            if (diasAtraso <= 0)
            {
                Console.WriteLine("Sem atraso. Juros = 0.");
            }
            else
            {
                double taxaPorDia = 0.025;
                double juros = Math.Round(valor * taxaPorDia * diasAtraso, 2);
                double totalPagar = valor + juros;

                CultureInfo cultura = new CultureInfo("pt-BR");

                Console.WriteLine("=== Juros ===");
                Console.WriteLine($"Valor original: {valor.ToString("C", cultura)}");
                Console.WriteLine($"Vencimento: {dataVencimento:yyyy-MM-dd}");
                Console.WriteLine($"Dias de atraso: {diasAtraso}");
                Console.WriteLine($"Juros (2.5%/dia): {juros.ToString("C", cultura)}");
                Console.WriteLine($"Total a pagar: {totalPagar.ToString("C", cultura)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao calcular juros: {ex.Message}");
        }
    }
}
