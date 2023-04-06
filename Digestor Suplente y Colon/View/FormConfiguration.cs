using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;

namespace Digestor_Suplente_y_Colon
{
    public partial class frmConfiguration : Form
    {
        public string Title { get; set; }

        public List<Action> Actions { get; set; } = new List<Action>();

        RecipesManager manageXML = new RecipesManager();
        public Control control;
        string fileName;

        private ComboBox DCB;
        private ComboBox ICB;

        private string CELL_TEXT_ERROR = "Celda incompleta";

        public frmConfiguration(Control control_)
        {
            InitializeComponent();

            List<string> devicesList = new List<string>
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

            List<string> actionsListAll = new List<string>
            {
                "Start",
                "Stop",
                "Set",
                "SetCaudal",
                "Temporizar",
                "STOP_INTESTINO",
                "STOP_ESTOMAGO",
                "STOP_COLON",
                "STOP_SISTEMA",
                "RESTART"
            };

            DCB = new ComboBox();
            foreach (string device in devicesList)
            {
                DCB.Items.Add(device);
            }
            ((DataGridViewComboBoxColumn)dataGridView1.Columns["Equipo"]).DataSource = DCB.Items;

            ICB = new ComboBox();
            foreach (string action in actionsListAll)
            {
                ICB.Items.Add(action);
            }
            ((DataGridViewComboBoxColumn)dataGridView1.Columns["Instruccion"]).DataSource = ICB.Items;

            // Make button1's dialog result OK.
            buttonOK.DialogResult = DialogResult.OK;
            // Make button2's dialog result Cancel.
            buttonNOK.DialogResult = DialogResult.Cancel;
            StartPosition = FormStartPosition.CenterScreen;
            control = control_;
        }

        private void UpdateListActionsIDs()
        {
            for (int i = 0; i < Actions.Count; i++)
            {
                Actions[i].ID = i + 1;
            }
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
                string title;
                Actions = manageXML.LoadXML(Path, out title);
                fileName = dialog.FileName;

                labelFilename.Text = fileName;
                Title = title;
                textBoxTitulo.Text = Title;

                string content = File.ReadAllText(Path);
                richTextBox1.Text = content;
                UpdateGUI();
            }
        }

        private void UpdateGUI()
        {
            for (int i = 0; i < Actions.Count; i++)
            {
                comboBoxActions.Items.Add((i + 1).ToString());
            }

            if (comboBoxActions.Items.Count > 0)
            {
                comboBoxActions.SelectedIndex = 0;
            }
        }

        private void SelectComboBoxAction(int selected)
        {
            textBoxID.Text = Actions[selected].ID.ToString();
            textBoxTime.Text = Actions[selected].time.ToString();

            dataGridView1.Rows.Clear();
            dataGridView1.Refresh();

            foreach (Instruction instrucciones in Actions[selected].instructions)
            {
                DataGridViewRow row = (DataGridViewRow)dataGridView1.Rows[0].Clone();
                row.Cells[0].Value = instrucciones.name;
                row.Cells[1].Value = instrucciones.action;
                row.Cells[2].Value = instrucciones.value;
                dataGridView1.Rows.Add(row);
            }
        }

        private void UpdateComboboxActions(int selectedIndex)
        {
            comboBoxActions.Items.Clear();
            UpdateGUI();
            comboBoxActions.SelectedIndex = selectedIndex;
        }

