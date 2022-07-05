using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Digestor_Suplente_y_Colon
{
    class actionsXML
    {
        // Leemos un xml con diferentes secciones por cada accion y dentro de cada accion diferentes secciones con cada instruccion
        /*                  
            <Acciones>
                <Accion>
                    <Info ID = "0" time="0" />
                    <Instruccion ID = "0" name="Bomba" action = "Temporizar" value = "7200" />
                    <Instruccion ID = "1" name="ControlpHMETRO" action = "Start" value = "Start" />
                </Accion>
                <Accion>
                    <Info ID = "1" time="40"  />
                    <Instruccion ID = "0" name="Bomba" action = "SetDO" value = "false" />
                    <Instruccion ID = "1" name="ControlpHMETRO" action = "SetPH" value = "4.5" />
                    <Instruccion ID = "2" name="Bomba01" action = "SetDO" value = "true" />
                </Accion>
            </Acciones>
         */
        public void createXML(string tempXML, List<Action> actions, string titulo)
        {
            XmlDocument doc = new XmlDocument();
            XmlDeclaration xmlDeclaration = doc.CreateXmlDeclaration("1.0", "UTF-8", null);
            XmlComment xmlComment = doc.CreateComment(titulo);
            XmlElement root1 = doc.DocumentElement;
            XmlElement root2 = doc.DocumentElement;
            doc.InsertBefore(xmlDeclaration, root1);
            doc.InsertBefore(xmlComment, root2);
            XmlElement element1 = doc.CreateElement(string.Empty, "Acciones", string.Empty);
            doc.AppendChild(element1);

            for (int i = 0; i < actions.Count; i++)
            {
                XmlElement element2 = doc.CreateElement(string.Empty, "Accion", string.Empty);
                element1.AppendChild(element2);
                XmlElement element3 = doc.CreateElement("Info");
                element3.SetAttribute("ID", actions[i].ID.ToString());
                element3.SetAttribute("time", actions[i].time.ToString());
                element2.AppendChild(element3.Clone());
                for (int j = 0; j < actions[i].instructions.Count; j++)
                {
                    XmlElement element4 = doc.CreateElement("Instruccion");
                    element4.SetAttribute("ID", j.ToString());
                    element4.SetAttribute("name", actions[i].instructions[j].name);
                    element4.SetAttribute("action", actions[i].instructions[j].action);
                    element4.SetAttribute("value", actions[i].instructions[j].value);
                    element2.AppendChild(element4.Clone());
                }
            }

            doc.Save(tempXML);
        }

        public string actions2String(List<Action> actions, string titulo)
        {
            string xmlString;

            XmlDocument doc = new XmlDocument();
            XmlDeclaration xmlDeclaration = doc.CreateXmlDeclaration("1.0", "UTF-8", null);
            XmlComment xmlComment = doc.CreateComment(titulo);
            XmlElement root1 = doc.DocumentElement;
            XmlElement root2 = doc.DocumentElement;
            doc.InsertBefore(xmlDeclaration, root1);
            doc.InsertBefore(xmlComment, root2);
            XmlElement element1 = doc.CreateElement(string.Empty, "Acciones", string.Empty);
            doc.AppendChild(element1);

            for (int i = 0; i < actions.Count; i++)
            {
                XmlElement element2 = doc.CreateElement(string.Empty, "Accion", string.Empty);
                element1.AppendChild(element2);
                XmlElement element3 = doc.CreateElement("Info");
                element3.SetAttribute("ID", actions[i].ID.ToString());
                element3.SetAttribute("time", actions[i].time.ToString());
                element2.AppendChild(element3.Clone());
                for (int j = 0; j < actions[i].instructions.Count; j++)
                {
                    XmlElement element4 = doc.CreateElement("Instruccion");
                    element4.SetAttribute("ID", j.ToString());
                    element4.SetAttribute("name", actions[i].instructions[j].name);
                    element4.SetAttribute("action", actions[i].instructions[j].action);
                    element4.SetAttribute("value", actions[i].instructions[j].value);
                    element2.AppendChild(element4.Clone());
                }
            }

            using (StringWriter writer = new StringWriter())
            {
                doc.Save(writer);
                xmlString = writer.ToString();
            }

            return xmlString;
        }

        public List<Action> loadXML(string tempXML, out string titulo)
        {
            List<Action> actions = new List<Action>();
            XmlDocument xmldoc = new XmlDocument();
            xmldoc.Load(tempXML);
            
            XmlTextReader textReader = new XmlTextReader(tempXML);
            titulo = "";
            // Read until end of file  
            while (textReader.Read())
            {
                XmlNodeType nType = textReader.NodeType;
                
                // if node type is a comment  
                if (nType == XmlNodeType.Comment)
                {
                    titulo = textReader.Value;
                }
            }

            // Select nodes by TagName  
            XmlNodeList nodeList = xmldoc.GetElementsByTagName("Accion");
            //XmlNodeList nodeList = xmldoc.ChildNodes;
            for (int i = 0; i < nodeList.Count; i++)
            {
                XmlNodeList childList = nodeList[i].ChildNodes;
                // Primer childNode siempre es Info
                int ID = Convert.ToInt32(childList[0].Attributes["ID"].Value);
                int time = Convert.ToInt32(childList[0].Attributes["time"].Value);

                //Siguientes nodos son instrucciones
                List<Instruction> instructions = new List<Instruction>();
                for (int j = 1; j < childList.Count; j++)
                {
                    int ID_instruction = Convert.ToInt32(childList[j].Attributes["ID"].Value);
                    string name = childList[j].Attributes["name"].Value;
                    string action = childList[j].Attributes["action"].Value;
                    string value = childList[j].Attributes["value"].Value;

                    instructions.Add(new Instruction(ID_instruction, name, action, value));
                }
                actions.Add(new Action(ID, time, instructions));
            }

            return actions;
        }

        public List<Action> string2XML(string tempXML, out string titulo)
        {
            List<Action> actions = new List<Action>();
            XmlDocument xmldoc = new XmlDocument();
            xmldoc.LoadXml(tempXML);
            
            XmlReader textReader = XmlReader.Create(new System.IO.StringReader(tempXML));
            titulo = "";
            // Read until end of file  
            while (textReader.Read())
            {
                XmlNodeType nType = textReader.NodeType;

                // if node type is a comment  
                if (nType == XmlNodeType.Comment)
                {
                    titulo = textReader.Value;
                }
            }

            // Select nodes by TagName  
            XmlNodeList nodeList = xmldoc.GetElementsByTagName("Accion");
            //XmlNodeList nodeList = xmldoc.ChildNodes;
            for (int i = 0; i < nodeList.Count; i++)
            {
                XmlNodeList childList = nodeList[i].ChildNodes;
                // Primer childNode siempre es Info
                int ID = Convert.ToInt32(childList[0].Attributes["ID"].Value);
                int time = Convert.ToInt32(childList[0].Attributes["time"].Value);

                //Siguientes nodos son instrucciones
                List<Instruction> instructions = new List<Instruction>();
                for (int j = 1; j < childList.Count; j++)
                {
                    int ID_instruction = Convert.ToInt32(childList[j].Attributes["ID"].Value);
                    string name = childList[j].Attributes["name"].Value;
                    string action = childList[j].Attributes["action"].Value;
                    string value = childList[j].Attributes["value"].Value;

                    instructions.Add(new Instruction(ID_instruction, name, action, value));
                }
                actions.Add(new Action(ID, time, instructions));
            }

            return actions;
        }

        #region Ejemplos base

        public void addNode(string tempXml)
        {
            // Option1: Using InsertAfter()
            // Adding Node to XML  
            XmlDocument doc3 = new XmlDocument();
            doc3.LoadXml(tempXml);
            XmlNode root1 = doc3.DocumentElement;
            //Create a new attrtibute.  
            XmlElement elem = doc3.CreateElement("Project");
            XmlAttribute attr = doc3.CreateAttribute("ID");
            attr.Value = "6";
            elem.Attributes.Append(attr);
            //Create a new attrtibute.  
            XmlAttribute attr2 = doc3.CreateAttribute("Name");
            attr2.Value = "Project6";
            elem.Attributes.Append(attr2);
            //Add the node to the document.  
            root1.InsertAfter(elem, root1.LastChild);
            doc3.Save(Console.Out);
            Console.WriteLine();

            // Option2: Using AppendChild()
            XmlDocument doc4 = new XmlDocument();
            doc4.LoadXml(tempXml);
            XmlElement XEle = doc4.CreateElement("Project");
            XEle.SetAttribute("Name", "Project6");
            XEle.SetAttribute("ID", "6");
            doc4.DocumentElement.AppendChild(XEle.Clone());
            doc4.Save(Console.Out);
            Console.WriteLine();
        }
        
        public void editData(string tempXml)
        {
            int nodeId = 2;
            XmlDocument xmlDoc2 = new XmlDocument();
            xmlDoc2.LoadXml(tempXml);
            //node["Node2"].InnerText = "Value2";  
            XmlNode node = xmlDoc2.SelectSingleNode("/Projects/Project[@ID=" + nodeId + "]");
            node.Attributes["Name"].Value = "Project2_Update";

            xmlDoc2.Save(Console.Out);
            Console.WriteLine();
        }
        
        public void removeNode(string tempXml)
        {
            // Option1: Remove using SelectSingleNode()
            int nodeId = 1;
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(tempXml);
            XmlNode nodeToDelete = xmlDoc.SelectSingleNode("/Projects/Project[@ID=" + nodeId + "]");
            if (nodeToDelete != null)
            {
                nodeToDelete.ParentNode.RemoveChild(nodeToDelete);
            }
            //xmlDoc.Save("XMLFileName.xml");  
            xmlDoc.Save(Console.Out);
            Console.WriteLine();

            // Option2: Remove XML node using Tag name  
            XmlDocument doc2 = new XmlDocument();
            doc2.Load(@"D:\ConsoleApplication4\MyData.xml");
            XmlNodeList nodes = doc2.GetElementsByTagName("Project");
            XmlNode node = nodes[0]; // Getting first node  
            node.ParentNode.RemoveChild(node);
            doc2.Save(Console.Out);
            Console.WriteLine();

            // Option3: Remove one node/child element  
            XmlDocument doc1 = new XmlDocument();
            doc1.LoadXml("<book genre='novel' ISBN='1-2-3'>" +
                        "<title>XML Manipulation</title>" +
                        "</book>");
            XmlNode root = doc1.DocumentElement;
            //Remove the title element.  
            root.RemoveChild(root.FirstChild);
            doc1.Save(Console.Out);
            Console.WriteLine();
        }

        public void readNode(string tempXml)
        {
            XmlDocument xmldoc = new XmlDocument();
            xmldoc.LoadXml(tempXml);

            int nodeId = 2;
            XmlNode nodeObj = xmldoc.SelectSingleNode("/Projects/Project[@ID=" + nodeId + "]");
            //string id = nodeObj["Project"].InnerText; // For inner text  
            string pName = nodeObj.Attributes["Name"].Value;

            // Select Node based on XPath  
            XmlNodeList xnList = xmldoc.SelectNodes("/Projects/Project");
            foreach (XmlNode xn in xnList)
            {
                string projectName = xn.Attributes["Name"].Value;
            }

            // Select nodes by TagName  
            XmlNodeList nodeList = xmldoc.GetElementsByTagName("Project");
            foreach (XmlNode node in nodeList)
            {
                var ID = node.Attributes["ID"].Value;
                var Name = node.Attributes["Name"].Value;
            }
        }

        #endregion

    }
}
