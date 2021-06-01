using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;
using System.IO;


namespace WindowsFormsApplication1
{
    public partial class ConfiguracionSerial : Form
    {
        private delegate void DelegadoAcceso(string accion);
        
        public ConfiguracionSerial()
        {
            InitializeComponent();
        }
        private void AccesoForm(string accion)
        {            


            txtDatosRecibidos.Text = accion.ToString();
        }

        private void AccesoInterrupcion(string accion)
        {
            DelegadoAcceso var_DelegadoAcceso;
            var_DelegadoAcceso = new DelegadoAcceso(AccesoForm);
            object[]arg={accion};
            base.Invoke(var_DelegadoAcceso, arg);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string path = @"c:\AplicacionBascula\";
            btnConectar.Enabled = false;

            string line;
            int counter = 0;
            
            toolTip1.IsBalloon = true;
            toolTip1.SetToolTip(btnGuardarConf, "Guarda los parametros de configuración.");

            toolTip2.IsBalloon = true;
            toolTip2.SetToolTip(btnConectar, "Permite verificar la conexion del puerto con la báscula.");

            try
            {
                System.IO.StreamReader file = new System.IO.StreamReader(path + "configuracionserial.txt");

                while ((line = file.ReadLine()) != null)
                {
                    switch (counter)
                    {
                        case 0:
                            cboPuertos.Text = line;

                            break;
                        case 1:
                            cboBaudRate.Text = line;
                            break;
                        case 2:
                            cboDataBits.Text = line;
                            break;

                    }
                    counter++;
                }
                file.Close();
                SpPuertos.Parity = Parity.None;
                SpPuertos.StopBits = StopBits.One;
                SpPuertos.Handshake = Handshake.None;
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
            }
        }

        private void btnBuscarPuertos_Click(object sender, EventArgs e)
        {
            string[] Puertosdisponibles = SerialPort.GetPortNames();

            cboPuertos.Items.Clear();

            foreach (string puerto_simple in Puertosdisponibles)
            {
                cboPuertos.Items.Add(puerto_simple);
            }
            if (cboPuertos.Items.Count > 0)
            {
                cboPuertos.SelectedIndex = 0;
          
                btnConectar.Enabled = true;
            }
            else
            {
                MessageBox.Show("NINGÚN PUERTO DETECTADO");
                cboPuertos.Items.Clear();
                cboPuertos.Text = "                   ";
                btnConectar.Enabled = false;
                //btnEnviarDatos.Enabled = false;
            }
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnConectar.Text == "CONECTAR")
                {
                    SpPuertos.PortName  = cboPuertos.Text;
                    SpPuertos.BaudRate  = Int32.Parse(cboBaudRate.Text);
                    SpPuertos.DataBits  = Int32.Parse(cboDataBits.Text);
                    SpPuertos.Parity    = Parity.None;
                    SpPuertos.StopBits  = StopBits.One;
                    SpPuertos.Handshake = Handshake.None;

                    try
                    {
                        SpPuertos.Open();
                        lblStatus.Text = "CONEXIÓN EXITOSA";
                        btnConectar.Text = "DESCONECTAR";
                    }
                    catch (Exception exc)
                    {
                        MessageBox.Show(exc.Message.ToString());
                    }
                    
                }
                else if (btnConectar.Text == "DESCONECTAR")
                {
                    SpPuertos.Close();
                    btnConectar.Text = "CONECTAR";
                    lblStatus.Text = "DESCONEXIÓN EXITOSA";
                }
            }
            
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message.ToString());
            }
        }

        private void DatoRecibido(object sender, SerialDataReceivedEventArgs e)
        {
            AccesoInterrupcion(SpPuertos.ReadExisting());
        }

        private void btnGuardarConf_Click(object sender, EventArgs e)
        {
            string path = @"c:\AplicacionBascula\";

            if (SpPuertos.PortName != "")
            {
                try
                {
                    if (Directory.Exists(path))
                    {
                        lblStatus.Text = "YA EXISTE EL DIRECTORIO.";
                    }
                    else
                    {
                        DirectoryInfo di = Directory.CreateDirectory(path);
                    }

                    string[] lines = { cboPuertos.Text, Convert.ToString(SpPuertos.BaudRate), Convert.ToString(SpPuertos.DataBits), Convert.ToString(SpPuertos.Parity), Convert.ToString(SpPuertos.StopBits), Convert.ToString(SpPuertos.Handshake)};
                    System.IO.StreamWriter Archivo = new System.IO.StreamWriter(path + "configuracionserial.txt");
                    using (Archivo)
                    {
                        foreach (string line in lines)
                        Archivo.WriteLine(line);
                    }
                    Archivo.Close();
                    lblStatus.Text = "INFORMACIÓN ACTUALIZADA.";
                }
                catch (Exception ex)
                {
                    lblStatus.Text = ex.Message;
                }
            }
            else
                lblStatus.Text = "INGRESE LA INFORMACIÓN DEL PUERTO";
        }

        private void formClosing(object sender, FormClosingEventArgs e)
        {
            if (btnConectar.Text == "DESCONECTAR")
            {
                MessageBox.Show("DEBE CERRAR LA CONEXION SERIAL.");
                e.Cancel = true;
            }
        }
    }
}