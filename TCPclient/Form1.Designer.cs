namespace TCPclient
{
    partial class Form1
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
            buttonsend = new Button();
            textboxmessage = new TextBox();
            label2 = new Label();
            richtextboxchat = new RichTextBox();
            buttonstart = new Button();
            label1 = new Label();
            textboxip = new TextBox();
            label3 = new Label();
            textBox1 = new TextBox();
            buttonconnect = new Button();
            SuspendLayout();
            // 
            // buttonsend
            // 
            buttonsend.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            buttonsend.Location = new Point(595, 481);
            buttonsend.Name = "buttonsend";
            buttonsend.Size = new Size(118, 29);
            buttonsend.TabIndex = 15;
            buttonsend.Text = "Send";
            buttonsend.UseVisualStyleBackColor = true;
            buttonsend.Click += buttonsend_Click;
            // 
            // textboxmessage
            // 
            textboxmessage.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            textboxmessage.Location = new Point(5, 480);
            textboxmessage.Name = "textboxmessage";
            textboxmessage.Size = new Size(584, 30);
            textboxmessage.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(-56, 459);
            label2.Name = "label2";
            label2.Size = new Size(50, 28);
            label2.TabIndex = 13;
            label2.Text = "Text:";
            // 
            // richtextboxchat
            // 
            richtextboxchat.Location = new Point(5, 58);
            richtextboxchat.Name = "richtextboxchat";
            richtextboxchat.Size = new Size(697, 404);
            richtextboxchat.TabIndex = 11;
            richtextboxchat.Text = "";
            // 
            // buttonstart
            // 
            buttonstart.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            buttonstart.Location = new Point(627, -34);
            buttonstart.Name = "buttonstart";
            buttonstart.Size = new Size(230, 29);
            buttonstart.TabIndex = 10;
            buttonstart.Text = "Start";
            buttonstart.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(-56, -39);
            label1.Name = "label1";
            label1.Size = new Size(32, 28);
            label1.TabIndex = 9;
            label1.Text = "IP:";
            // 
            // textboxip
            // 
            textboxip.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            textboxip.Location = new Point(-18, -36);
            textboxip.Name = "textboxip";
            textboxip.Size = new Size(627, 30);
            textboxip.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label3.Location = new Point(5, 14);
            label3.Name = "label3";
            label3.Size = new Size(32, 28);
            label3.TabIndex = 17;
            label3.Text = "IP:";
            label3.Click += label3_Click;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            textBox1.Location = new Point(39, 16);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(572, 30);
            textBox1.TabIndex = 16;
            textBox1.Text = "192 168 1.4";
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // buttonconnect
            // 
            buttonconnect.Location = new Point(617, 14);
            buttonconnect.Name = "buttonconnect";
            buttonconnect.Size = new Size(94, 29);
            buttonconnect.TabIndex = 18;
            buttonconnect.Text = "Connect";
            buttonconnect.UseVisualStyleBackColor = true;
            buttonconnect.Click += buttonconnect_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(723, 522);
            Controls.Add(buttonconnect);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(buttonsend);
            Controls.Add(textboxmessage);
            Controls.Add(label2);
            Controls.Add(richtextboxchat);
            Controls.Add(buttonstart);
            Controls.Add(label1);
            Controls.Add(textboxip);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonsend;
        private TextBox textboxmessage;
        private Label label2;
        private RichTextBox richtextboxchat;
        private Button buttonstart;
        private Label label1;
        private TextBox textboxip;
        private Label label3;
        private TextBox textBox1;
        private Button buttonconnect;
    }
}
