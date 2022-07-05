using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Globalization;

namespace Digestor_Suplente_y_Colon
{
    class conexionsXML
    {
        // Leemos un xml con diferentes secciones por cada accion y dentro de cada accion diferentes secciones con cada instruccion
        /*                 
            <Conexions>
                <PHMetro>
                    <Digestor>
                        <USB name="PHmetroEstomago" value="2209745"/>
                        <USB name="PHmetroIntestino" value="2208933"/>
                    </Digestor>
                    <Colon>
                        <USB name="PHmetro1" value="2209744"/>
                        <USB name="PHmetro2" value="2208932"/>
                    </Colon>
                </PHMetro>
                <NIConexions>
                    <Digestor>
                        <Conexion name="BombaCultivo" simulacion="false" port="0" line="3"/>
                        <Conexion name="BombaHClEstomago" simulacion="false" port="0" line="4"/>
                    </Digestor>
                    <Colon>
                        <Conexion name="BombaPepsina" simulacion="false" port="1" line="7"/>
                        <Conexion name="BombaEntrada" simulacion="false" port="1" line="0"/>
                    </Colon>
                </NIConexions>
            </Conexions> 
         */

        public void createXML(string tempXML, List<Action> actions)
        {

        }

        public Conexions loadXML(string tempXML)
        {
            List<ConexionUSB> conexionsUSB = new List<ConexionUSB>();
            List<ConexionNI> conexionsNI = new List<ConexionNI>();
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

                conexionsUSB.Add(new ConexionUSB(name, serialNumber,tipoControl));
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

                conexionsNI.Add(new ConexionNI(name, simulacion, ni_device, port, line));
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

            Conexions conexions = new Conexions(conexionsUSB, conexionsNI, bombasVaciadoCalibracion);
            return conexions;
        }

    }
}
