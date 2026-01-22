using System;
using System.Threading;
using System.Windows.Forms;
using System.Management;
using System.IO;
using Newtonsoft.Json;
using System.Security.Cryptography;



namespace Digestor_Suplente_y_Colon
{

    class MyData
    {
        public string SerialNumber { get; set; }
    }


    class Program
    {
        //Usamos este dll import
        [System.Runtime.InteropServices.DllImport("user32.dll")]

        //Declaramos funcion externa de la ventana de consola
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        //Definimos constantes para:
        private const int SW_MINIMIZE = 6;                                  //Minimizar consola
        private const int SW_MAXIMIZE = 3;                                  //Maximizar consola
        private const int SW_RESTORE = 9;                                   //Restaurar consola

        private const string encryptedFilePath = "./fsmr.dbgs";
        private const string decryptedFilePath = "./fsmr_d.dbgs";
        private const string key = "lAikd+adkERAS/PlTflk/lAVwe+awTRF"; // Clave de 32 caracteres para AES

        private static T DeserializeFromFile<T>(string filePath)
        {
            var jsonData = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<T>(jsonData);
        }

        static void deleteFile(string filePath)
        {
            try
            {
                // Verificar si el archivo existe antes de intentar borrarlo
                if (File.Exists(filePath))
                {
                    // Borrar el archivo
                    File.Delete(filePath);
                }
            }
            catch (Exception)
            {
            }
        }

        static void DecryptFile(string inputFile, string outputFile, string key)
        {
            using (Aes aesAlg = Aes.Create())
            {
                byte[] iv = new byte[16]; // Tamaño del IV para AES
                using (FileStream fsInput = new FileStream(inputFile, FileMode.Open))
                {
                    fsInput.Read(iv, 0, iv.Length); // Leer el IV del archivo cifrado
                    aesAlg.Key = Convert.FromBase64String(key);
                    aesAlg.IV = iv;

                    using (ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV))
                    using (CryptoStream cs = new CryptoStream(fsInput, decryptor, CryptoStreamMode.Read))
                    using (FileStream fsOutput = new FileStream(outputFile, FileMode.Create))
                    {
                        cs.CopyTo(fsOutput);
                    }
                }
            }
        }
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //Control de licencia
            //try
            //{
            //    DecryptFile(encryptedFilePath, decryptedFilePath, key);
            //    var loadedData = DeserializeFromFile<MyData>(decryptedFilePath);
            //    deleteFile(decryptedFilePath);

            //    ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");
            //    foreach (ManagementObject disk in searcher.Get())
            //    {
            //        string serialNumber = disk["SerialNumber"].ToString();
            //        if (!string.IsNullOrEmpty(serialNumber))
            //        {
            //            if (loadedData.SerialNumber != serialNumber)//if ("0025_38E8_21B1_33B2." == serialNumber)                        
            //            {
            //                MessageBox.Show("¡La configuración del equipo no está terminada!", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //                return;
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("¡La configuración del equipo no está terminada!", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}


            IntPtr winHandle = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;

            Thread.Sleep(1000);
            ShowWindow(winHandle, SW_MINIMIZE);                             //Minimiza consola

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmDigestoryColonNew());
        }
    }
}
