namespace MQTT.ServerApp
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            groupBox1 = new GroupBox();
            Cb_Enable = new CheckBox();
            Btn_Close = new Button();
            Tb_Password = new TextBox();
            label3 = new Label();
            Tb_User = new TextBox();
            label4 = new Label();
            Btn_Open = new Button();
            Tb_Port = new TextBox();
            label2 = new Label();
            Tb_IP = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            panel1 = new Panel();
            Rtb_Message = new RichTextBox();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            Tssl_Count = new ToolStripStatusLabel();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            panel1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Cb_Enable);
            groupBox1.Controls.Add(Btn_Close);
            groupBox1.Controls.Add(Tb_Password);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(Tb_User);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(Btn_Open);
            groupBox1.Controls.Add(Tb_Port);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(Tb_IP);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(16, 11);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(552, 100);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "通信配置";
            // 
            // Cb_Enable
            // 
            Cb_Enable.AutoSize = true;
            Cb_Enable.Location = new Point(390, 61);
            Cb_Enable.Name = "Cb_Enable";
            Cb_Enable.Size = new Size(99, 21);
            Cb_Enable.TabIndex = 10;
            Cb_Enable.Text = "启用账号密码";
            Cb_Enable.UseVisualStyleBackColor = true;
            // 
            // Btn_Close
            // 
            Btn_Close.Location = new Point(469, 24);
            Btn_Close.Name = "Btn_Close";
            Btn_Close.Size = new Size(75, 23);
            Btn_Close.TabIndex = 9;
            Btn_Close.Text = "关闭服务";
            Btn_Close.UseVisualStyleBackColor = true;
            Btn_Close.Click += Btn_Close_Click;
            // 
            // Tb_Password
            // 
            Tb_Password.Location = new Point(279, 59);
            Tb_Password.Name = "Tb_Password";
            Tb_Password.Size = new Size(101, 23);
            Tb_Password.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(233, 62);
            label3.Name = "label3";
            label3.Size = new Size(44, 17);
            label3.TabIndex = 7;
            label3.Text = "密码：";
            // 
            // Tb_User
            // 
            Tb_User.Location = new Point(105, 59);
            Tb_User.Name = "Tb_User";
            Tb_User.Size = new Size(111, 23);
            Tb_User.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(46, 62);
            label4.Name = "label4";
            label4.Size = new Size(56, 17);
            label4.TabIndex = 5;
            label4.Text = "用户名：";
            // 
            // Btn_Open
            // 
            Btn_Open.Location = new Point(390, 24);
            Btn_Open.Name = "Btn_Open";
            Btn_Open.Size = new Size(75, 23);
            Btn_Open.TabIndex = 4;
            Btn_Open.Text = "开启服务";
            Btn_Open.UseVisualStyleBackColor = true;
            Btn_Open.Click += Btn_Open_Click;
            // 
            // Tb_Port
            // 
            Tb_Port.Location = new Point(279, 24);
            Tb_Port.Name = "Tb_Port";
            Tb_Port.Size = new Size(101, 23);
            Tb_Port.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(221, 27);
            label2.Name = "label2";
            label2.Size = new Size(56, 17);
            label2.TabIndex = 2;
            label2.Text = "端口号：";
            // 
            // Tb_IP
            // 
            Tb_IP.Location = new Point(105, 24);
            Tb_IP.Name = "Tb_IP";
            Tb_IP.Size = new Size(111, 23);
            Tb_IP.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 27);
            label1.Name = "label1";
            label1.Size = new Size(80, 17);
            label1.TabIndex = 0;
            label1.Text = "服务器地址：";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(panel1);
            groupBox2.Location = new Point(16, 123);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(552, 390);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "日志信息";
            // 
            // panel1
            // 
            panel1.Controls.Add(Rtb_Message);
            panel1.Location = new Point(15, 22);
            panel1.Name = "panel1";
            panel1.Size = new Size(525, 349);
            panel1.TabIndex = 0;
            // 
            // Rtb_Message
            // 
            Rtb_Message.BorderStyle = BorderStyle.None;
            Rtb_Message.Dock = DockStyle.Fill;
            Rtb_Message.Location = new Point(0, 0);
            Rtb_Message.Name = "Rtb_Message";
            Rtb_Message.ReadOnly = true;
            Rtb_Message.Size = new Size(525, 349);
            Rtb_Message.TabIndex = 0;
            Rtb_Message.Text = "";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, Tssl_Count });
            statusStrip1.Location = new Point(0, 526);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(584, 22);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(92, 17);
            toolStripStatusLabel1.Text = "当前连接数量：";
            // 
            // Tssl_Count
            // 
            Tssl_Count.Name = "Tssl_Count";
            Tssl_Count.Size = new Size(15, 17);
            Tssl_Count.Text = "0";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 548);
            Controls.Add(statusStrip1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MQTT服务器";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private TextBox Tb_IP;
        private TextBox Tb_Port;
        private Label label2;
        private Button Btn_Open;
        private Button Btn_Close;
        private TextBox Tb_Password;
        private Label label3;
        private TextBox Tb_User;
        private Label label4;
        private GroupBox groupBox2;
        private Panel panel1;
        private RichTextBox Rtb_Message;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel Tssl_Count;
        private CheckBox Cb_Enable;
    }
}
