using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using NationalInstruments;
using NationalInstruments.DAQmx;
using System.Timers;
using System.Threading;


namespace Digestor_Suplente_y_Colon
{
    public class NIDO : IDisposable
    {

        #region FIELDS AND VARIABLES

        public int output_timing_ms = 1;                        //Duración activación salidas para threads de temporización
        public string lines;                                    //sttring de selección de linea y puerto de NI
        public String Nombre;                                   //Nombre de la Digital Output
        
        Boolean Simulacion;                                     //true=>simulamos false=>proceso real
        public Boolean Estado;                                  //true=> DO=1 false=> DO=0
		
        
       
        public Boolean temporizando;                            //true=> temporizando false=> no temporizando
       
      
        private Task TareaSalidaDigital;                        //Tarea Gestión Salidas digitales básico
        private DigitalSingleChannelWriter ChannelValvula;      //Canal Salida Digital básico

        Thread oThreadNIDO;                                     //Thread de activación con retardo y timing
        Thread Retardo;                                         //Thread para activar NIDO con retardo

        int delay_acceso_tarjeta;                               //Variable de delay para asegurarse que la tarjeta está libre

        #endregion

        #region CONSTRUCTOR

        public NIDO(string Nombre_, Boolean Simulacion_, int Device_, int Port_, int Line_)
        {
            Nombre = Nombre_;
            Simulacion = Simulacion_;
            Estado = false;
            temporizando = false;

            InitNIDAQ(Device_, Port_, Line_);
        }

        #endregion

        #region METHODS

        //Init DO
        public void InitNIDAQ(int Device, int Port, int line)
        {
            delay_acceso_tarjeta = 20;
            lines = "Dev" + Device.ToString() + "/port" + Port.ToString() + "/line" + line.ToString();

            if (Simulacion == false)
            {
                TareaSalidaDigital = new Task();
                TareaSalidaDigital.DOChannels.CreateChannel(lines, Nombre, ChannelLineGrouping.OneChannelForEachLine);
                ChannelValvula = new DigitalSingleChannelWriter(TareaSalidaDigital.Stream);
                Console.WriteLine("{0} INICIALIZADO", Nombre);
            }
            else
            {
                Console.WriteLine("ESTAMOS EN MODO SIMULACIÓN");
            }

        }
        //Set DO state true o false
        public void SetDO(Boolean estadoDO)
        {            
            try
            {
                ChannelValvula.WriteSingleSampleSingleLine(true, estadoDO);
                Thread.Sleep(delay_acceso_tarjeta);
                
                Estado = estadoDO;
            }
            catch
            {
                Console.WriteLine("Problemas SetDo");
            }

        }
        //Get DO state true or false
        public Boolean GetDO()
        {
            return Estado;
        }

        public void Temporizar(int Temporizacion_ms_)
        {
            output_timing_ms = Temporizacion_ms_;
            oThreadNIDO = new Thread(new ThreadStart(this.Activacion_Temporizar));
            oThreadNIDO.Start();
        }

        public void StopTemporizar()
        {

            //Elimina el hilo de temporizción

            if (oThreadNIDO != null)
            {
                oThreadNIDO.Abort();
            }

        }


        public void StartRetardoms(int tiempo,Boolean estaDO)
        {
        	Retardo = new Thread(delegate(){
			                     this.SetD0Retardoms(tiempo,estaDO);
			                            });
        	Retardo.Start();
        }
		
        public void SetD0Retardoms(int tiempo,Boolean estaDO)
        {
        	Thread.Sleep(tiempo);
        	this.SetDO(estaDO);
            Estado = estaDO;
        }
        #endregion

        #region EVENTS

        public void Activacion_Temporizar()
        {
            try
            {

                TareaSalidaDigital = new Task();
                TareaSalidaDigital.DOChannels.CreateChannel(lines, Nombre, ChannelLineGrouping.OneChannelForEachLine);
                ChannelValvula = new DigitalSingleChannelWriter(TareaSalidaDigital.Stream);
                Console.WriteLine("{0} TEMPORIZANDO Temporizar2", Nombre);

                // ChannelValvula.WriteSingleSamplePort(true, 1);
                ChannelValvula.WriteSingleSampleSingleLine(true, true);

                Estado = true;
                Thread.Sleep(output_timing_ms);
                //ChannelValvula.WriteSingleSamplePort(true, 0);
                ChannelValvula.WriteSingleSampleSingleLine(true, false);
                Estado = false;

                Console.WriteLine("{0} FIN TEMPORIZACION", Nombre);
            }
            catch
            {
                Console.WriteLine("PROBLEMAS TEMPORIZAR {0}", this.Nombre);
            }

        }

        #endregion

        #region IDisposable Members

