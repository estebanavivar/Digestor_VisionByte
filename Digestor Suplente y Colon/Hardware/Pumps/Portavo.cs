using System;
using System.Text;
using System.Runtime.InteropServices;

namespace Digestor_Suplente_y_Colon
{
    public static class Portavo
    {
        private static byte handledevs = 0;
        private static byte[] sernoList = new byte[170];

        [DllImport("portavo.dll", EntryPoint = "PortavoInitDll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern void PortavoInitDll();
        [DllImport("portavo.dll", EntryPoint = "PortavoGetNumDevices", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern int PortavoGetNumDevices();
        [DllImport("portavo.dll", EntryPoint = "PortavoSetTimingParam", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern void PortavoSetTimingParam(ushort to, byte trial);
        [DllImport("portavo.dll", EntryPoint = "PortavoGetSernoList", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static unsafe extern byte PortavoGetSernoList(byte* aux);

        public static unsafe void Init()
        {
            PortavoInitDll();
            PortavoSetTimingParam(100, 1);
        }

        public static unsafe void DetectSensors()
        {
            string texto = "";
            fixed (byte* aux = &sernoList[0])
            {
                handledevs = PortavoGetSernoList(aux);
            }
            for (int i = 1; i <= handledevs / 17; i++)
            {
                texto += Encoding.UTF8.GetString(sernoList, (i - 1) * 17, 7) + "\n";
            }
        }

        public static unsafe int GetNumDevices()
        {
            return PortavoGetNumDevices();
        }
    }

    public class PortavoDevice
    {
        byte handledev = 0;
        byte statusReading = 0;
        byte[] reading = new byte[8];
        public string SN;
        public double PH;                                       //Último PH leido
        public double TemperaturaPhmetro;                       //Última Temperaturaleida 
        string[] Fields = new string[] { "Fecha", "Serial Number", "Excepcion" };
        Logger PHMetroLogger;

        byte sizeout = 0;
        
        [DllImport("portavo.dll", EntryPoint = "PortavoConnect", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static unsafe extern byte PortavoConnect(string str);
        [DllImport("portavo.dll", EntryPoint = "PortavoDisconnect", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static unsafe extern byte PortavoDisconnect(byte handledev);
        [DllImport("portavo.dll", EntryPoint = "PortavoReadWrite", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static unsafe extern byte PortavoReadWrite(byte handledev, byte slot, byte index, byte access, string dataIn, byte sizeIn, byte* dataOut, byte* sizeOut);

        public PortavoDevice(string SerialNumber)
        {
            SN = SerialNumber;
            PHMetroLogger = new Logger(@"C:\AINIA\Logs", "PHMetro_" + SN, Fields);
            Conectar();
        }

        public int Conectar()
        {
             handledev = PortavoConnect(SN + "          ");
        if (handledev < 101)
            return 1;
        else
            return 0;
        }

        public void Desconectar()
        {
            PortavoDisconnect(handledev);
        }

        public unsafe double ReadSensorPH()
        {

            fixed (byte* aux = &reading[0])
            {
                fixed (byte* aux2 = &sizeout)
                {
                    byte[] lectura = new byte[4];
                    statusReading = PortavoReadWrite(handledev, 4, 84, 0, "", 0, aux, aux2);
                    if (statusReading == 0)
                    {
                        lectura[0] = reading[0];
                        lectura[1] = reading[1];
                        lectura[2] = reading[2];
                        lectura[3] = reading[3];
                        PH = BitConverter.ToSingle(lectura, 0);
                        return PH;
                    }
                    else
                    {
                        try
                        {
                            Conectar();
                        }
                        catch (Exception ex)
                        {
                            PHMetroLogger.AppendLineaRegistro(new string[] { DateTime.Now.ToString(), SN, "Fallo al reconectar: " + ex.Message });
                        }
                        string errorMessage = "No se puede leer el PHmetro " + SN.ToString();
                        PHMetroLogger.AppendLineaRegistro(new string[] { DateTime.Now.ToString(), SN, errorMessage });
                        Console.WriteLine(errorMessage);
                        PH = -1;
                        return PH;
                    }
                }
            }            
        }

        public unsafe double ReadSensorTemperature()
        {

                fixed (byte* aux = &reading[0])
                {
                    fixed (byte* aux2 = &sizeout)
                    {
                        byte[] lectura = new byte[4];
                        if (statusReading == 0)
                        {
                            statusReading = PortavoReadWrite(handledev, 5, 60, 0, "", 0, aux, aux2);
                            lectura[0] = reading[0];
                            lectura[1] = reading[1];
                            lectura[2] = reading[2];
                            lectura[3] = reading[3];
                            TemperaturaPhmetro = BitConverter.ToSingle(lectura, 0);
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
                }
        }
        
        public void Restart()
        {
            Desconectar();
            Conectar();
        }

        // Metodo vacio de Dispose (se necesita?)
        public void Dispose()
        {

        }
    }
}
