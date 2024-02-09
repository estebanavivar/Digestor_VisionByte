using System;
using System.Threading;

namespace Digestor_Suplente_y_Colon
{
    public struct BombaVaciadoCalibracion
    {
        public string name;
        public double mrpm;
        public double nrpm;
        public double mcaudal;
        public double ncaudal;

        public BombaVaciadoCalibracion(string Name, double Mrpm, double Nrpm, double Mcaudal, double Ncaudal)
        {
            name = Name;
            mrpm = Mrpm;
            nrpm = Nrpm;
            mcaudal = Mcaudal;
            ncaudal = Ncaudal;
        }
    }

    public class BombaVaciado : NIAO
    {
        public PumpLocation Type { get; set; } = PumpLocation.Stomach;            //O Intestino. Cambiaran los parámetros m y n de las rectas de calibración
        public PumpMode Mode { get; set; }

        // Recta conversion de voltaje a rpm
        public double Mrpm { get; set; } = 1.008;
        public double Nrpm { get; set; } = -0.1208;
        // Recta conversion de rpm a caudal (cambio respecto original era voltaje a caudal)
        public double Mcaudal { get; set; } = 0.9626;
        public double Ncaudal { get; set; } = 0.0498;

        private double Voltage { get; set; }
        private double Rpm { get; set; }
        private double Caudal { get; set; }

        private Thread oThreadBombaVaciado { get; set; }
        private NIDO PumpMode { get; set; }           //1 auto 0 manual
        private NIDO PumpStatus { get; set; }            //1 start 0 stop  
        private NIDO TurnDirection { get; set; }          //1 clockwise 0 anticlockwise

        private int output_timing = 1;            //Duración activación salidas para threads de temporización

        public BombaVaciado(string Tipo_, string Nombre_, bool Simulacion_, int Device_, int ai_, NIDO Auto_Manual_, NIDO Start_Stop_, NIDO Sentido_Giro_)
            : base(Nombre_, Simulacion_, Device_, ai_)
        {
            Name = Nombre_;
            Simulation = Simulacion_;
            PumpMode = Auto_Manual_;
            PumpStatus = Start_Stop_;
            TurnDirection = Sentido_Giro_;
            Status = false;
            Mode = Digestor_Suplente_y_Colon.PumpMode.Manual;
        }

        public void SetVoltage(double voltaje_)
        {
            Status = true;
            Voltage = voltaje_;
            Rpm = Voltage * Mrpm + Nrpm;
            Caudal = Rpm * Mcaudal + Ncaudal;

            WriteAO(Voltage);
        }

        public double GetVoltage()
        {
            return Voltage;
        }

        public double GetRpm()
        {
            return Rpm;
        }

        public double GetCaudal()
        {
            return Caudal;
        }

        public void SetRPM(double rpm_)
        {
            Status = true;
            Rpm = rpm_;
            Voltage = (Rpm - Nrpm) / Mrpm;
            Caudal = Rpm * Mcaudal + Ncaudal;

            if (rpm_ <= 0)
            {
                Rpm = 0;
                Voltage = 0;
                Caudal = 0;

            }

            WriteAO(Voltage);
        }

        public void SetCaudal(double caudal_)
        {
            Status = true;
            Caudal = caudal_;
            Rpm = (Caudal - Ncaudal) / Mcaudal;
            Voltage = (Rpm - Nrpm) / Mrpm;

            if (caudal_ <= 0)
            {
                Rpm = 0;
                Voltage = 0;
                Caudal = 0;
            }

            WriteAO(Voltage);
        }

        public void Start()
        {
            Status = true;
            //Enciende bomba vaciado
            PumpStatus.SetDO(false);
        }

        public void Stop()
        {
            //Apaga bomba vaciado
            PumpStatus.SetDO(true);
            Status = false;
        }

        public void SetManualMode()
        {
            //Bomba en modo manual
            Mode = Digestor_Suplente_y_Colon.PumpMode.Manual;
            PumpMode.SetDO(false);
        }

        public void SetAutoMode()
        {
            //Bomba en modo automático
            Mode = Digestor_Suplente_y_Colon.PumpMode.Auto;
            PumpMode.SetDO(true);
        }

        public void SentidoClockWise()
        {
            TurnDirection.SetDO(true);
        }

        public void SentidoAntiClockWise()
        {
            TurnDirection.SetDO(false);
        }

        public void SetTimer(double time, bool fastMode)
        {
            output_timing = ToMilliseconds(time, fastMode);
            oThreadBombaVaciado = new Thread(new ThreadStart(this.ActivateTimer));
            oThreadBombaVaciado.Start();
        }

        public void StopTimer()
        {
            // Elimina el hilo de temporizción

            if (oThreadBombaVaciado != null)
            {
                oThreadBombaVaciado.Abort();
            }
            // Para la bomba
            Stop();

        }

        public void ActivateTimer()
        {
            try
            {
                //Enciende bomba vaciado
                Start();
                Console.WriteLine("{0} TEMPORIZANDO Temporizar2", Name);

                Status = true;
                Thread.Sleep(output_timing);
                //Apaga bomba vaciado
                Stop();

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
    }
}