        //Dispose de la DO
        public void Dispose()
        {
            if (TareaSalidaDigital != null)
            {
                TareaSalidaDigital.Dispose();
            }

            if (oThreadNIDO != null)
            {   //Importante para que no se quede bloqueado el programa en las
                //temporizaciones cuando salimos del soft principal de golpe
                oThreadNIDO.Abort();
            }
        }

        #endregion

        #region IDisposable Members

        void IDisposable.Dispose()
        {
            throw new NotImplementedException();
        }

        #endregion
    }

    public class NIDI : IDisposable
    {

        #region FIELDS AND VARIABLES

        public String Nombre;                                          //Nombre de la válvula
        Boolean Simulacion;                                     //true=>simulamos false=>proceso real
        public Boolean Estado;                                         //true=> abierta false=> cerrada

        int Device;                                             //NiDAQ device
        int Port;                                               //NiDAQ Port
        int Line;                                               //NiDAQ Line

        private Task TareaEntradaDigital;                      //Tarea Gestión Entradas digitales
        private DigitalSingleChannelReader ChannelEntrada;     //Canal Entrada Digital

        public bool antes;                                     //Estado DI antes del T
        public bool despues;                                   //Estado DI después del T
        public int Tpolling=100;                               //Periodo del polling


        Thread oThread;

        public delegate void ProcesadoInterrupcion0(object sender, EventArgs e);             //Delegate PRocesado
        public event ProcesadoInterrupcion0 DisparoRising;

        public delegate void ProcesadoInterrupcion1(object sender, EventArgs e);             //Delegate PRocesado
        public event ProcesadoInterrupcion1 DisparoFalling;



        #endregion

        #region CONSTRUCTOR

        public NIDI(string Nombre_, Boolean Simulacion_, int Device_, int Port_, int Line_)
        {
            Nombre = Nombre_;
            Simulacion = Simulacion_;
            Estado = false;

            InitNIDAQ(Device_, Port_, Line_);
        }

        #endregion

        #region METHODS

        public void InitNIDAQ(int Device, int Port, int line)
         {
             string lines = "Dev" + Device.ToString() + "/port" + Port.ToString() + "/line" + line.ToString();

             if (Simulacion == false)
             {
                 TareaEntradaDigital = new Task();
                 TareaEntradaDigital.DIChannels.CreateChannel(lines, Nombre, ChannelLineGrouping.OneChannelForEachLine);
                 ChannelEntrada= new DigitalSingleChannelReader(TareaEntradaDigital.Stream);
                 Console.WriteLine("{0} INICIALIZADO", Nombre);
             }

             else
             {
                 Console.WriteLine("ESTAMOS EN MODO SIMULACIÓN");
             }

         }
        
        public bool ReadDI()
        {
            if (Simulacion == false)
            {
                Estado = ChannelEntrada.ReadSingleSampleSingleLine();
                return Estado;
            }
            else
            {
                return Estado;
            }
            
        }

        public bool GetDI()
        {
            return Estado;
        }

        public void CheckInput()
        {
            while (true)
            {
                //Leemos DI antes del Tpolling
                antes = ReadDI();
                //Esperamos Tpolling ms
                Thread.Sleep(Tpolling);
                //Leemos DI después del Tpolling
                despues = ReadDI();

                if ((antes == false) && (despues == true))
                {
                    Console.WriteLine("SALTA EVENTO RISING 0=>1");
                    DisparoRising(null, null);

                }

            }
        }

        public void PollingThreadStart()
        {
            oThread = new Thread(new ThreadStart(this.CheckInput));
            oThread.Start();

        }

        public void PollingAbort()
        {
            oThread.Abort();
        }

        #endregion

        #region EVENTS

        #endregion

        #region IDisposable Members

        //Dispose de la DI
        public void Dispose()
        {
            if (TareaEntradaDigital != null)
            {
                TareaEntradaDigital.Dispose();
            }
        }

        #endregion
    }

    public class NIAO : IDisposable
    {
        #region FIELDS AND VARIABLES

        public String Nombre;                                                   //Nombre de la Digital Output
        public Boolean Simulacion;                                              //true=>simulamos false=>proceso real
        public Boolean Estado;                                                  //true=> DO=1 false=> DO=0

        //Declaración variables Gestión NIDAQmx
        private Task TareaSalidaAnalogica;                               //Tarea Gestión Entradas analógicas
        private AnalogSingleChannelWriter ChannelSalidaAnalogica;       //Canal Salida Digital


        #endregion

        #region CONSTRUCTOR

        public NIAO(string Nombre_, Boolean Simumlacion_, int Device_, int ai_)
        {
            Nombre = Nombre_;
            Simulacion = Simumlacion_;

            InitNIDAQ(Device_, ai_);
        }

