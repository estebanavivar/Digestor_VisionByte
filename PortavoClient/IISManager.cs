using Microsoft.Web.Administration;
using System;
using System.Diagnostics;
using System.ServiceProcess;
using System.Windows.Forms;

public class IISManager
{
    private const string ServiceName = "W3SVC"; // Nombre del servicio de IIS (World Wide Web Publishing Service)

    public void ReiniciarIIS()
    {
        try
        {
            using (ServerManager serverManager = new ServerManager())
            {
                // Detener el servicio de IIS
                var iisService = serverManager.ApplicationPools["DefaultAppPool"]; // Cambiar si es necesario el nombre del Application Pool
                iisService.Stop();

                // Esperar a que se detenga el servicio
                while (iisService.State != ObjectState.Stopped)
                {
                    System.Threading.Thread.Sleep(1000); // Esperar 1 segundo
                    //iisService.Refresh();
                }

                // Iniciar el servicio de IIS
                iisService.Start();

                MessageBox.Show("Servidor de IIS reiniciado correctamente.");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al reiniciar IIS: {ex.Message}");
        }
    }
}