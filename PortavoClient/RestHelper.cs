using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Digestor_Suplente_y_Colon
{
    public class RestHelper
    {
        public static async Task<TResult> GetAsync<TResult>(string url)
        {
            string RutaServidor = "http://localhost/portavows/";

            try
            {
                using (var client = new HttpClient())
                {
                    var response = await client.GetAsync($"{RutaServidor}{url}");

                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<TResult>(responseContent);
                    }
                    else
                    {
                        throw new HttpRequestException($"Error al hacer la solicitud HTTP: {response.StatusCode} - {response.ReasonPhrase}");
                    }
                }
            }
            catch (Exception ex) 
            {
                throw new Exception(ex.Message);
            }
        }
    }
}