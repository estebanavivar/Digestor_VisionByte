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
            //string RutaServidor = "https://localhost:44331/";
            try
            {
                TResult result;
                {
                    using (var client = new HttpClient())
                    {
                        var response = await client.GetAsync($"{RutaServidor}{url}");
                        if (response.IsSuccessStatusCode)
                        {
                            var responseContent = response.Content;
                            result = JsonConvert.DeserializeObject<TResult>(await responseContent.ReadAsStringAsync());
                        }
                        else
                        {
                            throw new Exception(response.ReasonPhrase);
                        }
                    }
                }

                return result;
            }
            catch (Exception ex) 
            {
                throw new Exception(ex.Message);
            }
        }
    }
}