using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.IO;
using System.IO.Ports;
using System.Security.Principal;
using System.Threading;
using System.Data.Odbc;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Net.NetworkInformation;

namespace WindowsFormsApplication1
{
    public partial class Bascula_Ppal : Form
    {
        private delegate void DelegadoAcceso(string accion);
        public static char estado;
        public static string pesoBasculaSAP = "0.0";
        public static double pesoBascula = 0.0;
        public static double pesoBasculaAnterior = 0.0;
        public static double pesoBasculaAuto = 0.0;
        public static int contadorCicloAuto = 0;
        public static int totalCajas = 0;
        public Boolean auto_man = false;
        public Boolean peso_en_sap = false;

        public static class FlashWindow
        {
            [DllImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.Bool)]
            private static extern bool FlashWindowEx(ref FLASHWINFO pwfi);

            [StructLayout(LayoutKind.Sequential)]
            private struct FLASHWINFO
            {
                /// <summary>
                /// The size of the structure in bytes.
                /// </summary>
                public uint cbSize;
                /// <summary>
                /// A Handle to the Window to be Flashed. The window can be either opened or minimized.
                /// </summary>
                public IntPtr hwnd;
                /// <summary>
                /// The Flash Status.
                /// </summary>
                public uint dwFlags;
                /// <summary>
                /// The number of times to Flash the window.
                /// </summary>
                public uint uCount;
                /// <summary>
                /// The rate at which the Window is to be flashed, in milliseconds. If Zero, the function uses the default cursor blink rate.
                /// </summary>
                public uint dwTimeout;
            }

            /// <summary>
            /// Stop flashing. The system restores the window to its original stae.
            /// </summary>
            public const uint FLASHW_STOP = 0;

            /// <summary>
            /// Flash the window caption.
            /// </summary>
            public const uint FLASHW_CAPTION = 1;

            /// <summary>
            /// Flash the taskbar button.
            /// </summary>
            public const uint FLASHW_TRAY = 2;

            /// <summary>
            /// Flash both the window caption and taskbar button.
            /// This is equivalent to setting the FLASHW_CAPTION | FLASHW_TRAY flags.
            /// </summary>
            public const uint FLASHW_ALL = 3;

            /// <summary>
            /// Flash continuously, until the FLASHW_STOP flag is set.
            /// </summary>
            public const uint FLASHW_TIMER = 4;

            /// <summary>
            /// Flash continuously until the window comes to the foreground.
            /// </summary>
            public const uint FLASHW_TIMERNOFG = 12;


            /// <summary>
            /// Flash the spacified Window (Form) until it recieves focus.
            /// </summary>
            /// <param name="form">The Form (Window) to Flash.</param>
            /// <returns></returns>
            public static bool Flash(System.Windows.Forms.Form form)
            {
                // Make sure we're running under Windows 2000 or later
                if (Win2000OrLater)
                {
                    FLASHWINFO fi = Create_FLASHWINFO(form.Handle, FLASHW_ALL | FLASHW_TIMERNOFG, uint.MaxValue, 0);
                    return FlashWindowEx(ref fi);
                }
                return false;
            }

            private static FLASHWINFO Create_FLASHWINFO(IntPtr handle, uint flags, uint count, uint timeout)
            {
                FLASHWINFO fi = new FLASHWINFO();
                fi.cbSize = Convert.ToUInt32(Marshal.SizeOf(fi));
                fi.hwnd = handle;
                fi.dwFlags = flags;
                fi.uCount = count;
                fi.dwTimeout = timeout;
                return fi;
            }

            /// <summary>
            /// Flash the specified Window (form) for the specified number of times
            /// </summary>
            /// <param name="form">The Form (Window) to Flash.</param>
            /// <param name="count">The number of times to Flash.</param>
            /// <returns></returns>
            public static bool Flash(System.Windows.Forms.Form form, uint count)
            {
                if (Win2000OrLater)
                {
                    FLASHWINFO fi = Create_FLASHWINFO(form.Handle, FLASHW_ALL, count, 0);
                    return FlashWindowEx(ref fi);
                }
                return false;
            }

            /// <summary>
            /// Start Flashing the specified Window (form)
            /// </summary>
            /// <param name="form">The Form (Window) to Flash.</param>
            /// <returns></returns>
            public static bool Start(System.Windows.Forms.Form form)
            {
                if (Win2000OrLater)
                {
                    FLASHWINFO fi = Create_FLASHWINFO(form.Handle, FLASHW_ALL, uint.MaxValue, 0);
                    return FlashWindowEx(ref fi);
                }
                return false;
            }

            /// <summary>
            /// Stop Flashing the specified Window (form)
            /// </summary>
            /// <param name="form"></param>
            /// <returns></returns>
            public static bool Stop(System.Windows.Forms.Form form)
            {
                if (Win2000OrLater)
                {
                    FLASHWINFO fi = Create_FLASHWINFO(form.Handle, FLASHW_STOP, uint.MaxValue, 0);
                    return FlashWindowEx(ref fi);
                }
                return false;
            }

