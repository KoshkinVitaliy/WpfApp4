using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp4
{
    public class ServerRequest
    {
        private const string url = "http://localhost:4444/TransferSimulator";
        public async static Task<string> GetRequest(string request)
        {
            request = url + "/" + request;

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage responseMessage = await client.GetAsync(request);
                if(responseMessage.IsSuccessStatusCode)
                {
                    return await responseMessage.Content.ReadAsStringAsync();
                }
                else
                {
                    return $"Ошибка: {responseMessage.StatusCode}";
                }
            }
        }
    }
}
