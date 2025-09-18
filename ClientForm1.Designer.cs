namespace SendReceive
{
    partial class ClientForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonBrowse = new Button();
            folderBrowserDialog1 = new FolderBrowserDialog();
            openFileDialog1 = new OpenFileDialog();
            LabelFile = new Label();
            txtFilePath = new TextBox();
            LabelServer = new Label();
            txtServer = new TextBox();
            buttonSend = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // buttonBrowse
            // 
            buttonBrowse.Font = new Font("NSimSun", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonBrowse.Location = new Point(415, 6);
            buttonBrowse.Name = "buttonBrowse";
            buttonBrowse.Size = new Size(100, 38);
            buttonBrowse.TabIndex = 0;
            buttonBrowse.Text = "Browse";
            buttonBrowse.UseVisualStyleBackColor = true;
            buttonBrowse.Click += buttonBrowse_Click;
            // 
            // folderBrowserDialog1
            // 
            folderBrowserDialog1.HelpRequest += folderBrowserDialog1_HelpRequest;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.FileOk += openFileDialog1_FileOk;
            // 
            // LabelFile
            // 
            LabelFile.AutoSize = true;
            LabelFile.Font = new Font("NSimSun", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelFile.ForeColor = Color.White;
            LabelFile.Location = new Point(12, 9);
            LabelFile.Name = "LabelFile";
            LabelFile.Size = new Size(125, 29);
            LabelFile.TabIndex = 1;
            LabelFile.Text = "File : ";
            LabelFile.Click += label1_Click;
            // 
            // txtFilePath
            // 
            txtFilePath.Location = new Point(150, 15);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.Size = new Size(220, 23);
            txtFilePath.TabIndex = 2;
            // 
            // LabelServer
            // 
            LabelServer.AutoSize = true;
            LabelServer.Font = new Font("NSimSun", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelServer.ForeColor = Color.White;
            LabelServer.Location = new Point(12, 73);
            LabelServer.Name = "LabelServer";
            LabelServer.Size = new Size(141, 29);
            LabelServer.TabIndex = 3;
            LabelServer.Text = "Server :";
            // 
            // txtServer
            // 
            txtServer.Location = new Point(150, 83);
            txtServer.Name = "txtServer";
            txtServer.Size = new Size(220, 23);
            txtServer.TabIndex = 4;
            // 
            // buttonSend
            // 
            buttonSend.Font = new Font("NSimSun", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonSend.Location = new Point(415, 73);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(100, 38);
            buttonSend.TabIndex = 5;
            buttonSend.Text = "Send";
            buttonSend.UseVisualStyleBackColor = true;
            buttonSend.Click += buttonSend_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Enabled = false;
            pictureBox1.Image = Properties.Resources.TobiFB;
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(25, 132);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(480, 270);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.UseWaitCursor = true;
            // 
            // ClientForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateBlue;
            ClientSize = new Size(531, 414);
            Controls.Add(pictureBox1);
            Controls.Add(buttonSend);
            Controls.Add(txtServer);
            Controls.Add(LabelServer);
            Controls.Add(txtFilePath);
            Controls.Add(LabelFile);
            Controls.Add(buttonBrowse);
            Name = "ClientForm";
            Text = "Client";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonBrowse;
        private FolderBrowserDialog folderBrowserDialog1;
        private OpenFileDialog openFileDialog1;
        private Label LabelFile;
        private TextBox txtFilePath;
        private Label LabelServer;
        private TextBox txtServer;
        private Button buttonSend;
        private PictureBox pictureBox1;
    }
}