            /// <summary>
            /// A boolean value indicating whether the application is running on Windows 2000 or later.
            /// </summary>
            private static bool Win2000OrLater
            {
                get { return System.Environment.OSVersion.Version.Major >= 5; }
            }
        }
        /*public void guardar()
        {
            labelEstadosUsuario.Text = "";
            pesoBasculaAnterior = pesoBascula;
            lblPesoAnterior.Text = Convert.ToString("Peso anterior: " + pesoBascula + " Kg");
            string path = @"c:\AplicacionBascula\";
            string cmdTexto = "";
            string server = "";
            string user = "";
            string pass = "";

            int counter = 0;
            string line;

            System.IO.StreamReader file = new System.IO.StreamReader(path + "credencialesAplicacionBascula.txt");
            while ((line = file.ReadLine()) != null)
            {
                switch (counter)
                {
                    case 0:
                        server = line;
                        break;

                    case 1:
                        lblUsuario.Text = line;
                        user = line;
                        break;

                    case 2:
                        pass = line;
                        break;
                }
                counter++;
            }
            file.Close();

            OdbcConnection conexionBDODBC = new OdbcConnection("dsn=" + server + ";UID = " + user + ";PWD = " + pass);

            try
            {
                conexionBDODBC.Open();
                box_sap_ok.Visible = true;
                box_sap_bad.Visible = false;
            }
            catch
            {
                box_sap_ok.Visible = false;
                box_sap_bad.Visible = true;
            }

            try
            {
                OdbcCommand cmd = conexionBDODBC.CreateCommand();
                DataSet ds = new DataSet();

                //PASO1: Validar si ya está el registro en SAP
                OdbcDataAdapter da = new OdbcDataAdapter("SELECT * FROM produccion.usba_usubasc WHERE usbac_usuario = '" + lblUsuario.Text + "'", conexionBDODBC);
                da.Fill(ds);

                DataTable dt = new DataTable();
                dt = ds.Tables[0];

                switch (estado)
                {
                    //Estado = 0, permite insert y update 
                    case '0':
                        if (dt.Rows.Count == 0)
                        {
                            totalCajas = totalCajas + 1;
                            lblcajas.Text = totalCajas.ToString();
                            
                            cmd.CommandText = "INSERT INTO produccion.usba_usubasc (usbac_usuario, usbac_kilos) VALUES ('" + lblUsuario.Text + "','" + pesoBasculaSAP + "' )";
                            cmdTexto = cmd.CommandText;
                        }
                        else
                        {
                            //cmd.CommandText = "UPDATE produccion.usba_usubasc SET usbac_kilos = " + pesoBasculaSAP + " WHERE usbac_usuario = '" + lblUsuario.Text + "'";
                            cmd.CommandText = "UPDATE produccion.usba_usubasc SET usbac_kilos = '" + pesoBasculaSAP + "' WHERE usbac_usuario = '" + lblUsuario.Text + "'";
                            cmdTexto = cmd.CommandText;
                        }
                        cmd.ExecuteReader();
                        estado = '1';
                        break;

                    //Estado = 1, solo permite update (para garantizar el ciclo de pesado de cajas)
                    case '1':
                        if (dt.Rows.Count > 0)
                        {
                            cmd.CommandText = "UPDATE produccion.usba_usubasc SET usbac_kilos = '" + pesoBasculaSAP + "' WHERE usbac_usuario = '" + lblUsuario.Text + "'";
                            cmd.ExecuteReader();
                            estado = '1';
                            cmdTexto = cmd.CommandText;
                        }
                        else
                            labelEstadosUsuario.Text = "YA SE GUARDO LA CAJA EN SAP, DEBE COLOCAR UNA NUEVA.";
                        break;

                    case '2':
                        labelEstadosUsuario.Text = "ESPERANDO CAJA.";
                        break;

                    case '3':
                        if (dt.Rows.Count == 0)
                        {
                            totalCajas = totalCajas + 1;
                            lblcajas.Text = totalCajas.ToString(); 
                            cmd.CommandText = "INSERT INTO produccion.usba_usubasc (usbac_usuario, usbac_kilos) VALUES ('" + lblUsuario.Text + "','" + pesoBasculaSAP + "' )";
                            cmdTexto = cmd.CommandText;
                        }
                        else
                        {
                            cmd.CommandText = "UPDATE produccion.usba_usubasc SET usbac_kilos = '" + pesoBasculaSAP + "' WHERE usbac_usuario = '" + lblUsuario.Text + "'";
                            cmdTexto = cmd.CommandText;
                        }
                        cmd.ExecuteReader();
                        estado = '1';
                        break;
                }
                
                string nombreArchivo = "LogsPeso_" + DateTime.Now.Year + "_" + DateTime.Now.Month + "_" + DateTime.Now.Day + ".txt";
                if (Directory.Exists(path) == false)
                {
                    DirectoryInfo di = Directory.CreateDirectory(path);
                }
                if (File.Exists(path + nombreArchivo) == false)
                {
                    FileStream fs = File.Create(path + file);
                    fs.Close();
                }

                StreamWriter Archivo = File.AppendText(path + nombreArchivo);
                Archivo.WriteLine("Fecha: " + DateTime.Now + ", estado: " + estado + ", " + cmdTexto);
                Archivo.Close();
            }
            catch (Exception ex)
            {
                string nombreArchivo = "LogsErrorPeso_" + DateTime.Now.Year + "_" + DateTime.Now.Month + "_" + DateTime.Now.Day + ".txt";
                if (Directory.Exists(path) == false)
                {
                    DirectoryInfo di = Directory.CreateDirectory(path);
                }
                if (File.Exists(path + nombreArchivo) == false)
                {
                    FileStream fs = File.Create(path + file);
                    fs.Close();
                }

                StreamWriter Archivo = File.AppendText(path + nombreArchivo);
                Archivo.WriteLine("Fecha: " + DateTime.Now + ", estado: " + estado + ", " + cmdTexto + " " + ex.Message);
                Archivo.Close();

                labelEstadosUsuario.Text = ex.Message;
            }
            finally
            {
                conexionBDODBC.Close();
            }
        }*/


