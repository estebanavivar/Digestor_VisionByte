using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;
using System.Drawing;
using System.Threading;

namespace Digestor_Suplente_y_Colon
{
    public class SerialSensor
    {
        #region CONSTANTES PHMETRO METTLER TOLEDO

        public const string PH_READING = "RV0";             //Comando para leer PH [pH]
        public const string VOLTAJEmV = "RV1";      //Comando para leer voltaje en mV [V]
        public const string TEMPERATURE ="RV2";     //Comando para leer temperatura [ºC or ºF]
        public const string CALTIMER = "RVTCA";     //Comando para leer el CALTIMER? [h]
        public const string TIME = "RVTRT";         //Comando para leer la hora [hhmm]
        public const string DATE = "RVDRT";         //Comando para leer la fecha [DDMMYY]

        #endregion

        #region Fields

        SerialPort MyPort;                                      //Serial Port linked with sensor
        public string COM;                                      //COM port
        public string Name;                                     //Serial Sensor Name
        public double PH;                                       //Último PH leido
        public double TemperaturaPhmetro;                       //Última Temperaturaleida 
        public double VoltajePhmetro;                           //Último voltaje leido

        public int BufferSize = 100;                            //Tamaño del buffer de datos
        public int BufferIndex = 0;                             //Índice del buffer
        public float[] Buffer = new float[100];                 //Buffer de datos de lectura

        public bool PhmeterOpen = false;                        //Indica si el puerto está abierto o no
        public int reading_delay = 100;                         //Retardo después de escribir el buffer serial para esperar respuesta

        #endregion

        #region Constants

        public const double PHmax = 5;
        public const double PHmin = 3;

        #endregion

        #region Constructor

        public SerialSensor(string Name_,string COM_, int Baudrate)
        {
            Console.WriteLine("Instanciado classSerialSensor...\n\n");

            #region Default settings

            COM = COM_;
            Name =Name_;

            MyPort = new SerialPort();
            MyPort.PortName = COM_;
            MyPort.BaudRate = Baudrate;
            MyPort.Parity = Parity.Even;
            MyPort.DataBits = 7;
            MyPort.StopBits = StopBits.One;
            MyPort.Handshake = Handshake.XOnXOff;
            MyPort.ReadTimeout = 300;
            MyPort.WriteTimeout = 300;

            #endregion

            this.OpenSensorPort();

        }

        #endregion

        #region Methods

        public bool OpenSensorPort()
        {
            try
            {
                if (MyPort.IsOpen) MyPort.Close();
                MyPort.Open();
                Console.WriteLine("Open {0}\n", COM);
                PhmeterOpen = true;
                
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al abrir PHmetro en {0}\n", COM);
                return false;
            }

        }

        public void CloseSensorPort()
        {

            try
            {
                Console.WriteLine("Close {0}\n",COM);
                if (MyPort.IsOpen) MyPort.Close();
                PhmeterOpen = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("No se puede cerrar el puerto del Phmetro {0}, {1}\n", Name,ex);
            }
        }

        public double ReadSensorPH()
        {
            string InputBuffer;

            try
            {
                MyPort.WriteLine(PH_READING);            //Escribimos orden para leer PH del PHmetro serie
                Thread.Sleep(reading_delay);        //Esperasmo Xms a que e phmetro conteste
                InputBuffer = MyPort.ReadTo("\r");  //Leemos respuesta del buffer de entrada

                //Convertimos el string devuelto a double
                PH = double.Parse(InputBuffer, System.Globalization.CultureInfo.InvariantCulture);
                //Devolvemos el PH double
                return PH;
            }

            catch (Exception ex)
            {
                //Si no se puede leer el método nos devolverá -1
                Console.WriteLine("No se pueder leer el Phmetro {0}", Name);
                PH = -1;
                return PH;
            }

        }

        public double ReadSensorTemperature()
        {
            string InputBuffer;

            try
            {
                //NO SE QUE COMANDO HAY QUE ENVIAR PARA LEER TEMPERATURA
                //HE DEJADO ESTE QUE DEVUELVE ALGO, PERO NO ESTOY SEGURO DE QUE DEVUELVE
                MyPort.WriteLine(TEMPERATURE);            //Escribimos orden para leer PH del PHmetro serie
                Thread.Sleep(reading_delay);        //Esperasmo Xms a que e phmetro conteste
                InputBuffer = MyPort.ReadTo("\r");  //Leemos respuesta del buffer de entrada

                //Convertimos el string devuelto a double
                TemperaturaPhmetro = double.Parse(InputBuffer, System.Globalization.CultureInfo.InvariantCulture);
                //Devolvemos la temperatura double
                return TemperaturaPhmetro;
            }

            catch (Exception ex)
            {
                //Si no se puede leer el método nos devolverá -1
                Console.WriteLine("No se pueder leer el Phmetro {0}", Name);
                return -1;
            }

        }

        public double ReadSensorVoltajemV()
        {
            string InputBuffer;

            try
            {
                //NO SE QUE COMANDO HAY QUE ENVIAR PARA LEER TEMPERATURA
                //HE DEJADO ESTE QUE DEVUELVE ALGO, PERO NO ESTOY SEGURO DE QUE DEVUELVE
                MyPort.WriteLine(VOLTAJEmV);            //Escribimos orden para leer PH del PHmetro serie
                Thread.Sleep(reading_delay);        //Esperasmo Xms a que e phmetro conteste
                InputBuffer = MyPort.ReadTo("\r");  //Leemos respuesta del buffer de entrada

                //Convertimos el string devuelto a double
                VoltajePhmetro = double.Parse(InputBuffer, System.Globalization.CultureInfo.InvariantCulture);
                //Devolvemos el Voltaje double
                return VoltajePhmetro;
            }

            catch (Exception ex)
            {
                //Si no se puede leer el método nos devolverá -1
                Console.WriteLine("No se pueder leer el Phmetro {0}", Name);
                return -1;
            }

        }

        public void WriteSensorPort(string Data)
        {
            Console.WriteLine("Writing Sensor {0} : {1}\n", this.Name, Data);
            MyPort.Write(Data);
        }

        public void Dispose()
        {
            MyPort.Dispose();

        }

    


    

        #endregion

        #region Getter/Setters

        public string GetName()
        {
            //Get Sensor Name
            return this.Name;
        }

        public int GetBaudRate()
        {
            //Get Sensor BaudRate
            return MyPort.BaudRate;
        }

        public string GetPortName()
        {
            //Get Sensor PortName
            return MyPort.PortName;
        }

        public double GetPH()
        {
            //Get Sensor Name
            return this.PH;
        }

        public void SetName(string Name_)
        {
            //Set Sensor Name
            this.Name = Name_;
        }

        public void SetBaudRate(int BaudRate_)
        {
            //Set Sensor BaudRate
            MyPort.BaudRate = BaudRate_;
        }

        public void SetPortName(string PortName_)
        {
            //Set Sensor PortName
            MyPort.PortName = PortName_;
        }

        #endregion

    }
}