        #endregion

        #region METHODS

        public void InitNIDAQ(int Device, int ao)//"Dev1/ao0"
        {
            string line = "Dev" + Device.ToString() + "/ao" + ao.ToString();

            if (Simulacion == false)
            {
                TareaSalidaAnalogica = new Task();

                TareaSalidaAnalogica.AOChannels.CreateVoltageChannel(line, Nombre, 0, 10, AOVoltageUnits.Volts);

                ChannelSalidaAnalogica = new AnalogSingleChannelWriter(TareaSalidaAnalogica.Stream);

                Console.WriteLine("{0} INICIALIZADO", Nombre);
            }

            else
            {
                Console.WriteLine("ESTAMOS EN MODO SIMULACIÓN");
            }

        }

        public double WriteAO(double Voltaje_)
        {
            ChannelSalidaAnalogica.WriteSingleSample(true, Voltaje_);
            return Voltaje_;
        }

        #endregion

        #region EVENTS

        #endregion

        #region IDisposable Members

        public void Dispose()
        {
            if (TareaSalidaAnalogica != null)
            {
                TareaSalidaAnalogica.Dispose();
            }
        }

        #endregion


    }

    public class NIAI : IDisposable
    {
        #region FIELDS AND VARIABLES

        String Nombre;                                                   //Nombre de la Digital Output
        Boolean Simulacion;                                              //true=>simulamos false=>proceso real
        Boolean Estado;                                                  //true=> DO=1 false=> DO=0
        double A;                                                        //Parámetro calibración sensor A
        double B;                                                        //Parámetro calibración sensor B

        public double Voltaje;                                                  //Último votaje leido hasta el momento
        public double DatoSensor;                                               //Último dato del sensor leido hasta le momento
        //DatoSensor=A*Voltaje+B;

        //Declaración variables Gestión NIDAQmx
        private Task TareaEntradaAnalogica;                               //Tarea Gestión Entradas analógicas
        private AnalogSingleChannelReader ChannelEntradaAnalogica;       //Canal Salida Digital

        #endregion

        #region CONSTRUCTOR

        public NIAI(string Nombre_, Boolean Simulacion_, int Device_, int ai_,bool Rse_Differential_)
        {
            A = 1;                  //Debemos calibrar sensor para obtener información útil y NO voltaje
            B = 0;

            Nombre = Nombre_;
            Simulacion = Simulacion_;

            InitNIDAQ(Device_, ai_,Rse_Differential_);
        }

        #endregion

        #region METHODS

        public void InitNIDAQ(int Device, int ai, bool Rse_Diferential_)//"Dev1/ai"
        {
            string line = "Dev" + Device.ToString() + "/ai" + ai.ToString();

            if (Simulacion == false)
            {

                if (Rse_Diferential_)
                {

                    TareaEntradaAnalogica = new Task();
                    TareaEntradaAnalogica.AIChannels.CreateVoltageChannel(line, Nombre, AITerminalConfiguration.Differential, 0, 6, AIVoltageUnits.Volts);
                    ChannelEntradaAnalogica = new AnalogSingleChannelReader(TareaEntradaAnalogica.Stream);
                }

                else
                {
                    TareaEntradaAnalogica = new Task();
                    TareaEntradaAnalogica.AIChannels.CreateVoltageChannel(line, Nombre, AITerminalConfiguration.Differential, 0, 6, AIVoltageUnits.Volts);
                    ChannelEntradaAnalogica = new AnalogSingleChannelReader(TareaEntradaAnalogica.Stream);

                }

                Console.WriteLine("{0} INICIALIZADO", Nombre);
            }

            else
            {
                Console.WriteLine("ESTAMOS EN MODO SIMULACIÓN");
            }

        }

        public double ReadAI_SingleSample()
        {
            try
            {
                Voltaje = ChannelEntradaAnalogica.ReadSingleSample();
                Console.WriteLine("VOLTAJE={0}", Voltaje);
                return Voltaje;
            }
            catch (Exception e)
            {
                Console.WriteLine("{0}",e);
                return Voltaje;
            }
        }

        public double ReadSensor()
        {
            DatoSensor=A * ReadAI_SingleSample() + B;

            return (DatoSensor);
        }

        public void CalibrarAI(double A_, double B_)
        {
            //y = A * x + B;
            A = A_;
            B = B_;

        }

        #endregion

        #region EVENTS

        #endregion

        #region IDisposable Members

        public void Dispose()
        {
            if (TareaEntradaAnalogica != null)
            {
                TareaEntradaAnalogica.Dispose();
            }
        }

        #endregion
    }

    public class NIDOArray : IDisposable
    {
        //esta clase activa/desactiva NIDOs en array en lugar de individualmente