        private void GuardarPesoReferencia(object sender, EventArgs e)
        {
            string operacion_IU = "";
            string mensaje = "";
            string codigo = "";
            string idPeticion = "";
            string numeroOrden = "";
            int orden = 0;
            Boolean flagOrder = false;

            if (txt_numeroOrden.Text.Equals(""))
            {
                labelEstadosUsuario.Text = $"Por favor verificar el número de la orden";
                return;
            }
            else if (txt_numeroOrden.Text.Length != 8 && txt_numeroOrden.Text.Length != 9)
            {
                labelEstadosUsuario.Text = $"La orden {txt_numeroOrden.Text} debe tener 8 o 9 digitos.";
                return;
            }

            try {
                orden = int.Parse(txt_numeroOrden.Text);
                if(orden > 0)
                    flagOrder = true;
                else
                    labelEstadosUsuario.Text = $"Por favor verificar el número de la orden: {txt_numeroOrden.Text}";
            }
            catch (FormatException ex)
            {
                labelEstadosUsuario.Text = $"Por favor verificar el número de la orden: {txt_numeroOrden.Text}";
                flagOrder = false;
            }

            //TODO
            //pesoBascula = 60;
            if (flagOrder && pesoBascula > 0)
            {
                numeroOrden = txt_numeroOrden.Text;
                operacion_IU = "I";

                GUARDAR_PESO_REFERENCIA_SAP(operacion_IU, numeroOrden, out mensaje, out codigo, out idPeticion);
                labelEstadosUsuario.Text = "Mensaje SAP: " + mensaje + ", código: " + codigo + ", id petición: " + idPeticion;
            }
        }

        public void GUARDAR_PESO_REFERENCIA_SAP(string operacion_IU, string numeroOrden, out string mensaje, out string codigo, out string idPeticion)
        {

            string path = @"c:\AplicacionBascula\";
            string line;
            int counter = 1;
            string SAP_usuarioSAP = "";
            string SAP_direccionIP = "";
            string SAP_operacionWeb = "";
            string SAP_AppPeticion = "";
            string SAP_idBascula = "";
            string SAP_centro = "";
            string SAP_usuarioLogin = "";
            string SAP_contraseña = "";

            try
            {
                System.IO.StreamReader file = new System.IO.StreamReader(path + "configuracionSAP.txt");

                while ((line = file.ReadLine()) != null)
                {
                    switch (counter)
                    {
                        case 1:
                            SAP_usuarioSAP = line;
                            break;
                        case 2:
                            SAP_direccionIP = line;
                            break;
                        case 3:
                            SAP_operacionWeb = line;
                            break;
                        case 4:
                            SAP_AppPeticion = line;
                            break;
                        case 5:
                            SAP_idBascula = line;
                            break;
                        case 6:
                            SAP_centro = line;
                            break;
                        case 7:
                            SAP_usuarioLogin = line;
                            break;
                        case 8:
                            SAP_contraseña = line;
                            break;
                    }
                    counter++;
                }
                file.Close();
            }
            catch (Exception ex)
            {
                labelEstadosUsuario.Text = ex.Message;
            }
            
            PesoReferenciaOrden.enviarPesoOrdenRequest WS_request = new PesoReferenciaOrden.enviarPesoOrdenRequest();
            PesoReferenciaOrden.Auditoria Auditoria = new PesoReferenciaOrden.Auditoria();
            PesoReferenciaOrden.BasculaOrden basculaOrden = new PesoReferenciaOrden.BasculaOrden();
            PesoReferenciaOrden.wsPesoBasculaOrden_OutClient consumoWS = new PesoReferenciaOrden.wsPesoBasculaOrden_OutClient();


            // agrego los datos de credenciales
            consumoWS.ClientCredentials.UserName.UserName = SAP_usuarioLogin;
            consumoWS.ClientCredentials.UserName.Password = SAP_contraseña;

            using (OperationContextScope scope = new OperationContextScope(consumoWS.InnerChannel))
            {
                var httpRequestProperty = new HttpRequestMessageProperty();
                httpRequestProperty.Headers[System.Net.HttpRequestHeader.Authorization] = "Basic " +
                             Convert.ToBase64String(Encoding.ASCII.GetBytes(consumoWS.ClientCredentials.UserName.UserName + ":" +
                             consumoWS.ClientCredentials.UserName.Password));
                OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = httpRequestProperty;


                //// llenar datos de auditoria
                Auditoria.idPeticion = 1;
                Auditoria.usuario = SAP_usuarioSAP;
                Auditoria.direccionIp = SAP_direccionIP;
                Auditoria.fechaHoraPeticion = DateTime.Now.Date;
                Auditoria.operacionWeb = SAP_operacionWeb;
                Auditoria.aplicativoPeticion = "idBascula " + SAP_idBascula;

                ////parametros
                basculaOrden.orden_Interna = numeroOrden;
                basculaOrden.centro = SAP_centro;
                basculaOrden.usuario_login = SAP_usuarioSAP;

                //basculaOrden.peso = "60";   //TODO
                basculaOrden.peso = pesoBasculaSAP;
                basculaOrden.bascula = SAP_idBascula;
                basculaOrden.operacion = operacion_IU;


                //// adicionar informacion al Request
                WS_request.auditoria = Auditoria;
                WS_request.parametros = basculaOrden;
                WS_request.auditoria.usuario = SAP_usuarioSAP;

                //// ejecutar metodo enviar ////
                var request = consumoWS.enviarPeso(WS_request);
                mensaje = request.mensaje.mensaje;
                codigo = request.mensaje.codigo;

                if (codigo == "0001")
                {
                    mensaje = "La orden número: " + numeroOrden + ", ya tiene un valor de peso de referencia para el centro: " + SAP_centro;
                }

                if (codigo == "0004")
                {
                    mensaje = "Error ingresando el dato en la base de datos de SAP";
                }
                idPeticion = request.mensaje.IdPeticion;
            }

            try
            {
                GAB2B_BasculaDataContext bd_bascula = new GAB2B_BasculaDataContext();
                basculaReporte basculaReporte = new basculaReporte();

                //Consultamos la ip del equipo 
                IPHostEntry host;
                string localIP = "";
                host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (IPAddress ip in host.AddressList)
                {
                    if (ip.AddressFamily.ToString() == "InterNetwork")
                    {
                        localIP = ip.ToString();
                    }
                }

                basculaReporte.idBascula = SAP_idBascula;
                basculaReporte.centro = SAP_centro;
                basculaReporte.fecha = DateTime.Now;
                basculaReporte.operacionWeb = operacion_IU + codigo;
                basculaReporte.peso = pesoBasculaSAP;
                basculaReporte.ipPC = localIP;
                basculaReporte.nombrePC = System.Windows.Forms.SystemInformation.ComputerName;

                bd_bascula.basculaReporte.InsertOnSubmit(basculaReporte);
                bd_bascula.SubmitChanges();

            }
            catch (Exception ex)
            {
                labelEstadosUsuario.Text = ex.Message;
            }

        }

