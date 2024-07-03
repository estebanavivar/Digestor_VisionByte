using System;
using System.Text;
using System.Runtime.InteropServices;

namespace PortavoWS
{
    public static class Portavo
    {
       
        [DllImport("portavo.dll", EntryPoint = "PortavoInitDll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        private static extern void PortavoInitDll();
        
        [DllImport("portavo.dll", EntryPoint = "PortavoGetNumDevices", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        private static extern int PortavoGetNumDevices();
        
        [DllImport("portavo.dll", EntryPoint = "PortavoSetTimingParam", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        private static extern void PortavoSetTimingParam(ushort to, byte trial);
        
        [DllImport("portavo.dll", EntryPoint = "PortavoGetSernoList", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        private static unsafe extern byte PortavoGetSernoList(byte* aux);
        
        [DllImport("portavo.dll", EntryPoint = "PortavoConnect", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static unsafe extern byte PortavoConnect(string str);
        
        [DllImport("portavo.dll", EntryPoint = "PortavoDisconnect", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static unsafe extern byte PortavoDisconnect(byte handledev);
        
        [DllImport("portavo.dll", EntryPoint = "PortavoReadWrite", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static unsafe extern byte PortavoReadWrite(byte handledev, byte slot, byte index, byte access, string dataIn, byte sizeIn, byte* dataOut, byte* sizeOut);

        public static unsafe void Init(ushort to, byte trial)
        {
            PortavoInitDll();
            PortavoSetTimingParam(to, trial);
        }

        public static unsafe byte DetectSensors()
        {
            byte handledevs = 0;
            byte[] sernoList = new byte[85];
            fixed (byte* aux = &sernoList[0])
            {
                handledevs = PortavoGetSernoList(aux);
            }
            return handledevs;
        }

        public static unsafe string[] DetectSensors1()
        {
            byte handledevs = 0;
            byte[] sernoList = new byte[85];
            string texto = "";
            fixed (byte* aux = &sernoList[0])
            {
                handledevs = PortavoGetSernoList(aux);
            }
            for (int i = 1; i <= handledevs / 17; i++)
            {
                texto += Encoding.UTF8.GetString(sernoList, (i - 1) * 17, 7);
                if (i <= handledevs / 17 - 1)
                    texto += "\n";
            }
            return texto.Split('\n');
        }


        public static unsafe int GetNumDevices()
        {
            return PortavoGetNumDevices();
        }

        public static unsafe byte Connect(string serialNumber)
        {
            var handledev = PortavoConnect(serialNumber + "          ");
            return handledev;
        }

        public static unsafe byte Disconnect(byte handledev)
        {
            var resp = PortavoDisconnect(handledev);
            return resp;
        }

        public static unsafe SensorResponse ReadSensorPH(byte handledev)
        {
            SensorResponse sensorResponse = new SensorResponse();
            byte[] reading = new byte[8];
            byte sizeout = 0;

            fixed (byte* aux = &reading[0])
            {
                byte[] lectura = new byte[4];
                sensorResponse.StatusReading = PortavoReadWrite(handledev, 4, 84, 0, "", 0, aux, &sizeout);
                if (sensorResponse.StatusReading == 0)
                {
                    lectura[0] = reading[0];
                    lectura[1] = reading[1];
                    lectura[2] = reading[2];
                    lectura[3] = reading[3];
                    var PH = BitConverter.ToSingle(lectura, 0);
                    sensorResponse.Value = PH;
                }
                else
                {
                    sensorResponse.Value = -1;
                }
            }
            return sensorResponse;
        }

        public static unsafe SensorResponse ReadSensorTemperature(byte handledev)
        {
            SensorResponse sensorResponse = new SensorResponse();
            byte[] reading = new byte[8];
            byte sizeout = 0;

            fixed (byte* aux = &reading[0])
            {
                byte[] lectura = new byte[4];
                sensorResponse.StatusReading = PortavoReadWrite(handledev, 5, 60, 0, "", 0, aux, &sizeout);
                if (sensorResponse.StatusReading == 0)
                {
                    lectura[0] = reading[0];
                    lectura[1] = reading[1];
                    lectura[2] = reading[2];
                    lectura[3] = reading[3];
                    var TemperaturaPhmetro = BitConverter.ToSingle(lectura, 0);
                    sensorResponse.Value = TemperaturaPhmetro;
                }
                else
                {
                    sensorResponse.Value = -1;
                }
            }
            return sensorResponse;
        }
    }

    public class SensorResponse
    {
        public byte StatusReading { get; set; }
        public double Value { get; set; }
    }
}
