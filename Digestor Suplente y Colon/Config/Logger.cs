using System;
using System.IO;

namespace Digestor_Suplente_y_Colon
{
    class Logger
    {
        readonly string[] Cabecera;
        readonly string FileName;
        readonly string path;

        string[] Fields;

        public Logger(string path_, string FileName_, string[] Fields_)
        {

            Fields = Fields_;

            string Fecha_txt = "_" + DateTime.Now.ToShortDateString().Replace("/", "") + "_" + DateTime.Now.ToLongTimeString().Replace(":", "") + ".txt";

            path = path_ + "\\";

            FileName = FileName_ + Fecha_txt;


            Cabecera = new string[Fields.Length];


            for (int i = 0; i < Fields.Length; i++)
            {
                Cabecera[i] = Fields[i];
            }

            CreateFile();

        }

        public void CreateFile()
        {
            Directory.CreateDirectory(path);
            StreamWriter writer = File.CreateText(path + FileName);


            for (int i = 0; i < Fields.Length; i++)
            {
                writer.Write(Cabecera[i] + "\t");
                //w.Write(Cabecera[i] + "\t");
            }

            writer.WriteLine();

            writer.Close();
        }

        public void AppendLineaRegistro(string[] Registro)
        {
            try
            {
                StreamWriter writer = File.AppendText(path + FileName);

                for (int i = 0; i < Fields.Length; i++)
                {
                    writer.Write(Registro[i] + "\t");
                    //w.Write(Registro[i] + "\t");
                }
                writer.WriteLine();

                writer.Close();

                //writer.WriteLine("{0}" + "\t" + "{1}" + "\t" + "{2}" + "\t" + "{3}" + "\t" + "{4}" + "\t" + "{5}" + "\t" + "{6}" + "\t" + "{7}" + "\t", Tanque.Temperatura, Tanque.EstadoAspa, Convert.ToByte(Tanque.TermicoAspaESTADO), Convert.ToByte(Tanque.PIDON), Tanque.EstadoEV, DateTime.Now.ToLongTimeString(), BombaVaciadoH1H4.Estado, BombaVaciadoH5H6.Estado);
                //writer.Close();
            }
            catch
            {
                Console.WriteLine("Error");
            }
        }

        private static readonly object lockObject = new object();
        private static string errorLogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
        private static string errorLogFileName = "ErrorLog_" + DateTime.Now.ToString("yyyyMMdd") + ".txt";

        public static void LogError(string message)
        {
            try
            {
                lock (lockObject)
                {
                    Directory.CreateDirectory(errorLogPath);
                    string fullPath = Path.Combine(errorLogPath, errorLogFileName);

                    string logEntry = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " - ERROR: " + message;

                    File.AppendAllText(fullPath, logEntry + Environment.NewLine);
                    Console.WriteLine(logEntry);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error escribiendo al log de errores: " + ex.Message);
            }
        }

        public static void LogInfo(string message)
        {
            try
            {
                lock (lockObject)
                {
                    Directory.CreateDirectory(errorLogPath);
                    string fullPath = Path.Combine(errorLogPath, errorLogFileName);

                    string logEntry = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " - INFO: " + message;

                    File.AppendAllText(fullPath, logEntry + Environment.NewLine);
                    Console.WriteLine(logEntry);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error escribiendo al log: " + ex.Message);
            }
        }
    }
}
