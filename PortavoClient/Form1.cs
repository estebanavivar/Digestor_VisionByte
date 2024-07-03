using Digestor_Suplente_y_Colon;
using System;
using System.Windows.Forms;

namespace PortavoClient
{
    public partial class Form1 : Form
    {
        private readonly Timer timer = new Timer();

        public Form1()
        {
            InitializeComponent();

            IISManager manager = new IISManager();
            manager.ReiniciarIIS();

            timer.Tick += Timer_Tick;
        }

        public void Iniciar()
        {
            btnIniciar_Click(null, null);
            System.Threading.Thread.Sleep(5000);
            btnListadoDispositivos_Click(null, null);
            System.Threading.Thread.Sleep(5000);
            btnConectar_Click(null, null);
            System.Threading.Thread.Sleep(5000);
            btnIniciarTimer_Click(null, null);
        }

        private async void btnIniciar_Click(object sender, EventArgs e)
        {
            var res = await RestHelper.GetAsync<bool>("init?to=100&trial=1");
            txtRespIniciar.Text = res.ToString();
        }

        private async void btnNumeroDispositivos_Click(object sender, EventArgs e)
        {
            var res = await RestHelper.GetAsync<int>("getNumDevices");
            txtRespNumeroDispositivos.Text = res.ToString();
        }

        private async void btnListadoDispositivos_Click(object sender, EventArgs e)
        {
            var res = await RestHelper.GetAsync<string[]>("detectSensors1");
            txtListadoDispositivos.Text = string.Join(", ", res);
        }

        private async void btnConectar_Click(object sender, EventArgs e)
        {
            int resp = 0;
            
            resp = await RestHelper.GetAsync<byte>("connect?serialNumber=" + txtSerialDispositivo1.Text);
            txtHandleDispositivo1.Text = resp.ToString();

            resp = await RestHelper.GetAsync<byte>("connect?serialNumber=" + txtSerialDispositivo2.Text);
            txtHandleDispositivo2.Text = resp.ToString();

            resp = await RestHelper.GetAsync<byte>("connect?serialNumber=" + txtSerialDispositivo3.Text);
            txtHandleDispositivo3.Text = resp.ToString();

            resp = await RestHelper.GetAsync<byte>("connect?serialNumber=" + txtSerialDispositivo4.Text);
            txtHandleDispositivo4.Text = resp.ToString();

            resp = await RestHelper.GetAsync<byte>("connect?serialNumber=" + txtSerialDispositivo5.Text);
            txtHandleDispositivo5.Text = resp.ToString();
        }

        private async void btnDesconectar_Click(object sender, EventArgs e)
        {
            int resp = -1;

            resp = await RestHelper.GetAsync<int>("disconnect?handledev=" + txtHandleDispositivo1.Text);
            txtResDes1.Text = resp.ToString();

            resp = await RestHelper.GetAsync<int>("disconnect?handledev=" + txtHandleDispositivo2.Text);
            txtResDes2.Text = resp.ToString();

            resp = await RestHelper.GetAsync<int>("disconnect?handledev=" + txtHandleDispositivo3.Text);
            txtResDes3.Text = resp.ToString();

            resp = await RestHelper.GetAsync<int>("disconnect?handledev=" + txtHandleDispositivo4.Text);
            txtResDes4.Text = resp.ToString();

            resp = await RestHelper.GetAsync<int>("disconnect?handledev=" + txtHandleDispositivo5.Text);
            txtResDes5.Text = resp.ToString();
        }

        private void btnIniciarTimer_Click(object sender, EventArgs e)
        {
            timer.Interval = (int)nudSegundos.Value * 1000;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            EnviarSolicitud1();
            EnviarSolicitud2();
            EnviarSolicitud3();
            EnviarSolicitud4();
            EnviarSolicitud5();
        }

        private async void EnviarSolicitud1()
        {
            var response = await RestHelper.GetAsync<SensorResponse>("readSensorPH?handledev=" + txtHandleDispositivo1.Text);
            if (response.StatusReading == 0)
            {
                txtResultados1.AppendText(response.Value.ToString() + Environment.NewLine);
            }
            else
            {
                txtResultados1.AppendText("No se puede leer el PHmetro ");
            }
        }
        private async void EnviarSolicitud2()
        {
            var response = await RestHelper.GetAsync<SensorResponse>("readSensorPH?handledev=" + txtHandleDispositivo2.Text);
            if (response.StatusReading == 0)
            {
                txtResultados2.AppendText(response.Value.ToString() + Environment.NewLine);
            }
            else
            {
                txtResultados2.AppendText("No se puede leer el PHmetro ");
            }
        }
        private async void EnviarSolicitud3()
        {
            var response = await RestHelper.GetAsync<SensorResponse>("readSensorPH?handledev=" + txtHandleDispositivo3.Text);
            if (response.StatusReading == 0)
            {
                txtResultados3.AppendText(response.Value.ToString() + Environment.NewLine);
            }
            else
            {
                txtResultados3.AppendText("No se puede leer el PHmetro ");
            }
        }
        private async void EnviarSolicitud4()
        {
            var response = await RestHelper.GetAsync<SensorResponse>("readSensorPH?handledev=" + txtHandleDispositivo4.Text);
            if (response.StatusReading == 0)
            {
                txtResultados4.AppendText(response.Value.ToString() + Environment.NewLine);
            }
            else
            {
                txtResultados4.AppendText("No se puede leer el PHmetro ");
            }
        }
        private async void EnviarSolicitud5()
        {
            var response = await RestHelper.GetAsync<SensorResponse>("readSensorPH?handledev=" + txtHandleDispositivo5.Text);
            if (response.StatusReading == 0)
            {
                txtResultados5.AppendText(response.Value.ToString() + Environment.NewLine);
            }
            else
            {
                txtResultados5.AppendText("No se puede leer el PHmetro ");
            }
        }

        private void btnPausarTimer_Click(object sender, EventArgs e)
        {
            // Detener el Timer cuando se presiona el botón
            timer.Stop();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer.Stop();
            System.Threading.Thread.Sleep(5000);
            btnDesconectar_Click(sender, e);
            System.Threading.Thread.Sleep(5000);
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            IISManager manager = new IISManager();
            manager.ReiniciarIIS();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Iniciar();
        }
    }

    public class SensorResponse
    {
        public byte StatusReading { get; set; }
        public double Value { get; set; }
    }
}
