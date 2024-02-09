using System.Linq;
using System.Configuration;
using System.Collections.Generic;
using System;
using System.Reflection;

namespace Digestor_Suplente_y_Colon
{
    public static class Config
    {
        public static string configIOFile;

        public struct Devices
        {
            public const string BombaCultivo = "Bomba cultivo";
            public const string BombaHClEstomago = "Bomba HCl estómago";
            public const string BombaTrasvaseE_I = "Bomba trasvase E-I";
            public const string BombaNaOHIntestino = "Bomba NaOH I.";
            public const string BombaPancreatinaIntestino = "Bomba pancreatina I.";
            public const string BombaPepsina = "Bomba pepsina";
            public const string BombaEntrada = "Bomba entrada";
            public const string Bomba0_1 = "Bomba 0-1";
            public const string Bomba1_2 = "Bomba 1-2";
            public const string BombaSalida = "Bomba salida";
            public const string BombaPH0 = "Bomba PH0";
            public const string BombaPH1 = "Bomba PH1";
            public const string BombaPH2 = "Bomba PH2";
#if FULL_INST
            public const string BombaLipasa = "Bomba lipasa";
            public const string BombaExtractoBiliar4 = "Bomba extracto biliar 4";
            public const string BombaExtractoBiliar2 = "Bomba extracto biliar 2";
#endif
            public const string BombaVaciadoEstomago = "Bomba vaciado E.";
            public const string BombaVaciadoIntestino = "Bomba vaciado I.";
            public const string MiControlPHEstomago = "Control PH E.";
            public const string MiControlPHIntestino = "Control PH I.";
            public const string MiControlPH0 = "Control PH0";
            public const string MiControlPH1 = "Control PH1";
            public const string MiControlPH2 = "Control PH2";
            public const string MiControlNivel0 = "Control nivel 0";
            public const string MiControlNivel1 = "Control nivel 1";
            public const string MiControlNivel2 = "Control nivel 2";
            public const string RESTART = "Reiniciar";
            public const string STOP_ESTOMAGO = "Parada Estómago";
            public const string STOP_INTESTINO = "Parada Intestino";
            public const string STOP_COLON = "Parada colon";
            public const string STOP_SISTEMA = "Parada del sistema";


        }
        

        public struct DevicesActions
        {
            public const string Vaciado_Estomago_Auto_Manual = "Vaciado estomago Auto-Manual";
            public const string Vaciado_Estomago_Stop_Start = "Vaciado estomago Stop-Start";
            public const string Vaciado_Estomago_Sentido_Giro = "Vaciado estomago Sentido-Giro";
            public const string Vaciado_Intestino_Auto_Manual = "Vaciado intestino Auto-Manual";
            public const string Vaciado_Intestino_Stop_Start = "Vaciado intestino Stop-Start";
            public const string Vaciado_Intestino_Sentido_Giro = "Vaciado intestino Sentido-Giro";
        }

        public struct Actions
        {
            public const string Start = "Iniciar";
            public const string Stop = "Parar";
            public const string Set = "Ajustar";
            public const string SetCaudal = "Ajustar caudal";
            public const string Timer = "Temporizar";
            public const string StopIntestine = "Parada Intestino";
            public const string StopStomach = "Parada Estómago";
            public const string StopColon = "Parada colon";
            public const string StopSystem = "Parada del sistema";
            public const string Restart = "Reiniciar";
        }

        public static void LoadConfig()
        {
            configIOFile = ConfigurationManager.AppSettings["configIOFile"].ToString();
        }

        public static void SaveConfig()
        {

            UpdateAppSettings("configIOFile", configIOFile);
        }

        public static object[] ConvertStructToObjects<T>(T myStruct) where T : struct
        {
            FieldInfo[] fields = typeof(T).GetFields();
            object[] objects = new object[fields.Length];

            for (int i = 0; i < fields.Length; i++)
            {
                string value = fields[i].GetValue(myStruct)?.ToString() ?? "null";
                objects[i] = value;
            }

            return objects;
        }
              

        public static void UpdateAppSettings(string theKey, string theValue)
        {
            Configuration configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            if (ConfigurationManager.AppSettings.AllKeys.Contains(theKey))
                configuration.AppSettings.Settings[theKey].Value = theValue;
            configuration.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }
    }
}
