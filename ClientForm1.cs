using System;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SendReceive
{
    public partial class ClientForm : Form
    {
        public ClientForm()
        {
            InitializeComponent();
        }

        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtFilePath.Text = openFileDialog1.FileName;
            }
        }
        private async void buttonSend_Click(object sender, EventArgs e)
        {
            string serverIp = txtServer.Text.Trim();
            string filePath = txtFilePath.Text.Trim();

            if (string.IsNullOrEmpty(serverIp) || string.IsNullOrEmpty(filePath))
            {
                MessageBox.Show("Please select a file and enter the server IP.");
                return;
            }

            try
            {
                using var client = new TcpClient();
                await client.ConnectAsync(serverIp, 5000); // Connect to server on port 5000
                using NetworkStream ns = client.GetStream();
                using BinaryWriter writer = new BinaryWriter(ns);
                using FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);

                FileInfo fi = new FileInfo(filePath);

                // Send file name and size first
                writer.Write(fi.Name);
                writer.Write(fi.Length);

                // Send file content in chunks
                byte[] buffer = new byte[8192];
                int bytesRead;
                while ((bytesRead = await fs.ReadAsync(buffer, 0, buffer.Length)) > 0)
                {
                    await ns.WriteAsync(buffer, 0, bytesRead);
                }

                MessageBox.Show("File sent successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
    

        private void folderBrowserDialog1_HelpRequest(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }
    }
}
