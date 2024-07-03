using System;
using System.Text;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Digestor_Suplente_y_Colon
{
    public static class Portavo
    {
        private static byte handledevs = 0;
        private static byte[] sernoList = new byte[85];

        public static async Task<bool> Init()
        {
            var res = await RestHelper.GetAsync<bool>("init?to=100&trial=1");
            return res;
        }

        public static async Task<string[]> DetectSensors()
        {
            string texto = "";
            handledevs = await RestHelper.GetAsync<byte>("detectSensors");
            for (int i = 1; i <= handledevs / 17; i++)
            {
                texto += Encoding.UTF8.GetString(sernoList, (i - 1) * 17, 7);
                if (i <= handledevs / 17 - 1)
                    texto += "\n";
            }
            return texto.Split('\n');
        }

        public static async Task<int> GetNumDevices()
        {
            var res = await RestHelper.GetAsync<int>("getNumDevices");
            return res;
        }
    }

    public class PortavoDevice
    {
        public string SN { get; set; }
        public double PH { get; set; }                                       //Último PH leido
        public double TemperaturaPhmetro { get; set; }                       //Última Temperaturaleida
        public bool FailingPortavo { get; set; } = false;


        private byte handledev = 0;
        private byte statusReading = 0;
        private byte[] reading = new byte[8];
        private string[] Fields = new string[] { "Fecha", "Serial Number", "Excepcion" };
        private Logger PHMetroLogger;

        private byte sizeout = 0;
        private bool reconnect = false;
        private int failedTimes = 0;

        public PortavoDevice(string SerialNumber)
        {
            SN = SerialNumber;
            PHMetroLogger = new Logger(@"C:\AINIA\Logs", "PHMetro_" + SN, Fields);
        }

        public async Task<int> Conectar()
        {
            handledev = await RestHelper.GetAsync<byte>("connect?serialNumber=" + SN);
            if (handledev < 101)
            {
                reconnect = false;
                return 1;
            }
            else
            {
                return 0;
            }
        }

        public async void Desconectar()
        {
            await RestHelper.GetAsync<bool>("disconnect?handledev=" + handledev);
        }

        public void LogToDevice(string msg)
        {
            PHMetroLogger.AppendLineaRegistro(new string[] { DateTime.Now.ToString(), SN, msg });
        }

        public async Task<double> ReadSensorPH()
        {
            try
            {
                var response = await RestHelper.GetAsync<SensorResponse>("readSensorPH?handledev=" + handledev);
                if (response.StatusReading == 0)
                {
                    PH = response.Value;
                    failedTimes = 0;
                    FailingPortavo = false;
                    return PH;
                }
                else
                {
                    //if (await Portavo.GetNumDevices() < 5)
                    //{
                    //    reconnect = true;
                    //}
                    //if (reconnect)
                    //{
                    //    try
                    //    {
                    //        await Conectar();
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        PHMetroLogger.AppendLineaRegistro(new string[] { DateTime.Now.ToString(), SN, "Fallo al reconectar: " + ex.Message });
                    //    }
                    //}
                    string errorMessage = "No se puede leer el PHmetro " + SN.ToString();
                    PHMetroLogger.AppendLineaRegistro(new string[] { DateTime.Now.ToString(), SN, errorMessage });
                    Console.WriteLine(errorMessage);
                    if (failedTimes > 15)
                        FailingPortavo = true;
                    failedTimes++;
                    PH = -1;
                    return PH;
                }
            }
            catch 
            {
                return -1;
            }
        }

        public async Task<double> ReadSensorTemperature()
        {
            try
            {
                var response = await RestHelper.GetAsync<SensorResponse>("readSensorTemperature?handledev=" + handledev);
                if (response.StatusReading == 0)
                {
                    TemperaturaPhmetro = response.Value;
                    return TemperaturaPhmetro;
                }
                else
                {
                    //Si no se puede leer el método nos devolverá -1
                    Console.WriteLine("No se pueder leer el Phmetro {0}", SN);
                    TemperaturaPhmetro = -1;
                    return TemperaturaPhmetro;
                }
            }
            catch
            {
                return -1;
            }
        }

        public void Dispose()
        {
            Desconectar();
        }
    }

    public class SensorResponse
    {
        public byte StatusReading { get; set; }
        public double Value { get; set; }
    }
}
