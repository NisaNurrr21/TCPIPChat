using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SuperSimpleTcp;

namespace TCPIPChat


{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string ip;
        SimpleTcpServer server;
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonstart_Click(object sender, EventArgs e)
        {
            try
            {
               ip = textboxip.Text;
            server = new SimpleTcpServer(ip,5555);
            server.Events.ClientConnected += Events_ClientConnected;
            server.Events.ClientDisconnected += Events_ClientDisconnected;
            server.Events.DataReceived += Events_DataReceived;
                server.Start();
                richtextboxchat.Text += $"{Environment.NewLine} Started...";
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }

        private void Events_DataReceived(object? sender, DataReceivedEventArgs e)
        {
            this.Invoke((MethodInvoker)delegate
            { 
                richtextboxchat.Text += $"{Environment.NewLine} {e.IpPort}: {Encoding.UTF8.GetString(e.Data)}";
            });
        }

        private void Events_ClientDisconnected(object? sender, ConnectionEventArgs e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                richtextboxchat.Text += $"{Environment.NewLine} {e.IpPort} Client Disconnected...";
                listboxip.Items.Remove(e.IpPort);
            });
           
        }

        private void Events_ClientConnected(object? sender, ConnectionEventArgs e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                richtextboxchat.Text += $"{Environment.NewLine} {e.IpPort} Client Connected!";
                listboxip.Items.Add(e.IpPort);
            });
          
        }

        private void buttonsend_Click(object sender, EventArgs e)
        {
            if (server != null && server.IsListening)
            {
                string message = textboxmessage.Text;
                server.Send(listboxip.SelectedItem.ToString(), message);
                richtextboxchat.Text += $"{Environment.NewLine} You: {message}";
                textboxmessage.Text = "";
            }
        }
    }
}
