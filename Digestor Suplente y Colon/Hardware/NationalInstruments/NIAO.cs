using NationalInstruments.DAQmx;
using System;

namespace Digestor_Suplente_y_Colon
{
    public class NIAO : IDisposable
    {
        public string Name { get; set; }
        public bool Simulation { get; set; }
        public bool Status { get; set; }

        private Task AnalogIOTask { get; set; }
        private AnalogSingleChannelWriter OutputChannel { get; set; }

        public NIAO(string Nombre_, bool Simumlacion_, int Device_, int ai_)
        {
            Name = Nombre_;
            Simulation = Simumlacion_;

            InitNIDAQ(Device_, ai_);
        }

        public void InitNIDAQ(int Device, int ao)
        {
            string line = "Dev" + Device.ToString() + "/ao" + ao.ToString();

            if (Simulation == false)
            {
                AnalogIOTask = new Task();

                AnalogIOTask.AOChannels.CreateVoltageChannel(line, Name, 0, 10, AOVoltageUnits.Volts);

                OutputChannel = new AnalogSingleChannelWriter(AnalogIOTask.Stream);

                Console.WriteLine("{0} INICIALIZADO", Name);
            }
            else
            {
                Console.WriteLine("ESTAMOS EN MODO SIMULACIÓN");
            }
        }

        public double WriteAO(double Voltaje_)
        {
            OutputChannel.WriteSingleSample(true, Voltaje_);
            return Voltaje_;
        }

        public void Dispose()
        {
            if (AnalogIOTask != null)
            {
                AnalogIOTask.Dispose();
            }
        }
    }
}
