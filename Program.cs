using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace ConsoleProgram
{
    public class Program
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://rfid-mix-api.br.scania.com/")
        };

        public static async Task Main(string[] args)
        {
            _client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json")
            );

            await GetMixByContractAsync(465, 5, true, 0);
            await GetMixByContractAsync(303, 5, true, 12345);
            await GetMixByContractAsync(1241, 5, true, 0);
        }

        private static async Task GetMixByContractAsync(
            int contractId,
            int qty,
            bool reverseFlag,
            int freezedContractId)
        {
            var url =
                $"api/Mix/GetListByContract?" +
                $"contractId={contractId}&" +
                $"qty={qty}&" +
                $"reverseFlag={reverseFlag}&" +
                $"freezedContractId={freezedContractId}";

            try
            {
                var response = await _client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Contract {contractId} response:");
                    Console.WriteLine(data);
                    Console.WriteLine("--------------------------------------------------");
                }
                else
                {
                    Console.WriteLine(
                        $"Contract {contractId} error: {(int)response.StatusCode} - {response.ReasonPhrase}"
                    );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Contract {contractId} exception: {ex.Message}");
            }
        }
    }
}