using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;
using System.Drawing;
using System.Threading;


namespace Digestor_Suplente_y_Colon
{
    public class SerialPortINA
    {

        #region Fields

        public SerialPort MyPort;                                      //Serial Port linked with sensor
        public string COM;                                      //COM port
        public string Name;                                     //Serial Sensor Name

        public int BufferSize = 100;                            //Tamaño del buffer de datos
        public int BufferIndex = 0;                             //Índice del buffer
        public float[] Buffer = new float[100];                 //Buffer de datos de lectura
        public bool PortOpen = false;                             //Estado del puerto COM  

        public int reading_delay = 10;                         //Retardo después de escribir el buffer serial para esperar respuesta

        #endregion

        #region Constants

        #endregion

        #region Constructor


        public SerialPortINA(string Name_, string COM_, int Baudrate, System.IO.Ports.Parity Parity, int DataBits, System.IO.Ports.StopBits StopBits, System.IO.Ports.Handshake Handshake)
        {
            Console.WriteLine("Instanciado classSerialSensor...\n\n");

            COM = COM_;
            Name = Name_;

            MyPort = new SerialPort();
            MyPort.PortName = COM_;
            MyPort.BaudRate = Baudrate;
            MyPort.Parity = Parity;
            MyPort.DataBits = DataBits;
            MyPort.StopBits = StopBits;
            MyPort.Handshake = Handshake;
            MyPort.ReadTimeout = 50;
            MyPort.WriteTimeout = 50;

        }

        public SerialPortINA(string Name_, string COM_, int Baudrate)
        {
            Console.WriteLine("Instanciado classSerialSensor...\n\n");

            COM = COM_;
            Name = Name_;

            MyPort = new SerialPort();
            MyPort.PortName = COM_;
            MyPort.BaudRate = Baudrate;
            MyPort.Parity = Parity.None;
            MyPort.DataBits = 8;
            MyPort.StopBits = StopBits.One;
            MyPort.Handshake = Handshake.None;
            MyPort.ReadTimeout = 300;
            MyPort.WriteTimeout = 300;

        }

        public SerialPortINA()
        {
            #region Default settings

            COM = "COM2";
            Name = "SerialPort";

            MyPort = new SerialPort();
            MyPort.PortName = "COM5";
            MyPort.BaudRate = 38400;
            MyPort.Parity = Parity.None;
            MyPort.DataBits = 8;
            MyPort.StopBits = StopBits.One;
            MyPort.Handshake = Handshake.None;
            MyPort.ReadTimeout = 300;
            MyPort.WriteTimeout = 300;

            #endregion

        }

        #endregion

        #region Methods

        public void Conectar()                          //Conecta el puerto serie al sensor
        {
            try
            {
                if (!MyPort.IsOpen)
                {
                    MyPort.Open();
                    Console.WriteLine("{0} Conectado ", MyPort.PortName);
                }
                else
                {


                }




            }
            catch (Exception e)
            {
                Console.WriteLine("No se puedo conectar a {0}", MyPort.PortName);

            }

        }

        public void Desconectar()                       //Desconecta el puerto serie del sensor
        {
            try
            {
                if (MyPort.IsOpen) MyPort.Close(); Console.WriteLine("{0} Desconectado ", MyPort.PortName);
            }
            catch
            {
                Console.WriteLine("No se puedo desconectar a {0}", MyPort.PortName);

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

    public class Phmetro : SerialPortINA        //Clase que lee la distancia medida por el láser
    {
        #region CONSTANTES PHMETRO METTLER TOLEDO

        public const string PH_READING = "RV0";             //Comando para leer PH [pH]
        public const string VOLTAJEmV = "RV1";      //Comando para leer voltaje en mV [V]
        public const string TEMPERATURE ="RV2";     //Comando para leer temperatura [ºC or ºF]
        public const string CALTIMER = "RVTCA";     //Comando para leer el CALTIMER? [h]
        public const string TIME = "RVTRT";         //Comando para leer la hora [hhmm]
        public const string DATE = "RVDRT";         //Comando para leer la fecha [DDMMYY]

        #endregion

        #region FIELDS

       
        public int ResponseDelay = 50;                          //tiempo de espera para recibir datos del controlador en ms
        public double PH;                                       //Último PH leido
        public double TemperaturaPhmetro;                       //Última Temperaturaleida 
        public double VoltajePhmetro;                           //Último voltaje leido

        #endregion

        #region CONSTRUCTORES

        public Phmetro(string Name_, string COM_, int Baudrate, System.IO.Ports.Parity Parity, int DataBits, System.IO.Ports.StopBits StopBits, System.IO.Ports.Handshake Handshake)
            : base(Name_, COM_, Baudrate, Parity, DataBits, StopBits, Handshake)
        {
        }

        public Phmetro(string Name_, string COM_, int Baudrate_)
            : base(Name_, COM_, Baudrate_)
        {
        }

        #endregion

        #region METHODS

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




        #endregion
    }
}
