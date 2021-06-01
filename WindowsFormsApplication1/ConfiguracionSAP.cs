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
using System.Security.Principal;
using System.Threading;
using System.Data.Odbc;
using System.Net;
using System.Net.NetworkInformation;



namespace WindowsFormsApplication1
{

    public partial class ConfiguracionSAP : Form
    {
        public ConfiguracionSAP()
        {
            InitializeComponent();

        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            toolTip2.IsBalloon = true;
            toolTip2.SetToolTip(btnactualizar, "Guardar la configuración");
            toolTip3.IsBalloon = true;
            toolTip3.SetToolTip(btnEliminar, "Borra la configuración");

            string path = @"c:\AplicacionBascula\";
            string line;
            int counter = 1;

            try
            {
                System.IO.StreamReader file = new System.IO.StreamReader(path + "configuracionSAP.txt");

                while ((line = file.ReadLine()) != null)
                {
                    switch (counter)
                    {
                        case 1:
                            SAP_usuarioSAP.Text = line;
                            break;
                        case 2:
                            SAP_direccionIP.Text = line;
                            break;
                        case 3:
                            SAP_operacionWeb.Text = line;
                            break;
                        case 4:
                            SAP_AppPeticion.Text = line;
                            break;
                        case 5:
                            SAP_idBascula.Text = line;
                            break;
                        case 6:
                            SAP_centro.Text = line;
                            break;
                        case 7:
                            SAP_usuarioLogin.Text = line;
                            break;
                        case 8:
                            SAP_contraseña.Text = line;
                            break;
                    }
                    counter++;
                }
                file.Close();
            }
            catch (Exception ex)
            {
                txtmsj.Text = ex.Message;
            }
        }

        private void btnactualizar_Click(object sender, EventArgs e)
        {
            string path = @"c:\AplicacionBascula\";
            GAB2B_BasculaDataContext bd_bascula = new GAB2B_BasculaDataContext();
            basculaRegistro bascula = new basculaRegistro();

            var query = from p in bd_bascula.basculaRegistro where p.centro == SAP_centro.Text && p.idBascula == SAP_idBascula.Text select p;

            if (SAP_centro.Text != "" && SAP_idBascula.Text != "")
            {
                if (query.ToList().Count() == 0)
                {
                    try
                    {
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

                        bascula.centro = SAP_centro.Text;
                        bascula.estado = true;
                        bascula.idBascula = SAP_idBascula.Text;
                        bascula.ipPC = localIP;
                        bascula.nombrePC = System.Windows.Forms.SystemInformation.ComputerName;

                        bd_bascula.basculaRegistro.InsertOnSubmit(bascula);
                        bd_bascula.SubmitChanges();

                        if (Directory.Exists(path))
                        {
                            txtmsj.Text = "";
                        }
                        else
                        {
                            DirectoryInfo di = Directory.CreateDirectory(path);
                        }

                        string[] lines = { SAP_usuarioSAP.Text, SAP_direccionIP.Text, SAP_operacionWeb.Text, SAP_AppPeticion.Text, SAP_idBascula.Text, SAP_centro.Text, SAP_usuarioLogin.Text, SAP_contraseña.Text };
                        System.IO.StreamWriter Archivo = new System.IO.StreamWriter(path + "configuracionSAP.txt");
                        Archivo.Close();
                        using (StreamWriter outputFile = new StreamWriter(Path.Combine(path, "configuracionSAP.txt")))
                        {
                            foreach (string line in lines)
                                outputFile.WriteLine(line);
                        }

                        txtmsj.Text = "Información actualizada.";
                    }
                    catch (Exception ex)
                    {
                        txtmsj.Text = ex.Message;
                    }
                }
                else
                {
                    string nombrePC = "";
                    string ipPC = "";

                    foreach (var item in query)
                    {
                        nombrePC = item.nombrePC;
                        ipPC = item.ipPC;
                    }

                    txtmsj.Text = "LA BÁSCULA YA ESTA REGISTRADA EN EL SIGUIENTE EQUIPO: " + nombrePC + " CON IP = " + ipPC;
                }
            }
            else
                txtmsj.Text = "DEBE INGRESAR EL ID DE LA BASCULA Y EL CENTRO";
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string path = @"c:\AplicacionBascula\";
            GAB2B_BasculaDataContext bd_bascula = new GAB2B_BasculaDataContext();
            basculaRegistro bascula = new basculaRegistro();

            try
            {
                var query = from p in bd_bascula.basculaRegistro where p.centro == SAP_centro.Text && p.idBascula == SAP_idBascula.Text select p;

                foreach (var item in query)
                {
                    bd_bascula.basculaRegistro.DeleteOnSubmit(item);
                    bd_bascula.SubmitChanges();
                }


                if (Directory.Exists(path))
                {
                    txtmsj.Text = "";
                }
                else
                {
                    DirectoryInfo di = Directory.CreateDirectory(path);
                }

                string[] lines = { "", "", "", "", "", "", "", "" };
                System.IO.StreamWriter Archivo = new System.IO.StreamWriter(path + "configuracionSAP.txt");
                Archivo.Close();
                using (StreamWriter outputFile = new StreamWriter(Path.Combine(path, "configuracionSAP.txt")))
                {
                    foreach (string line in lines)
                        outputFile.WriteLine(line);
                }

                SAP_usuarioSAP.Text = "";
                SAP_direccionIP.Text = "";
                SAP_operacionWeb.Text = "";
                SAP_AppPeticion.Text = "";
                SAP_idBascula.Text = "";
                SAP_centro.Text = "";
                SAP_usuarioLogin.Text = "";
                SAP_contraseña.Text = "";

                //SAP_usuarioSAP.Text = "Usuario SAP";
                //SAP_direccionIP.Text = "192.168.60.11";
                //SAP_operacionWeb.Text = "Guardar peso";
                //SAP_AppPeticion.Text = "Báscula empaque";
                //SAP_idBascula.Text = "99";
                //SAP_centro.Text = "1100/1300";
                //SAP_usuarioLogin.Text = "piappluser";
                //SAP_contraseña.Text = "Inicio123*";


            }
            catch (Exception ex)
            {
                txtmsj.Text = ex.Message;
            }
        }

        private void btn_ejemplo_Click(object sender, EventArgs e)
        {
            SAP_usuarioSAP.Text = "USUARIO SAP";
            SAP_direccionIP.Text = "192.168.60.11";
            SAP_operacionWeb.Text = "Guardar peso";
            SAP_AppPeticion.Text = "Báscula empaque";
            SAP_idBascula.Text = "99";
            SAP_centro.Text = "1100/1300";
            SAP_usuarioLogin.Text = "piappluser";
            SAP_contraseña.Text = "Inicio123*";
        }
    }
}