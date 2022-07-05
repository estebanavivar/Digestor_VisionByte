using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.IO;

namespace Digestor_Suplente_y_Colon
{
    public partial class frmConfiguration : Form
    {

        public List<Action> listActions = new List<Action>();
        actionsXML manageXML = new actionsXML();
        public Control control;
        string fileName;
        public string titulo;

        public frmConfiguration(Control control_)
        {
            InitializeComponent();
                       
            List<string> listActionsString = new List<string>();
            listActionsString.Add("BombaCultivo");
            listActionsString.Add("BombaHClEstomago");
            listActionsString.Add("BombaTrasvaseE_I");
            listActionsString.Add("BombaNaOHIntestino");
            listActionsString.Add("BombaPancreatinaIntestino");
            listActionsString.Add("BombaPepsina");
            listActionsString.Add("BombaEntrada");
            listActionsString.Add("Bomba0_1");
            listActionsString.Add("Bomba1_2");
            listActionsString.Add("BombaSalida");
            listActionsString.Add("BombaPH0");
            listActionsString.Add("BombaPH1");
            listActionsString.Add("BombaPH2");
            listActionsString.Add("Bomba_Lipasa");
            listActionsString.Add("Bomba_Extracto_Biliar4");
            listActionsString.Add("Bomba_Extracto_Biliar2");
            listActionsString.Add("Bomba_Electrolitos");
            listActionsString.Add("Bomba_Vaciado_Estomago");
            listActionsString.Add("Bomba_Vaciado_Intestino");
            listActionsString.Add("MiControlPHEstomago");
            listActionsString.Add("MiControlPHIntestino");
            listActionsString.Add("MiControlPH0");
            listActionsString.Add("MiControlPH1");
            listActionsString.Add("MiControlPH2");
            listActionsString.Add("MiControlNivel0");
            listActionsString.Add("MiControlNivel1");
            listActionsString.Add("MiControlNivel2");
            listActionsString.Add("RESTART");
            listActionsString.Add("STOP_ESTOMAGO");
            listActionsString.Add("STOP_INTESTINO");
            listActionsString.Add("STOP_COLON");
            listActionsString.Add("STOP_SISTEMA");

            ComboBox CB = new ComboBox();
            foreach (string action in listActionsString)
            {
                CB.Items.Add(action);
            }
            ((DataGridViewComboBoxColumn)dataGridView1.Columns["Equipo"]).DataSource = CB.Items;

            // Make button1's dialog result OK.
            buttonOK.DialogResult = DialogResult.OK;
            // Make button2's dialog result Cancel.
            buttonNOK.DialogResult = DialogResult.Cancel;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            control = control_;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadFile();
        }

        public void LoadFile()
        {
            OpenFileDialog theDialog = new OpenFileDialog();
            theDialog.Title = "Open actions File";
            theDialog.Filter = "Digestor y Colon Action files|*.DigestorColon";
            if (theDialog.ShowDialog() == DialogResult.OK)
            {
                string Path = theDialog.FileName;
                listActions = manageXML.loadXML(Path, out titulo);
                fileName = theDialog.FileName;

                label1.Text = fileName;
                label2.Text = titulo;

                string content = File.ReadAllText(Path);
                richTextBox1.Text = content;
                updateGUI();
            }
        }

        public void updateGUI()
        {
            for (int i = 0; i < listActions.Count; i++)
            {
                comboBoxActions.Items.Add((i+1).ToString());
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SaveFileDialog savefile = new SaveFileDialog();
            // set a default file name
            savefile.FileName = "unknown.DigestorColon";
            // set filters - this can be done in properties as well
            savefile.Filter = "Text files (*.DigestorColon)|*.DigestorColon|All files (*.*)|*.*";

            if (savefile.ShowDialog() == DialogResult.OK)
            {
                string content = richTextBox1.Text;
                listActions = manageXML.string2XML(content, out titulo);
                manageXML.createXML(savefile.FileName, listActions, titulo);
            }

        }

        private void buttonChangeTitle_Click(object sender, EventArgs e)
        {
            titulo = textBoxTitulo.Text;
        }

        private void comboBoxActions_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selected = comboBoxActions.SelectedIndex;
            textBoxID.Text = listActions[selected].ID.ToString();
            textBoxTime.Text = listActions[selected].time.ToString();
            
            dataGridView1.Rows.Clear();
            dataGridView1.Refresh();

            foreach (Instruction instrucciones in listActions[selected].instructions)
            {
                DataGridViewRow row = (DataGridViewRow)dataGridView1.Rows[0].Clone();
                row.Cells[0].Value = instrucciones.name;
                row.Cells[1].Value = instrucciones.action;
                row.Cells[2].Value = instrucciones.value;
                dataGridView1.Rows.Add(row);
            }
        }

        private void buttonModify_Click(object sender, EventArgs e)
        {
            Action actionModify = new Action();
            List<Instruction> instructions = new List<Instruction>();
            Instruction instruction = new Instruction();

            actionModify.ID = Int32.Parse(textBoxID.Text);
            actionModify.time = Int32.Parse(textBoxTime.Text);
            
            int i = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    instruction.ID = i;
                    instruction.name = row.Cells[0].Value.ToString();
                    instruction.action = row.Cells[1].Value.ToString();
                    instruction.value = row.Cells[2].Value.ToString();

                    instructions.Add(instruction);
                    i++;
                }
            }

            actionModify.instructions = instructions;

            listActions[actionModify.ID - 1] = actionModify;
                        
            richTextBox1.Text = manageXML.actions2String(listActions, titulo);
        }
    }
    
}
