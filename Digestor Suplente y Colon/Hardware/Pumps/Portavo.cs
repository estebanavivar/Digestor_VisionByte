using System;
using System.Text;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Digestor_Suplente_y_Colon
{
    public class PortavoDevice
    {
        public string SN { get; set; }              // Serial Number del dispositivo
        public string SerialNumber => SN;          // Compatibilidad con código existente
        public double PH { get; set; }             // Último PH leído
        public double TemperaturaPhmetro { get; set; } // Última Temperatura leída
        public float Temperature { get; set; }      // Temperatura en float para compatibilidad
        public bool FailingPortavo { get; set; } = false;
        public bool ResetAllPortavo { get; set; } = false;

        private string[] Fields = new string[] { "Fecha", "Serial Number", "Excepcion" };
        private Logger PHMetroLogger;
        private int failedTimes = 0;

        public PortavoDevice(string SerialNumber)
        {
            SN = SerialNumber;
            PH = -1;
            TemperaturaPhmetro = -1;
            Temperature = -1;
            PHMetroLogger = new Logger(@"C:\AINIA\Logs", "PHMetro_" + SN, Fields);
        }

        // Métodos vacíos para compatibilidad con código existente
        public async Task<int> Conectar()
        {
            // Ya no se conecta individualmente, se maneja por el cliente TCP
            return 1;
        }

        public async Task<bool> Desconectar()
        {
            // Ya no se desconecta individualmente, se maneja por el cliente TCP
            return true;
        }

        public void LogToDevice(string msg)
        {
            PHMetroLogger.AppendLineaRegistro(new string[] { DateTime.Now.ToString(), SN, msg });
        }

        public async Task<double> ReadSensorPH()
        {
            // Este método ya no lee directamente, los valores se actualizan desde el cliente TCP
            // Validamos si el valor es válido
            if (PH >= 0 && PH <= 14)
            {
                failedTimes = 0;
                FailingPortavo = false;
                ResetAllPortavo = false;
                return PH;
            }
            else
            {
                string errorMessage = "No se puede leer el PHmetro " + SN.ToString();
                PHMetroLogger.AppendLineaRegistro(new string[] { DateTime.Now.ToString(), SN, errorMessage });
                Console.WriteLine(errorMessage);
                if (failedTimes > 15)
                    FailingPortavo = true;
                failedTimes++;
                return -1;
            }
        }

        public async Task<double> ReadSensorTemperature()
        {
            // Este método ya no lee directamente, los valores se actualizan desde el cliente TCP
            if (TemperaturaPhmetro > 10 && TemperaturaPhmetro < 80)
            {
                return TemperaturaPhmetro;
            }
            else
            {
                Console.WriteLine("No se puede leer el Phmetro {0}", SN);
                return -1;
            }
        }

        public void Dispose()
        {
            // Ya no hay conexiones individuales que cerrar
        }
    }

    // Clase estática Portavo simplificada para compatibilidad
    public static class Portavo
    {
        public static async Task<bool> Init()
        {
            // Ya no se inicializa el webservice
            return true;
        }

        public static async Task<string[]> DetectSensors()
        {
            // Esta funcionalidad se maneja ahora por el cliente TCP
            return new string[0];
        }

        public static async Task<int> GetNumDevices()
        {
            // Esta funcionalidad se maneja ahora por el cliente TCP
            return 0;
        }
    }

    // Clase SensorResponse para compatibilidad
    public class SensorResponse
    {
        public byte StatusReading { get; set; }
        public double Value { get; set; }
    }
}
