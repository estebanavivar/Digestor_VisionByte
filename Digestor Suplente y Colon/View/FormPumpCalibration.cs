using System;
using System.Windows.Forms;
using System.Xml;
using System.Globalization;

namespace Digestor_Suplente_y_Colon
{
    public partial class FormPumpCalibration : Form
    {
        public BombaVaciado Bomba;
        private NumberFormatInfo nfi = new NumberFormatInfo()
        {
            NumberDecimalSeparator = "."
        };

        public FormPumpCalibration(BombaVaciado bombaVaciado, NIDO nido)
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterScreen;

            Bomba = bombaVaciado;

            labelNombre.Text = Bomba.Name;
            NumericUpDownMRPM.Value = (decimal)Bomba.Mrpm;
            NumericUpDownNRPM.Value = (decimal)Bomba.Nrpm;
            NumericUpDownMCaudal.Value = (decimal)Bomba.Mcaudal;
            NumericUpDownNCaudal.Value = (decimal)Bomba.Ncaudal;
        }

        private void UpdatePumpConfiguration()
        {
            Bomba.Mrpm = (double)NumericUpDownMRPM.Value;
            Bomba.Nrpm = (double)NumericUpDownNRPM.Value;
            Bomba.Mcaudal = (double)NumericUpDownMCaudal.Value;
            Bomba.Ncaudal = (double)NumericUpDownNCaudal.Value;
        }

        private void SavePumpConfiguration()
        {
            try
            {
                XmlDocument configuration = ConnectionsXML.LoadXML(Config.configIOFile);

                XmlNodeList nodeListBV = configuration.GetElementsByTagName("Calibracion");
                foreach (XmlNode xmlNode in nodeListBV)
                {
                    if (xmlNode.Attributes["name"]?.Value == Bomba.Name)
                    {
                        xmlNode.Attributes["mrpm"].Value = Bomba.Mrpm.ToString(nfi);
                        xmlNode.Attributes["nrpm"].Value = Bomba.Nrpm.ToString(nfi);
                        xmlNode.Attributes["mcaudal"].Value = Bomba.Mcaudal.ToString(nfi);
                        xmlNode.Attributes["ncaudal"].Value = Bomba.Ncaudal.ToString(nfi);
                    }
                }

                configuration.Save(Config.configIOFile);
            }
            catch
            {
                MessageBox.Show("No se ha podido guardar la configuración de la bomba.", "Error");
            }
        }

        private void buttonCancelPumpConfiguration_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonSavePumpConfiguration_Click(object sender, EventArgs e)
        {
            UpdatePumpConfiguration();
            SavePumpConfiguration();
            Close();
        }
    }
}
