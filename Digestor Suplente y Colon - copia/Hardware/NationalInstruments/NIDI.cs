using NationalInstruments.DAQmx;
using System;

namespace Digestor_Suplente_y_Colon
{
    public class NIDI : IDisposable
    {
        public string Name { get; set; }
        public bool Simulation { get; set; }
        public bool Status { get; set; }

        private Task DigitalIOTask { get; set; }
        private DigitalSingleChannelReader InputChannel { get; set; }

        public NIDI(string Nombre_, bool Simulacion_, int Device_, int Port_, int Line_)
        {
            Name = Nombre_;
            Simulation = Simulacion_;
            Status = false;

            InitNIDAQ(Device_, Port_, Line_);
        }

        public void InitNIDAQ(int Device, int Port, int line)
        {
            string lines = "Dev" + Device.ToString() + "/port" + Port.ToString() + "/line" + line.ToString();

            if (Simulation == false)
            {
                DigitalIOTask = new Task();
                DigitalIOTask.DIChannels.CreateChannel(lines, Name, ChannelLineGrouping.OneChannelForEachLine);
                InputChannel = new DigitalSingleChannelReader(DigitalIOTask.Stream);
                Console.WriteLine("{0} INICIALIZADO", Name);
            }
            else
            {
                Console.WriteLine("ESTAMOS EN MODO SIMULACIÓN");
            }
        }

        public bool ReadDI()
        {
            if (Simulation == false)
            {
                Status = InputChannel.ReadSingleSampleSingleLine();
                return Status;
            }
            else
            {
                return Status;
            }
        }

        public bool GetDI()
        {
            return Status;
        }

        public void Dispose()
        {
            if (DigitalIOTask != null)
            {
                DigitalIOTask.Dispose();
            }
        }
    }
}
