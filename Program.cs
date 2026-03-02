using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Iniciando requisição para obter conselho...");

        using (HttpClient client = new HttpClient())
        {
            try
            {
                string url = "https://api.adviceslip.com/advice";

                HttpResponseMessage response = await client.GetAsync(url);

                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                var adviceResponse = JsonSerializer.Deserialize<AdviceResponse>(json);

                Console.WriteLine("\nConselho de Hoje:");
                Console.WriteLine(adviceResponse.slip.advice);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao consumir a API:");
                Console.WriteLine(ex.Message);
            }
        }

        Console.WriteLine("\nFim da execução.");
        Console.ReadKey();
    }
}

public class AdviceResponse
{
    public Slip slip { get; set; }
}

public class Slip
{
    public int id { get; set; }
    public string advice { get; set; }
}