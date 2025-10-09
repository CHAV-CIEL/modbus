using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace modbus
{
    public partial class Form1 : Form
    {
        private Socket soscket;//Création d'une socket de connexion
        private IPEndPoint IpPort;
        

        public Form1()
        {
            InitializeComponent();
        }

        private void textBoxAdresseIP_TextChanged(object sender, EventArgs e)
        {
           
          
        }

        private void labelAdresseIP_Click(object sender, EventArgs e)
        {

        }

        private void buttonConnexion_Click(object sender, EventArgs e)
        {
            soscket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            string AddIp = textBoxAdresseIP.Text;

            IpPort = new IPEndPoint(IPAddress.Parse("172.17.50.180"), 502);
            try
            {

                soscket.Connect(IpPort);
                var msg = (" Connexion ok");
                this.textBoxStatut.Text = msg;
            }
            catch (System.Exception ex)
            {
                this.textBoxStatut.Text += "**Exception : Impossible de se connecter au serveur\r\n"+ ex.Message;

            }



            
         

        }

        private void buttonDeconnexion_Click(object sender, EventArgs e)
        {
            soscket.Close();

            try
            {
                soscket.Close();
                this.textBoxStatut.Text = "deconnexion réussie";
            }
            catch (System.Exception ex)
            {
                this.textBoxStatut.Text += "**Exception : Impossible de se connecter au serveur\r\n"; 
            }
            
        }

        private void textBoxStatut_TextChanged(object sender, EventArgs e)
        {

        }

        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {

        }
    }
}
