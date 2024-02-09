using NationalInstruments.DAQmx;
using System;
using System.Threading;

namespace Digestor_Suplente_y_Colon
{
    public class NIDO : IDisposable
    {
        public string Name { get; set; }
        public bool Simulation { get; set; }
        public bool Status { get; set; }

        private Task DigitalIOTask { get; set; }
        private DigitalSingleChannelWriter OutputChannel { get; set; }

        private int output_timing = 1;
        private string lines;
        Thread oThread;

        int delay_acceso_tarjeta;

        public NIDO(string name, bool simulation, int device, int port, int line)
        {
            Name = name;
            Simulation = simulation;
            Status = false;

            InitNIDAQ(device, port, line);
        }

        public void InitNIDAQ(int Device, int Port, int line)
        {
            delay_acceso_tarjeta = 20;
            lines = "Dev" + Device.ToString() + "/port" + Port.ToString() + "/line" + line.ToString();

            if (Simulation == false)
            {
                DigitalIOTask = new Task();
                DigitalIOTask.DOChannels.CreateChannel(lines, Name, ChannelLineGrouping.OneChannelForEachLine);
                OutputChannel = new DigitalSingleChannelWriter(DigitalIOTask.Stream);
                Console.WriteLine("{0} INICIALIZADO", Name);
            }
            else
            {
                Console.WriteLine("ESTAMOS EN MODO SIMULACIÓN");
            }
        }
        
        public void SetDO(bool estadoDO)
        {
            try
            {
                if (OutputChannel != null)
                {
                    OutputChannel.WriteSingleSampleSingleLine(true, estadoDO);
                    Thread.Sleep(delay_acceso_tarjeta);

                    Status = estadoDO;
                }
            }
            catch
            {
                Console.WriteLine("Problemas SetDo");
            }

        }

        public bool GetDO()
        {
            return Status;
        }

        public void SetTimer(double time, bool fastMode)
        {
            output_timing = ToMilliseconds(time, fastMode);
            oThread = new Thread(new ThreadStart(ActivateTimer));
            oThread.Start();
        }

        public void StopTimer()
        {
            if (oThread != null)
            {
                oThread.Abort();
            }
        }

        private void ActivateTimer()
        {
            try
            {
                DigitalIOTask = new Task();
                DigitalIOTask.DOChannels.CreateChannel(lines, Name, ChannelLineGrouping.OneChannelForEachLine);
                OutputChannel = new DigitalSingleChannelWriter(DigitalIOTask.Stream);
                Console.WriteLine("{0} TEMPORIZANDO Temporizar2", Name);

                OutputChannel.WriteSingleSampleSingleLine(true, true);

                Status = true;
                Thread.Sleep(output_timing);
                OutputChannel.WriteSingleSampleSingleLine(true, false);
                Status = false;

                Console.WriteLine("{0} FIN TEMPORIZACION", Name);
            }
            catch
            {
                Console.WriteLine("PROBLEMAS TEMPORIZAR {0}", this.Name);
            }
        }

        private int ToMilliseconds(double timer, bool fastMode)
        {
            timer *= fastMode ? 1000 : 1000 * 60;
            return Convert.ToInt32(timer);
        }

        public void Dispose()
        {
            DigitalIOTask?.Dispose();
            //Importante para que no se quede bloqueado el programa en las
            //temporizaciones cuando salimos del soft principal de golpe
            oThread?.Abort();
        }
    }
}
