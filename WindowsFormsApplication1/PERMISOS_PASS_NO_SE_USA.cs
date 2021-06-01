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
    public partial class PERMISOS_PASS_NO_SE_USA : Form
    {
        public PERMISOS_PASS_NO_SE_USA()
        {
            
            InitializeComponent();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            string path = @"c:\AplicacionBascula\";
            string user = txtUser.Text;
            string passnuevo = txtPassNuevo.Text;
            int counter = 0;
            string line1;
            string pass="";

            System.IO.StreamReader file = new System.IO.StreamReader(path + "Autenticacion.txt");

            while ((line1 = file.ReadLine()) != null)
            {
                switch (counter)
                {
                    case 0:
                        txtUser.Text = line1;
                        break;
                    case 1:
                        pass = line1;
                        break;

                }
                counter++;
            }
            file.Close();


            if (user == txtUser.Text && txtPass.Text == pass)
            {

                try
                {
                    if (Directory.Exists(path))
                    {
                        lblMensaje.Text = "";
                    }
                    else
                    {
                        DirectoryInfo di = Directory.CreateDirectory(path);
                    }



                    string[] lines = { user, passnuevo };
                    System.IO.StreamWriter Archivo = new System.IO.StreamWriter(path + "Autenticacion.txt");
                    Archivo.Close();
                    using (StreamWriter outputFile = new StreamWriter(Path.Combine(path, "Autenticacion.txt")))
                    {
                        foreach (string line in lines)
                            outputFile.WriteLine(line);
                    }
                    
                }
                catch (Exception ex)
                {
                    lblMensaje.Text = ex.Message;
                }
                
                MessageBox.Show("Contraseña actualizada correctamente.");

                }
            else
            
            MessageBox.Show("Las contraseñas no coinciden, ingrese nuevamente las contraseñas.");
                }
        

        private void FormModificarPass_Load(object sender, EventArgs e)
        {
            string path = @"c:\AplicacionBascula\";
          
            string pass;
           

            string msj;
            int counter = 0;
            string line;

            try
            {
                System.IO.StreamReader file = new System.IO.StreamReader(path + "Autenticacion.txt");

                while ((line = file.ReadLine()) != null)
                {
                    switch (counter)
                    {
                        case 0:
                            txtUser.Text = line; 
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
        }

      
    }
}
