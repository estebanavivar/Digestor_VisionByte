using NationalInstruments.DAQmx;
using System;

namespace Digestor_Suplente_y_Colon
{
    public class NIAI : IDisposable
    {
        public string Name { get; set; }
        public bool Simulation { get; set; }
        public bool Status { get; set; }

        private Task AnalogIOTask { get; set; }
        private AnalogSingleChannelReader InputChannel { get; set; }

        private double M { get; set; }
        private double B { get; set; }

        public NIAI(string Nombre_, bool Simulacion_, int Device_, int ai_, bool Rse_Differential_)
        {
            M = 1;
            B = 0;

            Name = Nombre_;
            Simulation = Simulacion_;

            InitNIDAQ(Device_, ai_, Rse_Differential_);
        }

        public void InitNIDAQ(int Device, int ai, bool Rse_Diferential_)
        {
            string line = "Dev" + Device.ToString() + "/ai" + ai.ToString();

            if (Simulation == false)
            {
                if (Rse_Diferential_)
                {
                    AnalogIOTask = new Task();
                    AnalogIOTask.AIChannels.CreateVoltageChannel(line, Name, AITerminalConfiguration.Differential, 0, 6, AIVoltageUnits.Volts);
                    InputChannel = new AnalogSingleChannelReader(AnalogIOTask.Stream);
                }
                else
                {
                    AnalogIOTask = new Task();
                    AnalogIOTask.AIChannels.CreateVoltageChannel(line, Name, AITerminalConfiguration.Differential, 0, 6, AIVoltageUnits.Volts);
                    InputChannel = new AnalogSingleChannelReader(AnalogIOTask.Stream);
                }
                Console.WriteLine("{0} INICIALIZADO", Name);
            }
            else
            {
                Console.WriteLine("ESTAMOS EN MODO SIMULACIÓN");
            }
        }

        private double ReadAI_SingleSample()
        {
            try
            {
                double voltage = InputChannel.ReadSingleSample();
                Console.WriteLine("VOLTAJE={0}", voltage);
                return voltage;
            }
            catch (Exception e)
            {
                Console.WriteLine("{0}", e);
                return -1;
            }
        }

        public double ReadVoltage()
        {
            return ReadAI_SingleSample();
        }

        public double ReadSensor()
        {
            double datoSensor = M * ReadAI_SingleSample() + B;

            return (datoSensor);
        }

        public void Calibrate(double m, double b)
        {
            M = m;
            B = b;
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
