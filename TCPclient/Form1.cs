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

namespace TCPclient
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SimpleTcpClient client;
        string ip;
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonsend_Click(object sender, EventArgs e)
        {
            if (textboxmessage.Text.Trim() != "")
            {
                client.Send(textboxmessage.Text);
                richtextboxchat.Text += $"{Environment.NewLine} Me: {textboxmessage.Text}";
            }
        }

        private void buttonconnect_Click(object sender, EventArgs e)
        {

            client.Connect();
        }

        private void Events_DataReceived(object? sender, DataReceivedEventArgs e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                richtextboxchat.Text += $"{Environment.NewLine} {e.IpPort}: {Encoding.UTF8.GetString(e.Data)}";
            });

        }

        private void Events_Disconnected(object? sender, ConnectionEventArgs e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                richtextboxchat.Text += $"{Environment.NewLine} Disconnected from server...";
            });
        }

        private void Events_Connected(object? sender, ConnectionEventArgs e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                richtextboxchat.Text += $"{Environment.NewLine} Connected to server...";
            });
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ip = textBox1.Text;
            client = new SimpleTcpClient(ip, 5555);
            client.Events.Connected += Events_Connected;
            client.Events.Disconnected += Events_Disconnected;
            client.Events.DataReceived += Events_DataReceived;
        }
    }
}
