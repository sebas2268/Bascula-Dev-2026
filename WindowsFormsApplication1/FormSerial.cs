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
    public partial class FormSerial : Form
    {
        private delegate void DelegadoAcceso(string accion);
        private string strBufferIn;
        private string strBufferOut;
        public static char estado;
        public static Int32 pesoBascula;
        public static Int32 pesoBasculaAnterior;

        public FormSerial()
        {
            InitializeComponent();
        }
        private void AccesoForm(string accion)
        {
            strBufferIn = accion;
            var a = accion.Replace("\r\n", "|").Replace("\n", "|").Replace("\r", "|");
            var b = a.Split(new char[] { '|' });

            if (b.Count() > 2)
            {
                txtDatosRecibidos.Text = b[2];
                pesoBascula = Convert.ToInt32(b[2]);

                //btnGuardar.Enabled = false;

                //Estado = 0, incio de la app. Lee el peso para subirlo al SIGA
                if (estado == '0')
                {
                    if (pesoBascula == 0)
                    {
                        btnGuardar.Enabled = false;
                        labelEstadosUsuario.Text = "E3 peso debe ser mayor a cero";
                    }
                    else
                    {
                        btnGuardar.Enabled = true;
                        labelEstadosUsuario.Text = "E0, leyendo peso de la bascula: " + pesoBascula;
                    }
                }

                //Estado = 1, luego de subir la información al SIGA, deben cambiar la caja, es decir pasar por cero
                if (estado == '1')
                {
                    if (pesoBascula == 0)
                    {
                        estado = '2';
                        labelEstadosUsuario.Text = "E2, no hay caja sobre la bascula.";
                    }
                    else
                        labelEstadosUsuario.Text = "E1, esperando una nueva caja.";
                }

                if (estado == '2')
                {
                    if (pesoBascula == 0)
                        labelEstadosUsuario.Text = "E2, no hay caja sobre la bascula.";
                    else
                    {
                        estado = '3';
                        labelEstadosUsuario.Text = "E3, Leyendo peso de la caja.";
                    }
                }

                if (estado == '3')
                    if (pesoBascula == 0)
                    {
                        btnGuardar.Enabled = false;
                        labelEstadosUsuario.Text = "E3 peso debe ser mayor a cero.";
                    }
                    else
                    {
                        if (pesoBasculaAnterior == pesoBascula)
                        {
                            labelEstadosUsuario.Text = "E3, la caja anterior y la actual pesan lo mismo, debe cambiar la caja.";
                            btnGuardar.Enabled = false;
                        }
                        else
                        {
                            btnGuardar.Enabled = true;
                            labelEstadosUsuario.Text = "E3, leyendo peso de la bascula: " + pesoBascula;
                        }
                    }

                //var t = Task.Run(async delegate
                //{
                //    await Task.Delay(1000);
                //    return 500;
                //});
                //t.Wait();

            }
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
            btnConectar.Enabled = false;
            btnGuardar.Enabled = true;
            estado = '0';
            strBufferIn = "";
            strBufferOut = "";

            string line;
            int counter = 0;
           
            toolTip1.IsBalloon = true;
            toolTip1.SetToolTip(btnGuardar, "Guarda los parametros de configuración.");


            toolTip2.IsBalloon = true;
            toolTip2.SetToolTip(btnConectar, "Permite verificar la conexion del puerto con la báscula.");

            try
            {
                System.IO.StreamReader file = new System.IO.StreamReader(@"C:\configuracionserial.txt");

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

            }
            catch { } 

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
                MessageBox.Show("Ningun Puerto detectado");
                cboPuertos.Items.Clear();
                cboPuertos.Text = "                   ";
                strBufferIn = "";
                strBufferOut = "";
                btnConectar.Enabled = false;
                //btnEnviarDatos.Enabled = false;
            }

            //Crea carpeta pra guardar archivos
            /*string serial = Application.StartupPath + @"\Serial";

                try
                {
                     if(Directory.Exists(serial))
	                {
	                MessageBox.Show("Carpeta existe");
                }
                else{
	                MessageBox.Show("carpeta no existe");
	                Directory.CreateDirectory(serial);
                }
                }
                catch(Exception ex)
                {
                    
                    }*/

        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnConectar.Text == "CONECTAR")
                {
                    SpPuertos.BaudRate = Int32.Parse(cboBaudRate.Text);
                    SpPuertos.DataBits = Int32.Parse(cboDataBits.Text);
                    SpPuertos.Parity =Parity.None;
                    SpPuertos.StopBits = StopBits.One;
                    SpPuertos.Handshake =  Handshake.None;
                    SpPuertos.PortName = cboPuertos.Text;
                    lblStatus.Text="CONEXIÓN EXITOSA";

                    try
                    {
                        SpPuertos.Open();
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
                        }
            }
            
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message.ToString());
            }
        }

        private void DatoRecibido(object sender, SerialDataReceivedEventArgs e)
        {
            //string Data_in = SpPuertos.ReadExisting();
           // MessageBox.Show(Data_in);
            //txtDatosRecibidos.Text = Data_in;
            AccesoInterrupcion(SpPuertos.ReadExisting());
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            estado = '1';
            btnGuardar.Enabled = false;
            pesoBasculaAnterior = pesoBascula;

            //bool ciclo = true;
            //Int32 c = Convert.ToInt32(txtDatosRecibidos.Text);
            //SpPuertos.PortName = "COM4";
            //SpPuertos.Open();

            //while (ciclo)
            //{
            //    //var a = SpPuertos.ReadExisting().Replace("\r\n", "|").Replace("\n", "|").Replace("\r", "|");

            //        c = Convert.ToInt32(txtDatosRecibidos.Text);

            //        if (Convert.ToInt32(c) == 0 && estado == '1')
            //        {
            //            label3.Text = "No hay caja en la bascula";
            //            estado = '2';
            //        }

            //        if (Convert.ToInt32(c) > 0 && estado == '2')
            //        {
            //            label3.Text = "Leyendo peso de la caja...";
            //            estado = '3';
            //        ciclo = false;
            //        }

            //        label3.Text = "Estado: " + estado + " Peso: " + c;


            //    var t = Task.Run(async delegate
            //    {
            //        await Task.Delay(1000);
            //        return 500;
            //    });
            //    t.Wait();

            //}

            //(SpPuertos.Parity = Parity.None).ToString();

            //string Baud = cboBaudRate.Text;
            //string Bits=cboDataBits.Text;

            //string[] lines = { cboPuertos.Text, cboBaudRate.Text, cboDataBits.Text };
            //System.IO.StreamWriter Archivo = new System.IO.StreamWriter(@"C:\configuracionserial.txt");
            //Archivo.Close();
            //using (StreamWriter outputFile = new StreamWriter(Path.Combine(@"C:\", "configuracionserial.txt")))
            //{
            //    foreach (string line in lines)
            //        outputFile.WriteLine(line);
            //}
        }


    }
       
}