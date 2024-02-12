using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using System.Globalization;

namespace Digestor_Suplente_y_Colon
{
    public partial class frmRecipeConfig : Form
    {
        public Recipe Recipe { get; set; }
        private Logger RecipeLogger { get; set; }


        RecipesManager recipeManager = new RecipesManager();
        public Control control;
        string fileName;

        private ComboBox DCB;
        private ComboBox ICB;

        private string CELL_TEXT_ERROR = "Celda incompleta";

        public frmRecipeConfig(Control control_)
        {
            InitializeComponent();

            Recipe = new Recipe();
            RecipeLogger = new Logger(@"C:\AINIA\Logs", "RecipeLogger", new string[] {"Date", "Filename", "Title", "Instruction", "Row"});

            DCB = new ComboBox();

            DCB.Items.AddRange(Config.ConvertStructToObjects(new Config.Devices()));
            ((DataGridViewComboBoxColumn)dataGridView1.Columns["Equipo"]).DataSource = DCB.Items;

            ICB = new ComboBox();
            ICB.Items.AddRange(Config.ConvertStructToObjects(new Config.Actions()));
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
            for (int i = 0; i < Recipe.Actions.Count; i++)
            {
                Recipe.Actions[i].ID = i + 1;
            }
        }

        private void LoadJSONFile()
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Open actions File",
                Filter = "Digestor y Colon Action files|*.DigestorColon"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string Path = dialog.FileName;
                    Recipe = recipeManager.LoadJSON(Path);

                    comboBoxActions.Items.Clear();

                    fileName = dialog.FileName;

                    labelFilename.Text = fileName;
                    textBoxTitulo.Text = Recipe.Title;

                    string content = File.ReadAllText(Path);
                    richTextBox1.Text = content;
                    UpdateGUI();

                }
                catch
                {
                    MessageBox.Show("No se ha podido cargar la receta: receta no compatible.", "Error");
                }
            }
        }

        private void UpdateGUI()
        {
            for (int i = 0; i < Recipe.Actions.Count; i++)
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
            dataGridView1.Rows.Clear();
            dataGridView1.Refresh();

            foreach (Instruction instrucciones in Recipe.Actions[selected].instructions)
            {
                DataGridViewRow row = (DataGridViewRow)dataGridView1.Rows[0].Clone();
                row.Cells[0].Value = instrucciones.name;
                row.Cells[1].Value = instrucciones.action;
                row.Cells[2].Value = instrucciones.value;
                dataGridView1.Rows.Add(row);
            }

            textBoxID.Text = Recipe.Actions[selected].ID.ToString();
            textBoxTime.Text = Recipe.Actions[selected].time.ToString(CultureInfo.InvariantCulture);
        }

        private void UpdateComboboxActions(int selectedIndex)
        {
            comboBoxActions.Items.Clear();
            UpdateGUI();
            comboBoxActions.SelectedIndex = selectedIndex;
        }

        private void ModifyTextBox()
        {
            try
            {
                if (Recipe == null)
                {
                    return;
                }
                Recipe.Title = textBoxTitulo.Text;
                
                Action actionModify = new Action();
                List<Instruction> instructions = new List<Instruction>();


                actionModify.ID = int.Parse(textBoxID.Text);
                actionModify.time = Double.Parse(textBoxTime.Text, CultureInfo.InvariantCulture);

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

                Recipe.Actions[actionModify.ID - 1] = actionModify;

                richTextBox1.Text = Recipe.ToString();
            }
            catch
            { }
        }

        private void loadButton_Click(object sender, EventArgs e)
        {
            LoadJSONFile();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            SaveJSON();
        }

        private void SaveJSON()
        {
            SaveFileDialog savefile = new SaveFileDialog();
            // set a default file name
            savefile.FileName = "unknown";
            // set filters - this can be done in properties as well
            savefile.Filter = "Text files (*.DigestorColon)|*.DigestorColon|All files (*.*)|*.*";

            if (textBoxTitulo.Text?.Length > 0)
            {
                if (!HasDataGridViewError(dataGridView1))
                {
                    try
                    {
                        if (savefile.ShowDialog() == DialogResult.OK)
                        {
                            recipeManager.CreateJSON(Recipe, savefile.FileName);
                            labelFilename.Text = savefile.FileName;
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Ha ocurrido un error mientras se guardaba la receta.", "Error");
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
            double time = Recipe.Actions[selectedIndex].time + 1;

            Recipe.Actions.Insert(selectedIndex + 1, new Action(actionId, time, new List<Instruction>()));
            UpdateListActionsIDs();
            UpdateComboboxActions(++selectedIndex);

            ModifyTextBox();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            int selectedIndex = comboBoxActions.SelectedIndex;

            if (Recipe.Actions.Count > 1)
            {
                Recipe.Actions.RemoveAt(selectedIndex);
                UpdateListActionsIDs();
                UpdateComboboxActions(--selectedIndex < 0 ? 0 : selectedIndex);
            }

            ModifyTextBox();
        }

        private void frmConfiguration_Load(object sender, EventArgs e)
        {
            Recipe.Actions.Insert(0, new Action(1, 0, new List<Instruction>()));
            UpdateComboboxActions(0);
        }

        private void textBoxTitulo_TextChanged(object sender, EventArgs e)
        {
            Recipe.Title = textBoxTitulo.Text;
            richTextBox1.Text = Recipe.ToString();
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
                        case Config.Devices.STOP_INTESTINO:
                        case Config.Devices.STOP_ESTOMAGO:
                        case Config.Devices.STOP_COLON:
                        case Config.Devices.STOP_SISTEMA:
                        case Config.Devices.RESTART:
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
                        case Config.Actions.Start:
                        case Config.Actions.Stop:
                            dataGridView1.CurrentRow.Cells[2].Value = dataGridView1.CurrentRow.Cells[1].Value;
                            break;
                        case Config.Actions.Set:
                        case Config.Actions.SetCaudal:
                        case Config.Actions.Timer:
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
           ModifyTextBox();
        }

        private void dataGridView1_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
            ModifyTextBox();
        }

        private void textBoxTime_TextChanged(object sender, EventArgs e)
        {
            ModifyTextBox();
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            RecipeLogger.AppendLineaRegistro(new string[] { DateTime.Now.ToString(), labelFilename.Text, Recipe.Title, textBoxID.Text, e.RowIndex.ToString() });
        }

        private void dataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.Control.KeyPress -= new KeyPressEventHandler(Column1_KeyPress);
            if (dataGridView1.CurrentCell.ColumnIndex == 2) //Desired Column
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress += new KeyPressEventHandler(Column1_KeyPress);
                }
            }
        }

        private void Column1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.')
            {
                if ((sender as TextBox).Text.IndexOf('.') > -1)
                    e.Handled = true;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2)
            {
                switch (dataGridView1.CurrentRow.Cells[1].FormattedValue)
                {
                    case Config.Actions.Set:
                    case Config.Actions.SetCaudal:
                    case Config.Actions.Timer:
                        dataGridView1.CurrentRow.Cells[2].ReadOnly = false;
                        break;
                    default:
                        break;
                }
            }
        }

        private void textBoxTime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
            (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if (e.KeyChar == '.')
            {
                if ((sender as TextBox).Text.IndexOf('.') > -1)
                    e.Handled = true;
            }
        }
    }
}
