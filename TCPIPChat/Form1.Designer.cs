namespace TCPIPChat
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
            textboxip = new TextBox();
            label1 = new Label();
            buttonstart = new Button();
            richtextboxchat = new RichTextBox();
            listboxip = new ListBox();
            label2 = new Label();
            textboxmessage = new TextBox();
            buttonsend = new Button();
            SuspendLayout();
            // 
            // textboxip
            // 
            textboxip.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            textboxip.Location = new Point(50, 12);
            textboxip.Name = "textboxip";
            textboxip.Size = new Size(627, 30);
            textboxip.TabIndex = 0;
            textboxip.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(32, 28);
            label1.TabIndex = 1;
            label1.Text = "IP:";
            // 
            // buttonstart
            // 
            buttonstart.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            buttonstart.Location = new Point(695, 14);
            buttonstart.Name = "buttonstart";
            buttonstart.Size = new Size(230, 29);
            buttonstart.TabIndex = 2;
            buttonstart.Text = "Start";
            buttonstart.UseVisualStyleBackColor = true;
            buttonstart.Click += buttonstart_Click;
            // 
            // richtextboxchat
            // 
            richtextboxchat.Location = new Point(12, 64);
            richtextboxchat.Name = "richtextboxchat";
            richtextboxchat.Size = new Size(665, 404);
            richtextboxchat.TabIndex = 3;
            richtextboxchat.Text = "";
            // 
            // listboxip
            // 
            listboxip.FormattingEnabled = true;
            listboxip.Location = new Point(695, 64);
            listboxip.Name = "listboxip";
            listboxip.Size = new Size(230, 404);
            listboxip.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(12, 507);
            label2.Name = "label2";
            label2.Size = new Size(50, 28);
            label2.TabIndex = 5;
            label2.Text = "Text:";
            // 
            // textboxmessage
            // 
            textboxmessage.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            textboxmessage.Location = new Point(68, 507);
            textboxmessage.Name = "textboxmessage";
            textboxmessage.Size = new Size(584, 30);
            textboxmessage.TabIndex = 6;
            // 
            // buttonsend
            // 
            buttonsend.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            buttonsend.Location = new Point(658, 506);
            buttonsend.Name = "buttonsend";
            buttonsend.Size = new Size(134, 29);
            buttonsend.TabIndex = 7;
            buttonsend.Text = "Send";
            buttonsend.UseVisualStyleBackColor = true;
            buttonsend.Click += buttonsend_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(969, 571);
            Controls.Add(buttonsend);
            Controls.Add(textboxmessage);
            Controls.Add(label2);
            Controls.Add(listboxip);
            Controls.Add(richtextboxchat);
            Controls.Add(buttonstart);
            Controls.Add(label1);
            Controls.Add(textboxip);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private TextBox textboxip;
        private Label label1;
        private Button buttonstart;
        private RichTextBox richtextboxchat;
        private ListBox listboxip;
        private Label label2;
        private TextBox textboxmessage;
        private Button buttonsend;
    }
}
