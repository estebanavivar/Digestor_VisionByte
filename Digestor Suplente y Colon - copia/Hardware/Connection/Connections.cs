using System.Collections.Generic;

namespace Digestor_Suplente_y_Colon
{
    public struct Connections
    {
        public List<USBConnection> conexionsUSB;
        public List<NIConnection> conexionsNI;
        public List<BombaVaciadoCalibracion> bombasVaciado;

        public Connections(List<USBConnection> ConexionsUSB, List<NIConnection> ConexionsNI, List<BombaVaciadoCalibracion> BombasVaciado)
        {
            conexionsUSB = ConexionsUSB;
            conexionsNI = ConexionsNI;
            bombasVaciado = BombasVaciado;
        }
    }

    public struct USBConnection
    {
        public string name;
        public string serialNumber;
        public bool tipoControl;

        public USBConnection(string Name, string SerialNumber, bool TipoControl)
        {
            name = Name;
            serialNumber = SerialNumber;
            tipoControl = TipoControl;
        }
    }

    public struct NIConnection
    {
        public string name;
        public bool simulacion;
        public int ni_device;
        public int port;
        public int line;

        public NIConnection(string Name, bool Simulacion, int NI_DEVICE, int Port, int Line)
        {
            name = Name;
            simulacion = Simulacion;
            ni_device = NI_DEVICE;
            port = Port;
            line = Line;
        }
    }
}
