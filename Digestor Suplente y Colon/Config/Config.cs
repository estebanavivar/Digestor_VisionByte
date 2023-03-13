using System.Linq;
using System.Configuration;

namespace Digestor_Suplente_y_Colon
{
    public static class Config
    {
        public static string configIOFile;

        public static void LoadConfig()
        {
            configIOFile = ConfigurationManager.AppSettings["configIOFile"].ToString();
        }

        public static void SaveConfig()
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
