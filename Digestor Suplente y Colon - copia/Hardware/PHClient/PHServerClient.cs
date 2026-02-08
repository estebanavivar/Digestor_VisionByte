using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Digestor_Suplente_y_Colon
{
    public class PHServerClient
    {
        private TcpClient client;
        private NetworkStream stream;
        private string serverIP;
        private int serverPort;
        public bool is_connected { get; private set; }

        public PHServerClient(string serverIP = "127.0.0.1", int serverPort = 8088)
        {
            this.serverIP = serverIP;
            this.serverPort = serverPort;
            is_connected = false;
        }

        public void connect()
        {
            try
            {
                if (client?.Connected == true)
                {
                    is_connected = true;
                    return;
                }

                client = new TcpClient();
                client.Connect(serverIP, serverPort);
                stream = client.GetStream();
                is_connected = true;
                Console.WriteLine("Conectado al server PH");
            }
            catch (Exception ex)
            {
                is_connected = false;
                Console.WriteLine($"Error connecting to PH server: {ex.Message}");
            }
        }

        public void close()
        {
            try
            {
                is_connected = false;
                stream?.Close();
                client?.Close();
                Console.WriteLine("Desconectado de server PH");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error closing PH server connection: {ex.Message}");
            }
        }

        public Dictionary<string, (float temp, float ph)> read_all()
        {
            var result = new Dictionary<string, (float temp, float ph)>();
            
            if (!is_connected)
            {
                return result;
            }

            try
            {
                // Enviar comando read_all
                byte[] command = Encoding.UTF8.GetBytes("read_all");
                stream.Write(command, 0, command.Length);

                // Leer respuesta
                byte[] buffer = new byte[4096];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                
                if (bytesRead > 0)
                {
                    string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    
                    // Parsear JSON
                    JObject json = JObject.Parse(response);
                    
                    if (json["message"]?.ToString() == "OK")
                    {
                        foreach (var property in json.Properties())
                        {
                            if (property.Name != "message")
                            {
                                string serial = property.Name;
                                var data = property.Value;
                                float temp = data["temp"]?.ToObject<float>() ?? -1;
                                float ph = data["ph"]?.ToObject<float>() ?? -1;
                                
                                result[serial] = (temp, ph);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading from PH server: {ex.Message}");
                is_connected = false;
            }

            return result;
        }

        public void Dispose()
        {
            close();
        }
    }
}