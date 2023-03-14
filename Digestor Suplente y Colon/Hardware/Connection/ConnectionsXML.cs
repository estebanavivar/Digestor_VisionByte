using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Globalization;

namespace Digestor_Suplente_y_Colon
{
    class ConnectionsXML
    {
        public void CreateXML(string tempXML, List<Action> actions)
        {
            // TODO
        }

        public Connections LoadXML(string tempXML)
        {
            List<USBConnection> conexionsUSB = new List<USBConnection>();
            List<NIConnection> conexionsNI = new List<NIConnection>();
            List<BombaVaciadoCalibracion> bombasVaciadoCalibracion = new List<BombaVaciadoCalibracion>();

            XmlDocument xmldoc = new XmlDocument();
            xmldoc.Load(tempXML);
            // Select nodes by TagName  
            XmlNodeList nodeListUSB = xmldoc.GetElementsByTagName("USB");
            //XmlNodeList nodeList = xmldoc.ChildNodes;
            for (int i = 0; i < nodeListUSB.Count; i++)
            {
                string name = nodeListUSB[i].Attributes["name"].Value;
                string serialNumber = nodeListUSB[i].Attributes["serialNumber"].Value;
                bool tipoControl = false;
                if (nodeListUSB[i].Attributes["tipoControl"].Value == "true")
                    tipoControl = true;

                conexionsUSB.Add(new USBConnection(name, serialNumber,tipoControl));
            }

            // Select nodes by TagName  
            XmlNodeList nodeListNI = xmldoc.GetElementsByTagName("Conexion");
            //XmlNodeList nodeList = xmldoc.ChildNodes;
            for (int i = 0; i < nodeListNI.Count; i++)
            {
                string name = nodeListNI[i].Attributes["name"].Value;
                bool simulacion = true;
                if (nodeListNI[i].Attributes["simulacion"].Value == "false")
                    simulacion = false;
                int ni_device = Convert.ToInt32(nodeListNI[i].Attributes["ni_device"].Value);
                int port = Convert.ToInt32(nodeListNI[i].Attributes["port"].Value); ;
                int line = Convert.ToInt32(nodeListNI[i].Attributes["line"].Value); ;

                conexionsNI.Add(new NIConnection(name, simulacion, ni_device, port, line));
            }

            // Select nodes by TagName  
            XmlNodeList nodeListBV = xmldoc.GetElementsByTagName("Calibracion");
            //XmlNodeList nodeList = xmldoc.ChildNodes;
            for (int i = 0; i < nodeListBV.Count; i++)
            {
                string name = nodeListBV[i].Attributes["name"].Value;
                double mrpm = Convert.ToDouble(nodeListBV[i].Attributes["mrpm"].Value,CultureInfo.InvariantCulture);
                double nrpm = Convert.ToDouble(nodeListBV[i].Attributes["nrpm"].Value, CultureInfo.InvariantCulture);
                double mcaudal = Convert.ToDouble(nodeListBV[i].Attributes["mcaudal"].Value, CultureInfo.InvariantCulture);
                double ncaudal = Convert.ToDouble(nodeListBV[i].Attributes["ncaudal"].Value, CultureInfo.InvariantCulture);

                bombasVaciadoCalibracion.Add(new BombaVaciadoCalibracion(name, mrpm, nrpm, mcaudal, ncaudal));
            }

            Connections conexions = new Connections(conexionsUSB, conexionsNI, bombasVaciadoCalibracion);
            return conexions;
        }

    }
}