        public void GUARDAR_PESO_SAP(string operacion_IU, string numeroOrden, out string mensaje, out string codigo, out string idPeticion)
        {

            string path = @"c:\AplicacionBascula\";
            string line;
            int counter = 1;
            string SAP_usuarioSAP = "";
            string SAP_direccionIP = "";
            string SAP_operacionWeb = "";
            string SAP_AppPeticion = "";
            string SAP_idBascula = "";
            string SAP_centro = "";
            string SAP_usuarioLogin = "";  
            string SAP_contraseña = "";

            try
            {
                System.IO.StreamReader file = new System.IO.StreamReader(path + "configuracionSAP.txt");

                while ((line = file.ReadLine()) != null)
                {
                    switch (counter)
                    {
                        case 1:
                            SAP_usuarioSAP = line;
                            break;
                        case 2:
                            SAP_direccionIP = line;
                            break;
                        case 3:
                            SAP_operacionWeb = line;
                            break;
                        case 4:
                            SAP_AppPeticion= line;
                            break;
                        case 5:
                            SAP_idBascula = line;
                            break;
                        case 6:
                            SAP_centro = line;
                            break;
                        case 7:
                            SAP_usuarioLogin = line;
                            break;
                        case 8:
                            SAP_contraseña = line;
                            break;
                    }
                    counter++;
                }
                file.Close();
            }
            catch (Exception ex)
            {
                labelEstadosUsuario.Text = ex.Message;
            }

            WS_bascula.wsPesoBascula_OutClient consumoWS = new WS_bascula.wsPesoBascula_OutClient();
            WS_bascula.enviarPesoRequest WS_request = new WS_bascula.enviarPesoRequest();
            WS_bascula.Auditoria Auditoria = new WS_bascula.Auditoria();
            WS_bascula.Bascula bascula = new WS_bascula.Bascula();

            // agrego los datos de credenciales
            consumoWS.ClientCredentials.UserName.UserName = SAP_usuarioLogin;
            consumoWS.ClientCredentials.UserName.Password = SAP_contraseña;

            using (OperationContextScope scope = new OperationContextScope(consumoWS.InnerChannel))
            {
                var httpRequestProperty = new HttpRequestMessageProperty();
                httpRequestProperty.Headers[System.Net.HttpRequestHeader.Authorization] = "Basic " +
                             Convert.ToBase64String(Encoding.ASCII.GetBytes(consumoWS.ClientCredentials.UserName.UserName + ":" +
                             consumoWS.ClientCredentials.UserName.Password));
                OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = httpRequestProperty;


                //// llenar datos de auditoria
                Auditoria.idPeticion = 1;
                Auditoria.usuario = SAP_usuarioSAP;
                Auditoria.direccionIp = SAP_direccionIP;
                Auditoria.fechaHoraPeticion = DateTime.Now.Date;
                Auditoria.operacionWeb = SAP_operacionWeb;
                Auditoria.aplicativoPeticion = numeroOrden;

                //Auditoria.aplicativoPeticion = SAP_AppPeticion;

                ////parametros por enviar
                bascula.bascula = SAP_idBascula;
                bascula.centro = SAP_centro;
                bascula.usuario_login = SAP_usuarioSAP;

                //TODO
                //bascula.peso = "60";
                bascula.peso = pesoBasculaSAP;
                bascula.operacion = operacion_IU;

                //// adicionar informacion al Request
                WS_request.auditoria = Auditoria;
                WS_request.parametros = bascula;
                WS_request.auditoria.usuario = SAP_usuarioSAP;

                //// ejecutar metodo enviar ////
                var request = consumoWS.enviarPeso(WS_request);
                mensaje = request.mensaje.mensaje;
                codigo = request.mensaje.codigo;
                idPeticion = request.mensaje.IdPeticion;
            }

            try
            {
                GAB2B_BasculaDataContext bd_bascula = new GAB2B_BasculaDataContext();
                basculaReporte basculaReporte = new basculaReporte();

                //Consultamos la ip del equipo 
                IPHostEntry host;
                string localIP = "";
                host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (IPAddress ip in host.AddressList)
                {
                    if (ip.AddressFamily.ToString() == "InterNetwork")
                    {
                        localIP = ip.ToString();
                    }
                }

                basculaReporte.idBascula = SAP_idBascula;
                basculaReporte.centro = SAP_centro;
                basculaReporte.fecha = DateTime.Now;
                basculaReporte.operacionWeb = operacion_IU + codigo;
                basculaReporte.peso = pesoBasculaSAP;
                basculaReporte.ipPC = localIP;
                basculaReporte.nombrePC = System.Windows.Forms.SystemInformation.ComputerName;

                bd_bascula.basculaReporte.InsertOnSubmit(basculaReporte);
                bd_bascula.SubmitChanges();

            }
            catch (Exception ex)
            {
                labelEstadosUsuario.Text = ex.Message;
            }

        }

        public Bascula_Ppal()
        {
            InitializeComponent();
            pictureBox1.Image = Image.FromFile("alumina.png");
        }

