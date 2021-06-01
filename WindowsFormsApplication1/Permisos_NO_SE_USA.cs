using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WindowsFormsApplication1
{
    public partial class Permisos_NO_SE_USA : Form
    {
        public Permisos_NO_SE_USA()
        {
            InitializeComponent();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void FormAutenticacion_Load(object sender, EventArgs e)
        {

            string path = @"c:\AplicacionBascula\";

            string pass = "";
            string user = "";

           
                if (File.Exists(@"c:\AplicacionBascula\Autenticacion.txt"))
                {
                    lblMensaje.Text = "Introduzca el Usuario y contraseña";
                }
                else
                {
                    user = "bascula";
                    pass = "bascula";
                    string[] lines = { user, pass };
                    System.IO.StreamWriter Archivo = new System.IO.StreamWriter(path + "Autenticacion.txt");
                    Archivo.Close();
                    using (StreamWriter outputFile = new StreamWriter(Path.Combine(path, "Autenticacion.txt")))
                    {
                        foreach (string line2 in lines)
                            outputFile.WriteLine(line2);
                        MessageBox.Show("Introduzca el usuario y la contraseña por defecto.");
                        txtUser.Text = user;
                        txtPass.Text = pass;
                    }
                }
            }
        

        private void button1_Click(object sender, EventArgs e)

        {
            string path = @"c:\AplicacionBascula\";

            string pass="";
            string user="";

            string msj;
            int counter = 0;
            string line;


            try { 
            
                if (File.Exists(@"c:\AplicacionBascula\Autenticacion.txt"))
            {
                lblMensaje.Text = "Introduzca el usuario y la contraseña";
            }
         
            
                System.IO.StreamReader file = new System.IO.StreamReader(path + "Autenticacion.txt");

                while ((line = file.ReadLine()) != null)
                {
                    switch (counter)
                    {
                        case 0:
                            user = line;
                             break;
                        case 1:
                            pass = line;
                            break;

                    }
                    counter++;
                }
                file.Close();

            }
            catch (Exception ex)
            {
                msj = ex.Message;
            }
           if (user == txtUser.Text && txtPass.Text == pass)
            {
                ConfiguracionSAP frm = new ConfiguracionSAP();
                frm.Show();
                this.Hide();
            }
            else
                  {
                MessageBox.Show("Error de Autenticación"); 
                  }

            }
          
    }       
  }

  


