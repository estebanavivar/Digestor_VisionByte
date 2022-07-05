using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Globalization;

namespace Digestor_Suplente_y_Colon
{
    public static class ClassConfig
    {

        public static string configIOFile;

        public static void loadConfig()
        {
            //minTemp = Convert.ToInt32(ConfigurationManager.AppSettings["minTemp"].ToString());

            configIOFile = ConfigurationManager.AppSettings["configIOFile"].ToString();
        }

        public static void saveConfig()
        {

            UpdateAppSettings("configIOFile", configIOFile);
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