        #region FIELDS

        public String Nombre;                       //Nombre del array Digital Output
        public int Device;                          //NI DEvice
        public int Port;                            //NI port
        public bool Estado;                         //true=>encendido false==> apagado
        public string Device_Port;                  //Devi/portj
        public int output_delay_ms=1;               //Delay activación salidas
        public int output_timing_ms=1;              //Duración activación salidas
        public int portValue;                       //Estado de las salidas en integer
        public Task digitalWriteTask;               //Tarea de Escritura outputs
        public Task digitalReadTask;				//Tarea de Lectura outputs
        public DigitalSingleChannelWriter writer;   //Writer de outputs
        public DigitalSingleChannelReader reader;	//Reader de outputs	
        Thread oThreadNIDOArray;                    //Thred de activación con retardo y timing
        #endregion
        
        #region CONSTRUCTOR

        public NIDOArray(string Nombre_,int Device_, int Port_)
        {
            Nombre = Nombre_;
            Device = Device_;
            Port = Port_;
            Device_Port = "Dev" + Device_.ToString() + "/port" + Port.ToString();
    
        }

        #endregion

        #region METHODS       
		
        public int GetNIDOArray()
        {
        	digitalReadTask = new Task();
            digitalReadTask.DOChannels.CreateChannel(Device_Port, Nombre, ChannelLineGrouping.OneChannelForAllLines);
            reader = new DigitalSingleChannelReader(digitalReadTask.Stream);
          	return ((int)reader.ReadSingleSamplePortUInt32());
          
        }
        
        public void SetNIDOArray(int portValue_)
        {
            portValue = portValue_;
            digitalWriteTask = new Task();
            digitalWriteTask.DOChannels.CreateChannel(Device_Port, Nombre, ChannelLineGrouping.OneChannelForAllLines);
            writer = new DigitalSingleChannelWriter(digitalWriteTask.Stream);
            writer.WriteSingleSamplePort(true, portValue);

        }

        public void SetNIDOArray_delays_timing(int portValue_, int output_delay_ms_, int output_timing_ms_)
        {
            output_delay_ms= output_delay_ms_;
            output_timing_ms = output_timing_ms_;
            portValue = portValue_;
            Console.WriteLine("Entro {0}",output_timing_ms);
            Console.WriteLine("Delay {0}",output_delay_ms);
			
            oThreadNIDOArray = new Thread(new ThreadStart(this.Activacion_con_delay_y_timing));
           
            oThreadNIDOArray.Start();
        }

        public void Activacion_con_delay_y_timing()
        {
            digitalWriteTask = new Task();
            digitalWriteTask.DOChannels.CreateChannel(Device_Port, Nombre, ChannelLineGrouping.OneChannelForAllLines);
            writer = new DigitalSingleChannelWriter(digitalWriteTask.Stream);
            //Console.WriteLine("Disparo {0}",output_delay_ms);
            Thread.Sleep(output_delay_ms);                      //Delay inicial
            writer.WriteSingleSamplePort(true, portValue);      //Activación de salidas
            Thread.Sleep(output_timing_ms);                     //Durante estos ms
            writer.WriteSingleSamplePort(true, 0);              //Apagamos salidas despés del delay y temporización


        }
        
        public void StartRetardoms(int tiempo,int Valor)
        {
        	oThreadNIDOArray = new Thread(delegate(){
			                     this.SetNIDOArrayRetardoms(tiempo,Valor);
			                            });
        	oThreadNIDOArray.Start();
            //Console.WriteLine("Entro");
        	
        }
		
        public void SetNIDOArrayRetardoms(int tiempo,int Valor)
        {
        	digitalWriteTask = new Task();
            digitalWriteTask.DOChannels.CreateChannel(Device_Port, Nombre, ChannelLineGrouping.OneChannelForAllLines);
            writer = new DigitalSingleChannelWriter(digitalWriteTask.Stream);
            //Console.WriteLine("Disparo {0}",tiempo);
			
            Thread.Sleep(tiempo);                      //Delay inicial
            Console.WriteLine("Disparo{0}",Valor);
            writer.WriteSingleSamplePort(true, Valor);      //Activación de salidas
            
        }
       
        #endregion

        #region IDisposable Members

        //Dispose de la DO
        public void Dispose()
        {
            if (digitalWriteTask != null)
            {
                digitalWriteTask.Dispose();
            }
            
            if (digitalReadTask != null)
            {
                digitalReadTask.Dispose();
            }

            if (oThreadNIDOArray != null)
            {
                oThreadNIDOArray.Abort();
            }
        }

        #endregion

        #region IDisposable Members

        void IDisposable.Dispose()
        {
            throw new NotImplementedException();
        }

        #endregion
    }

}