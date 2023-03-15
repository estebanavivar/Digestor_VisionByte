using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;

namespace Digestor_Suplente_y_Colon
{
    public partial class frmConfiguration : Form
    {

        public List<Action> listActions = new List<Action>();
        RecipesManager manageXML = new RecipesManager();
        public Control control;
        string fileName;
        public string titulo;

        public frmConfiguration(Control control_)
        {
            InitializeComponent();

            List<string> listActionsString = new List<string>
            {
                "BombaCultivo",
                "BombaHClEstomago",
                "BombaTrasvaseE_I",
                "BombaNaOHIntestino",
                "BombaPancreatinaIntestino",
                "BombaPepsina",
                "BombaEntrada",
                "Bomba0_1",
                "Bomba1_2",
                "BombaSalida",
                "BombaPH0",
                "BombaPH1",
                "BombaPH2",
                "Bomba_Lipasa",
                "Bomba_Extracto_Biliar4",
                "Bomba_Extracto_Biliar2",
                "Bomba_Electrolitos",
                "Bomba_Vaciado_Estomago",
                "Bomba_Vaciado_Intestino",
                "MiControlPHEstomago",
                "MiControlPHIntestino",
                "MiControlPH0",
                "MiControlPH1",
                "MiControlPH2",
                "MiControlNivel0",
                "MiControlNivel1",
                "MiControlNivel2",
                "RESTART",
                "STOP_ESTOMAGO",
                "STOP_INTESTINO",
                "STOP_COLON",
                "STOP_SISTEMA"
            };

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
            StartPosition = FormStartPosition.CenterScreen;
            control = control_;
        }

        private void loadButton_Click(object sender, EventArgs e)
        {
            LoadFile();
        }

        private void LoadFile()
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Open actions File",
                Filter = "Digestor y Colon Action files|*.DigestorColon"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                comboBoxActions.Items.Clear();

                string Path = dialog.FileName;
                listActions = manageXML.LoadXML(Path, out titulo);
                fileName = dialog.FileName;

                labelFilename.Text = fileName;
                textBoxTitulo.Text = titulo;

                string content = File.ReadAllText(Path);
                richTextBox1.Text = content;
                UpdateGUI();
            }
        }


        private void UpdateGUI()
        {
            for (int i = 0; i < listActions.Count; i++)
            {
                comboBoxActions.Items.Add((i+1).ToString());
            }

            if (comboBoxActions.Items.Count > 0)
            {
                comboBoxActions.SelectedIndex = 0;
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            SaveFileDialog savefile = new SaveFileDialog();
            // set a default file name
            savefile.FileName = "unknown.DigestorColon";
            // set filters - this can be done in properties as well
            savefile.Filter = "Text files (*.DigestorColon)|*.DigestorColon|All files (*.*)|*.*";

            if (titulo?.Length > 0)
            {
                if (savefile.ShowDialog() == DialogResult.OK)
                {
                    string content = richTextBox1.Text;
                    listActions = manageXML.String2XML(content, out titulo);
                    manageXML.CreateXML(savefile.FileName, listActions, titulo);
                    labelFilename.Text = savefile.FileName;
                }
            }
            else
            {
                MessageBox.Show("El campo título es obligatorio", "Alerta");
            }
        }

        private void buttonChangeTitle_Click(object sender, EventArgs e)
        {
            titulo = textBoxTitulo.Text;
        }

        private void comboBoxActions_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectComboBoxAction(comboBoxActions.SelectedIndex);
        }

        private void SelectComboBoxAction(int selected)
        {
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

            actionModify.ID = int.Parse(textBoxID.Text);
            actionModify.time = int.Parse(textBoxTime.Text);
            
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
                        
            richTextBox1.Text = manageXML.Actions2String(listActions, titulo);
        }

        private void buttonInsert_Click(object sender, EventArgs e)
        {
            int selectedIndex = comboBoxActions.SelectedIndex;
            int actionId = selectedIndex + 2;
            int time = listActions[selectedIndex].time + 1;

            listActions.Insert(selectedIndex + 1, new Action(actionId, time, new List<Instruction>()));
            UpdateListActionsIDs();
            UpdateComboboxActions(++selectedIndex);
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            int selectedIndex = comboBoxActions.SelectedIndex;

            if (listActions.Count > 1)
            {
                listActions.RemoveAt(selectedIndex);
                UpdateListActionsIDs();
                UpdateComboboxActions(--selectedIndex < 0 ? 0 : selectedIndex);
            }
        }

        private void UpdateListActionsIDs()
        {
            for (int i = 0; i < listActions.Count; i++)
            {
                listActions[i].ID = i + 1;
            }
        }

        private void frmConfiguration_Load(object sender, EventArgs e)
        {
            listActions.Insert(0, new Action(1, 0, new List<Instruction>()));
            UpdateComboboxActions(0);
        }

        private void UpdateComboboxActions(int selectedIndex)
        {
            comboBoxActions.Items.Clear();
            UpdateGUI();
            comboBoxActions.SelectedIndex = selectedIndex;
        }
    }
}