        private void FormFtp_Load(object sender, EventArgs e)
        {

            string path = @"c:\AplicacionBascula\";
            string line;
            int counter = 1;
            string SAP_direccionIP = "";

            this.btnGuardar.Focus(); 
            AppDomain.CurrentDomain.SetPrincipalPolicy(PrincipalPolicy.WindowsPrincipal);
            var WindowsPrincipal = (WindowsPrincipal)Thread.CurrentPrincipal;

            if (WindowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator) == false)
            {
                MessageBox.Show("Debe ejecutar la aplicación como administrador.");
                Application.Exit();
            }
            estado = '0';

            try
            {
                System.IO.StreamReader file = new System.IO.StreamReader(path + "configuracionSAP.txt");

                while ((line = file.ReadLine()) != null)
                {
                    switch (counter)
                    {
                        case 2:
                            SAP_direccionIP = line;
                            break;
                    }
                    counter++;
                }
                file.Close();
            }
            catch (Exception ex)
            {
                labelEstadosUsuario.Text = ex.Message;
            }


            try
            {
                Ping ping = new Ping();
                //var pingSap = ping.Send("192.199.99.2");
                var pingSap = ping.Send(SAP_direccionIP);

                labelEstadosUsuario.Text = "Ping: " + SAP_direccionIP + ", status: " + pingSap.Status;
                if (pingSap.Status.ToString() == "Success")
                {
                    box_sap_ok.Visible = true;
                    box_sap_bad.Visible = false;
                }
                else
                {
                    box_sap_ok.Visible = false;
                    box_sap_bad.Visible = true;
                }
            }
            catch (Exception ex)
            {
                box_sap_ok.Visible = false;
                box_sap_bad.Visible = true;
                labelEstadosUsuario.Text = ex.Message;
            }       
        }

        private void IniciarBascula(object sender, EventArgs e)
        {
            string path = @"c:\AplicacionBascula\";

            //Se carga la parametrización del puerto serial
            try
            {
                if (SpPuertos.IsOpen)
                    SpPuertos.Close();

                int counterSerial = 0;
                string lineSerial;

                System.IO.StreamReader file = new System.IO.StreamReader(path + "configuracionserial.txt");

                while ((lineSerial = file.ReadLine()) != null)
                {
                    switch (counterSerial)
                    {
                        case 0:
                            SpPuertos.PortName = lineSerial;
                            break;
                        case 1:
                            SpPuertos.BaudRate = Convert.ToInt32(lineSerial);
                            break;
                        case 2:
                            SpPuertos.DataBits = Convert.ToInt32(lineSerial);
                            break;
                    }
                    counterSerial++;
                }
                file.Close();

                SpPuertos.Parity = Parity.None;
                SpPuertos.StopBits = StopBits.One;
                SpPuertos.Handshake = Handshake.None;

                if (SpPuertos.IsOpen)
                    SpPuertos.Close();
                else
                {
                    cerrarAplicaciónToolStripMenuItem.Enabled = false;
                    SpPuertos.Open();
                }

                iniciarSerialToolStripMenuItem.Enabled = false;
                pictureBoxSerialR.Visible = false;
                pictureBoxSerialV.Visible = true;

            }
            catch (Exception ex)
            {
                labelEstadosUsuario.Text = ex.Message;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string operacion_IU = "";
            string mensaje = "";
            string codigo = "";
            string idPeticion = "";
            string numeroOrden = "";

            //TODO
            //pesoBascula = 60;

            if (txt_numeroOrden.Text != "" && pesoBascula > 0) {
                numeroOrden = txt_numeroOrden.Text;
                operacion_IU = "X";

                GUARDAR_PESO_SAP(operacion_IU, numeroOrden, out mensaje, out codigo, out idPeticion);
                labelEstadosUsuario.Text = "Mensaje SAP: " + mensaje + ", código: " + codigo + ", id petición: " + idPeticion;
            }


            if (pesoBascula > 0)
            {
                labelEstadosUsuario.Text = "";
                pesoBasculaAnterior = pesoBascula;

                labelEstadosUsuario.Text = "";
                pesoBasculaAnterior = pesoBascula;
                lblPesoAnterior.Text = Convert.ToString("Peso anterior: " + pesoBascula + " Kg");

                try
                {
                    switch (estado)
                    {
                        //Estado = 0, permite insert y update 
                        case '0':
                            operacion_IU = "A";
                            GUARDAR_PESO_SAP(operacion_IU, numeroOrden, out mensaje, out codigo, out idPeticion);
                            if (codigo == "0000")
                            {
                                totalCajas = totalCajas + 1;
                                lblcajas.Text = totalCajas.ToString();
                                estado = '1';
                            }
                            labelEstadosUsuario.Text = "Mensaje SAP: " + mensaje + ", código: " + codigo + ", id petición: " + idPeticion;
                            break;

                        //Estado = 1, solo permite update (para garantizar el ciclo de pesado de cajas)
                        case '1':
                            //operacion_IU = "U";
                            operacion_IU = "A";  //Solo para las pruebas
                            GUARDAR_PESO_SAP(operacion_IU, numeroOrden, out mensaje, out codigo, out idPeticion);
                            if (codigo == "0002")
                            {
                                lblcajas.Text = totalCajas.ToString();
                                labelEstadosUsuario.Text = "YA SE PROCESO EL PESO EN SAP, DEBE COLOCAR UNA NUEVA. CODIGO: " + codigo;
                                estado = '1';
                            }
                            else
                                labelEstadosUsuario.Text = "Mensaje SAP: " + mensaje + ", código: " + codigo + ", id petición: " + idPeticion;
                            //if () condicion para informale que la caja fue procesada 

                            break;

                        case '2':
                            labelEstadosUsuario.Text = "ESPERANDO CAJA...";
                            break;

                        case '3':
                            operacion_IU = "A";
                            GUARDAR_PESO_SAP(operacion_IU, numeroOrden, out mensaje, out codigo, out idPeticion);
                            if (codigo == "0000")
                            {
                                totalCajas = totalCajas + 1;
                                lblcajas.Text = totalCajas.ToString();
                                //labelEstadosUsuario.Text = "YA SE GUARDO LA CAJA EN SAP, DEBE COLOCAR UNA NUEVA.";
                                estado = '1';
                            }
                            labelEstadosUsuario.Text = "Mensaje SAP: " + mensaje + ", código: " + codigo + ", id petición: " + idPeticion;
                            break;
                    }
                }
                catch (Exception ex)
                {
                    labelEstadosUsuario.Text = "Verifique los Parametros de configuración SAP. " + ex.Message;
                }
                finally
                {
                }
            }
            else
                labelEstadosUsuario.Text = "Debe poner un caja.";
        }

        private void AccesoForm(string accion)
        {
            try
            {
                //public static string RemoveSpecialCharacters(this string str)
                //{
                //    StringBuilder sb = new StringBuilder();
                //    foreach (char c in str)
                //    {
                //        if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == '.' || c == '_')
                //        {
                //            sb.Append(c);
                //        }
                //    }
                //    return sb.ToString();
                //}

                //TODO
                //bascula de la planta
                var a = accion.Replace("\r\n", "|").Replace("\n", "|").Replace("\r", "|");
                //var b = a.Split(new char[] { '|' });

                //TODO
                //bascula de pruebas arduino
                //var a = accion.Replace("\r\n", "|").Replace("\n", "|").Replace("\r", "|");
                //var b = a.Split(new char[] { '|' });

                //bascula empaque
                a = accion.Replace("\u0002", "");
                a = a.Replace("\r\nST,NT,+", "");
                a = a.Replace("\r\n", "");
                a = a.Replace("-", "");
                a = a.Replace("k??", "KG");
                a = a.Replace("¬", "KG");
                a = a.Replace("KGM", "KG");
                a = a.Replace("KG", "|");


                //caracteres en cali  $$L	??VH?ST
                a = a.Replace("US", "");
                a = a.Replace("GS", "");
                a = a.Replace("ST", "");
                a = a.Replace("US", "");
                a = a.Replace("+", "");
                a = a.Replace("$", "");


                a = a.Replace(",", "");
                a = a.Replace("?", "");
                a = a.Replace("US,GS,", "");
                a = a.Replace("?", "");
                a = a.Replace("ST,GS,", "");
                a = a.Replace("?ST,GS,", "");
                a = a.Replace("GS,US", "");
                a = a.Replace("nST", "");

                a = a.Replace(",ST", "");

                //bascula ps
                a = a.Replace("ST,NT,", "");
                a = a.Replace("+", "");

                a = a.Replace("?", "");
                a = a.Replace("*", "");
                a = a.Replace("/", "");
                a = a.Replace("&", "");
                a = a.Replace("%", "");
                a = a.Replace("$", "");
                a = a.Replace("(", "");
                a = a.Replace(")", "");


                //Caracteres generales
                a = a.Replace("a", "");
                a = a.Replace("b", "");
                a = a.Replace("c", "");
                a = a.Replace("d", "");
                a = a.Replace("e", "");
                a = a.Replace("f", "");
                a = a.Replace("h", "");
                a = a.Replace("i", "");
                a = a.Replace("j", "");
                a = a.Replace("l", "");
                a = a.Replace("m", "");
                a = a.Replace("n", "");
                a = a.Replace("o", "");
                a = a.Replace("p", "");
                a = a.Replace("q", "");
                a = a.Replace("r", "");
                a = a.Replace("s", "");
                a = a.Replace("t", "");
                a = a.Replace("u", "");
                a = a.Replace("v", "");
                a = a.Replace("w", "");
                a = a.Replace("x", "");
                a = a.Replace("y", "");
                a = a.Replace("z", "");

                a = a.Replace("A", "");
                a = a.Replace("B", "");
                a = a.Replace("C", "");
                a = a.Replace("D", "");
                a = a.Replace("E", "");
                a = a.Replace("F", "");
                a = a.Replace("H", "");
                a = a.Replace("I", "");
                a = a.Replace("J", "");
                a = a.Replace("L", "");
                a = a.Replace("M", "");
                a = a.Replace("N", "");
                a = a.Replace("O", "");
                a = a.Replace("P", "");
                a = a.Replace("Q", "");
                a = a.Replace("R", "");
                a = a.Replace("S", "");
                a = a.Replace("T", "");
                a = a.Replace("U", "");
                a = a.Replace("V", "");
                a = a.Replace("W", "");
                a = a.Replace("X", "");
                a = a.Replace("Y", "");
                a = a.Replace("Z", "");
                a = a.Replace("KG", "|");
                a = a.Replace("kg", "|");
                a = a.Replace("Kg", "|");

                //TODO
                var b = a.Split(new char[] { '|' });

                if (b.Count() > 2)
                {
                    KgBascula.Text = "Peso: " + b[2].Trim() + " Kg";
                    pesoBasculaSAP = b[2].Trim();
                    pesoBascula = Convert.ToDouble(b[2].Replace(".", ",").Trim());

                    switch (estado)
                    {
                        //Estado = 0, incio de la app. Lee el peso para subirlo al SAP
                        case '0':
                            
                            if (pesoBascula <= 0.7)
                            {
                                pictureBoxE0R.Visible = true;
                                pictureBoxE0G.Visible = false;
                                pictureBoxE0V.Visible = false;
                                btnGuardar.Enabled = false;
                                btnGuardar.Text = "GUARDAR PESO";
                                lbl_EstadosBascula.Text = "E" + estado + ", DEBE COLOCAR UNA CAJA EN LA BÁSCULA.";
                            }
                            else
                            {
                                peso_en_sap = false;
                                btnGuardar.Enabled = true;
                                btnGuardar.Text = "Guardar/Actualizar peso";
                                lbl_EstadosBascula.Text = "E" + estado + ", LEYENDO EL PESO DE LA BÁSCULA...";
                                pictureBoxE0V.Visible = true;
                                pictureBoxE0G.Visible = false;
                                pictureBoxE0R.Visible = false;
                            }
                            break;

                        //Estado = 1, luego de subir la información A SAP, deben quitar la caja, es decir la bascula no debe tener ningun peso
                        case '1':
                            if (pesoBascula <= 0.7)
                            {
                                estado = '2';
                                btnGuardar.Enabled = false;
                                btnGuardar.Text = "GUARDAR PESO";
                                lbl_EstadosBascula.Text = "E" + estado + ", DEBE COLOCAR UNA CAJA EN LA BÁSCULA.";
                                pictureBoxE1G.Visible = true;
                            }
                            else
                            {
                                pictureBoxE1G.Visible = false;
                                pictureBoxE1A.Visible = true;
                                pictureBoxE0R.Visible = false;
                                pictureBoxE0G.Visible = true;
                                pictureBoxE0V.Visible = false;
                                btnGuardar.Enabled = true;
                                btnGuardar.Text = "ACTUALIZAR PESO";
                                lbl_EstadosBascula.Text = "E" + estado + ", LEYENDO PESO, POR FAVOR COLOQUE OTRA CAJA EN LA BÁSCULA.";
                            }
                            break;
                            
                        //Estado = 2, deben subir una nueva caja para que el peso sea mayor que cero 
                        case '2':
                            if (pesoBascula <= 0.7)
                            {
                                pictureBoxE2R.Visible = true;
                                pictureBoxE2G.Visible = false;
                                btnGuardar.Enabled = false;
                                btnGuardar.Text = "GUARDAR PESO";
                                lbl_EstadosBascula.Text = "E" + estado + ", LEYENDO PESO, POR FAVOR COLOQUE OTRA CAJA EN LA BÁSCULA.";
                            }
                            else
                            {
                                btnGuardar.Enabled = false;
                                btnGuardar.Text = "GUARDAR PESO";
                                estado = '3';
                                lbl_EstadosBascula.Text = "E" + estado + ", LEYENDO PESO DE LA BÁSCULA...";
                                pictureBoxE2R.Visible = false;
                                pictureBoxE2G.Visible = true;
                            }
                            break;

                        //Estado = 3, ya se hizo una nueva lectura, se puede subir la información A SAP
                        case '3':
                            if (pesoBascula <= 0.7)
                            {
                                pictureBoxE0R.Visible = true;
                                pictureBoxE0G.Visible = false;
                                pictureBoxE0V.Visible = false;
                                btnGuardar.Enabled = false;
                                btnGuardar.Focus();
                                btnGuardar.Text = "GUARDAR PESO";
                                lbl_EstadosBascula.Text = "E" + estado + ", LEYENDO PESO DE LA BÁSCULA...";

                            }
                            else
                            {
                                //if (pesoBasculaAnterior == pesoBascula)
                                //{

                                //    btnGuardar.Enabled = false;
                                //    btnGuardar.Text = "Insertar/Actualizar A SAP";
                                //    lbl_EstadosBascula.Text = "E" + estado + ", la caja anterios u la actual no pueden tener el mismo peso. ";
                                //}
                                //else
                                //{
                                btnGuardar.Focus();
                                btnGuardar.Enabled = true;
                                lbl_EstadosBascula.Text = "E" + estado + ", LEYENDO PESO DE LA BÁSCULA...";
                                pictureBoxE0V.Visible = true;
                                pictureBoxE0G.Visible = false;
                                pictureBoxE0R.Visible = false;
                                peso_en_sap = false;
                                //}
                            }
                            break;
                        //var t = Task.Run(async delegate
                        //{
                        //    await Task.Delay(1000);
                        //    return 500;
                        //});
                        //t.Wait();
                    }

                    if (auto_man == true && peso_en_sap == false)
                    {
                        if (estado == '0' || estado == '1' || estado == '3')
                        {
                            if (pesoBascula > pesoBasculaAuto - 0.2 && pesoBascula < pesoBasculaAuto + 0.2)
                                contadorCicloAuto = contadorCicloAuto + 1;
                            else
                                contadorCicloAuto = 0;

                            pictureBoxRojo.Visible = false;
                            pictureBoxNaranja.Visible = false;
                            pictureBoxAmarilo.Visible = false;
                            pictureBoxVerdemanz.Visible = false;
                            pictureBoxVerde.Visible = false;

                            switch (contadorCicloAuto)
                            {
                                case 1:
                                    pictureBoxRojo.Visible = true;
                                    break;
                                case 2:
                                    pictureBoxRojo.Visible = true;
                                    pictureBoxNaranja.Visible = true;
                                    break;
                                case 3:
                                    pictureBoxRojo.Visible = true;
                                    pictureBoxNaranja.Visible = true;
                                    pictureBoxAmarilo.Visible = true;
                                    break;
                                case 4:
                                    pictureBoxRojo.Visible = true;
                                    pictureBoxNaranja.Visible = true;
                                    pictureBoxAmarilo.Visible = true;
                                    pictureBoxVerdemanz.Visible = true;
                                    break;
                                case 5:
                                    pictureBoxRojo.Visible = true;
                                    pictureBoxNaranja.Visible = true;
                                    pictureBoxAmarilo.Visible = true;
                                    pictureBoxVerdemanz.Visible = true;
                                    pictureBoxVerde.Visible = true;
                                    //guardar();
                                    //GUARDAR_PESO_SAP(operacionWebBascula, out mensaje, out codigo, out idPeticion);
                                    FlashWindow.Flash(this, 2);
                                    contadorCicloAuto = 0;
                                    peso_en_sap = true;
                                    break;
                            }

                            pesoBasculaAuto = pesoBascula;
                        }
                        else
                        {
                            pictureBoxRojo.Visible = false;
                            pictureBoxNaranja.Visible = false;
                            pictureBoxAmarilo.Visible = false;
                            pictureBoxVerdemanz.Visible = false;
                            pictureBoxVerde.Visible = false;
                        }
                        
                    }
                }
            }

            catch (Exception ex)
            {
                string path = @"c:\AplicacionBascula\";
                string file = "LogsDatosBascula_" + DateTime.Now.Year + "_" + DateTime.Now.Month + "_" + DateTime.Now.Day + ".txt";
                if (Directory.Exists(path))
                {
                    labelEstadosUsuario.Text = "YA EXISTE EL DIRECTORIO.";
                }
                else
                {
                    DirectoryInfo di = Directory.CreateDirectory(path);
                }

                if (File.Exists(path + file) == false)
                {
                    FileStream fs = File.Create(path + file);
                    fs.Close();
                }

                StreamWriter Archivo = File.AppendText(path + file);
                Archivo.WriteLine("fecha: " + DateTime.Now + "datoSerial: " + accion + " " + ex.Message);
                Archivo.Close();
            }
        }

        private void configuracionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConfiguracionSAP frm = new ConfiguracionSAP();
            frm.Show();
        }

        private void cerrarAplicaciónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                ConfiguracionSerial frm = new ConfiguracionSerial();
                frm.Show();
            }
            catch (Exception ex)
            {
                labelEstadosUsuario.Text = ex.Message;
            }
        }

        private void DatoRecibido(object sender, SerialDataReceivedEventArgs e)
        {
            AccesoInterrupcion(SpPuertos.ReadExisting());
        }

        private void AccesoInterrupcion(string accion)
        {
            DelegadoAcceso var_DelegadoAcceso;
            var_DelegadoAcceso = new DelegadoAcceso(AccesoForm);
            object[] arg = { accion };
            base.Invoke(var_DelegadoAcceso, arg);
        }

        private void reiniciarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
            Application.Restart();
        }

        private void btn_cerrarApp_Click(object sender, EventArgs e)
        {
            //string path = @"c:\AplicacionBascula\";
            //string file = "LogsCierre_" + DateTime.Now.Year + "_" + DateTime.Now.Month + "_" + DateTime.Now.Day + ".txt";
            //string usuario = lblUsuario.Text;

            try
            {
                //if (Directory.Exists(path))
                //{
                //    labelEstadosUsuario.Text = "CERRANDO APLICACIÓN";
                //}
                //else
                //{
                //    DirectoryInfo di = Directory.CreateDirectory(path);
                //}

                //if (File.Exists(path + file) == false)
                //{
                //    FileStream fs = File.Create(path + file);
                //    fs.Close();
                //}

                //StreamWriter Archivo = File.AppendText(path + file);
                //Archivo.WriteLine("Evento: cierre aplicacion, Usuario: " + usuario + ", fecha: " + DateTime.Now);
                //Archivo.Close();

                SpPuertos.Close();
                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cambioDeContraseñaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            {
                PERMISOS_PASS_NO_SE_USA frm = new PERMISOS_PASS_NO_SE_USA();
                frm.Show();
            }
        }

        private void reiniciarContadorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            totalCajas= 0;
            lblcajas.Text = totalCajas.ToString();

        }

        private void cargarPesoAutomáticamenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            peso_en_sap = false;
            if (auto_man == true)
            {
                auto_man = false;
                pictureBoxautoV.Visible = false;
                pictureBoxautoR.Visible = true;
                cargarPesoAutomáticamenteToolStripMenuItem.Text = "Subir peso automático/manual";
                pictureBoxRojo.Visible = false;
                pictureBoxNaranja.Visible = false;
                pictureBoxAmarilo.Visible = false;
                pictureBoxVerdemanz.Visible = false;
                pictureBoxVerde.Visible = false;
            }
            else
            {
                auto_man = true;
                pictureBoxautoV.Visible = true;
                pictureBoxautoR.Visible = false;
                cargarPesoAutomáticamenteToolStripMenuItem.Text = "Subir peso manual";
              
            }
        }

        private void abrirManualDeUsoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string pdfPath = Path.Combine(Application.StartupPath, "Manual de la Báscula.pdf");

            Process.Start(pdfPath);
        }

        private void reiniciarBascula(object sender, EventArgs e)
        {
            
            string[] puertos = SerialPort.GetPortNames();
            foreach (string pp in puertos)
            {
                SerialPort _serialPort = new SerialPort();
                _serialPort.PortName = pp;

                try
                {
                    _serialPort.Close();
                    labelEstadosUsuario.Text = "Reinicio báscula";
                }
                catch (Exception ex)
                {
                    labelEstadosUsuario.Text = ex.Message;
                }
            }
        }

        private void PingSap_Click(object sender, EventArgs e)
        {

            string path = @"c:\AplicacionBascula\";
            string line;
            int counter = 1;
            string SAP_direccionIP = "";

            try
            {
                System.IO.StreamReader file = new System.IO.StreamReader(path + "configuracionSAP.txt");

                while ((line = file.ReadLine()) != null)
                {
                    switch (counter)
                    {
                        case 2:
                            SAP_direccionIP = line;
                            break;
                    }
                    counter++;
                }
                file.Close();
            }
            catch (Exception ex)
            {
                labelEstadosUsuario.Text = ex.Message;
            }


            try
            {
                Ping ping = new Ping();
                //var pingSap = ping.Send("192.199.99.2");
                var pingSap = ping.Send(SAP_direccionIP);

                labelEstadosUsuario.Text = "Ping: " + SAP_direccionIP + ", status: " + pingSap.Status;
                if (pingSap.Status.ToString() == "Success")
                {
                    box_sap_ok.Visible = true;
                    box_sap_bad.Visible = false;
                }
                else
                {
                    box_sap_ok.Visible = false;
                    box_sap_bad.Visible = true;
                }
            }
            catch (Exception ex)
            {
                box_sap_ok.Visible = false;
                box_sap_bad.Visible = true;
                labelEstadosUsuario.Text = ex.Message;
            }
        }

    }
}