        private void ModifyXML()
        {
            try
            {
                Action actionModify = new Action();
                List<Instruction> instructions = new List<Instruction>();
                
                Title = textBoxTitulo.Text;

                actionModify.ID = int.Parse(textBoxID.Text);
                actionModify.time = int.Parse(textBoxTime.Text);

                int i = 0;
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (cell.Value == null || cell.Value.ToString().Length == 0)
                            {
                                cell.ErrorText = CELL_TEXT_ERROR;
                            }
                            else
                            {
                                cell.ErrorText = null;
                            }
                        }

                        if (!HasRowCellError(row))
                        {
                            Instruction instruction = new Instruction
                            {
                                ID = i,
                                name = row.Cells[0].Value.ToString(),
                                action = row.Cells[1].Value.ToString(),
                                value = row.Cells[2].Value.ToString()
                            };

                            instructions.Add(instruction);
                            i++;
                        }
                    }
                }

                actionModify.instructions = instructions;

                Actions[actionModify.ID - 1] = actionModify;

                richTextBox1.Text = manageXML.Actions2String(Actions, textBoxTitulo.Text);
            }
            catch
            { }
        }

        private void loadButton_Click(object sender, EventArgs e)
        {
            LoadFile();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            SaveFileDialog savefile = new SaveFileDialog();
            // set a default file name
            savefile.FileName = "unknown.DigestorColon";
            // set filters - this can be done in properties as well
            savefile.Filter = "Text files (*.DigestorColon)|*.DigestorColon|All files (*.*)|*.*";

            if (textBoxTitulo.Text?.Length > 0)
            {
                if (!HasDataGridViewError(dataGridView1))
                {
                    if (savefile.ShowDialog() == DialogResult.OK)
                    {
                        string content = richTextBox1.Text;
                        Actions = manageXML.String2XML(content, out string titulo);
                        manageXML.CreateXML(savefile.FileName, Actions, titulo);
                        labelFilename.Text = savefile.FileName;
                    }
                }
                else
                {
                    MessageBox.Show("No se puede guardar: alguna de las celdas contiene un error.", "Alerta");
                }
            }
            else
            {
                MessageBox.Show("El campo título es obligatorio.", "Alerta");
            }
        }

        private bool HasDataGridViewError(DataGridView dataGridView)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                return HasRowCellError(row);
            }
            return false;
        }

        private bool HasRowCellError(DataGridViewRow row)
        {
            foreach (DataGridViewCell cell in row.Cells)
            {
                if (cell.ErrorText?.Length > 0)
                    return true;
            }
            return false;
        }

        private void comboBoxActions_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectComboBoxAction(comboBoxActions.SelectedIndex);
        }

        private void buttonInsert_Click(object sender, EventArgs e)
        {
            int selectedIndex = comboBoxActions.SelectedIndex;
            int actionId = selectedIndex + 2;
            int time = Actions[selectedIndex].time + 1;

            Actions.Insert(selectedIndex + 1, new Action(actionId, time, new List<Instruction>()));
            UpdateListActionsIDs();
            UpdateComboboxActions(++selectedIndex);

            ModifyXML();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            int selectedIndex = comboBoxActions.SelectedIndex;

            if (Actions.Count > 1)
            {
                Actions.RemoveAt(selectedIndex);
                UpdateListActionsIDs();
                UpdateComboboxActions(--selectedIndex < 0 ? 0 : selectedIndex);
            }

            ModifyXML();
        }

        private void frmConfiguration_Load(object sender, EventArgs e)
        {
            Actions.Insert(0, new Action(1, 0, new List<Instruction>()));
            UpdateComboboxActions(0);
        }

        private void textBoxTitulo_TextChanged(object sender, EventArgs e)
        {
            richTextBox1.Text = manageXML.Actions2String(Actions, textBoxTitulo.Text);
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows[0].Cells[0].Value != null)
            {
                dataGridView1.CellValueChanged -= new DataGridViewCellEventHandler(dataGridView1_CellValueChanged);
                if (e.ColumnIndex == 0)
                {
                    dataGridView1.CurrentRow.Cells[1].Value = string.Empty;
                    dataGridView1.CurrentRow.Cells[2].Value = string.Empty;
                    dataGridView1.CurrentRow.Cells[2].ReadOnly = true;
                    switch (dataGridView1.CurrentRow.Cells[0].FormattedValue)
                    {
                        case "STOP_INTESTINO":
                        case "STOP_ESTOMAGO":
                        case "STOP_COLON":
                        case "STOP_SISTEMA":
                        case "RESTART":
                            dataGridView1.CurrentRow.Cells[1].Value = dataGridView1.CurrentRow.Cells[0].Value;
                            dataGridView1.CurrentRow.Cells[2].Value = dataGridView1.CurrentRow.Cells[0].Value;
                            dataGridView1.CurrentRow.Cells[1].ReadOnly = true;
                            break;
                        default:
                            dataGridView1.CurrentRow.Cells[1].ReadOnly = false;
                            break;
                    }
                }
                else if (e.ColumnIndex == 1)
                {
                    dataGridView1.CurrentRow.Cells[2].Value = string.Empty;
                    dataGridView1.CurrentRow.Cells[2].ReadOnly = true;
                    switch (dataGridView1.CurrentRow.Cells[1].FormattedValue)
                    {
                        case "Start":
                        case "Stop":
                            dataGridView1.CurrentRow.Cells[2].Value = dataGridView1.CurrentRow.Cells[1].Value;
                            break;
                        case "Set":
                        case "SetCaudal":
                        case "Temporizar":
                            dataGridView1.CurrentRow.Cells[2].ReadOnly = false;
                            break;
                        default:
                            dataGridView1.CurrentRow.Cells[1].Value = null;
                            dataGridView1.CurrentRow.Cells[2].Value = null;
                            break;
                    }
                }
                dataGridView1.CellValueChanged += new DataGridViewCellEventHandler(dataGridView1_CellValueChanged);
            }
           ModifyXML();
        }

        private void dataGridView1_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
            ModifyXML();
        }
    }
}
