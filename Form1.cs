using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace modbus
{
    public partial class Form1 : Form
    {
        private Socket SSockUDP;//Création d'une socket de connexion
        public Form1()
        {
            InitializeComponent();
        }

        private void textBoxAdresseIP_TextChanged(object sender, EventArgs e)
        {
            var buffer = new byte[1024];
          
        }

        private void labelAdresseIP_Click(object sender, EventArgs e)
        {

        }

        private void buttonConnexion_Click(object sender, EventArgs e)
        {
            SSockUDP = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            var msg = (" Connexion au serveur 172.17.50.180");
            this.textBoxStatut.Text = msg;
        }

        private void buttonDeconnexion_Click(object sender, EventArgs e)
        {

        }

        private void textBoxStatut_TextChanged(object sender, EventArgs e)
        {

        }

        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {

        }
    }
}
