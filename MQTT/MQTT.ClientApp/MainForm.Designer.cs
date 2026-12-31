namespace MQTT.ClientApp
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
            Btn_DisConnect = new Button();
            Tb_Password = new TextBox();
            label3 = new Label();
            Tb_User = new TextBox();
            label4 = new Label();
            Btn_Connect = new Button();
            Tb_Port = new TextBox();
            label2 = new Label();
            Tb_IP = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            CbQoS = new ComboBox();
            label7 = new Label();
            Btn_Send = new Button();
            panel2 = new Panel();
            Rtb_Content = new RichTextBox();
            Btn_UnSubscript = new Button();
            Btn_Subscript = new Button();
            label5 = new Label();
            Tb_Topic = new TextBox();
            label6 = new Label();
            groupBox3 = new GroupBox();
            panel1 = new Panel();
            Rtb_Message = new RichTextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            panel2.SuspendLayout();
            groupBox3.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Cb_Enable);
            groupBox1.Controls.Add(Btn_DisConnect);
            groupBox1.Controls.Add(Tb_Password);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(Tb_User);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(Btn_Connect);
            groupBox1.Controls.Add(Tb_Port);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(Tb_IP);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(21, 15);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(552, 100);
            groupBox1.TabIndex = 1;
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
            // Btn_DisConnect
            // 
            Btn_DisConnect.Location = new Point(469, 24);
            Btn_DisConnect.Name = "Btn_DisConnect";
            Btn_DisConnect.Size = new Size(75, 23);
            Btn_DisConnect.TabIndex = 9;
            Btn_DisConnect.Text = "断开连接";
            Btn_DisConnect.UseVisualStyleBackColor = true;
            Btn_DisConnect.Click += Btn_DisConnect_Click;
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
            // Btn_Connect
            // 
            Btn_Connect.Location = new Point(390, 24);
            Btn_Connect.Name = "Btn_Connect";
            Btn_Connect.Size = new Size(75, 23);
            Btn_Connect.TabIndex = 4;
            Btn_Connect.Text = "建立连接";
            Btn_Connect.UseVisualStyleBackColor = true;
            Btn_Connect.Click += Btn_Connect_Click;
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
            groupBox2.Controls.Add(CbQoS);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(Btn_Send);
            groupBox2.Controls.Add(panel2);
            groupBox2.Controls.Add(Btn_UnSubscript);
            groupBox2.Controls.Add(Btn_Subscript);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(Tb_Topic);
            groupBox2.Controls.Add(label6);
            groupBox2.Location = new Point(21, 123);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(552, 145);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "发布订阅";
            // 
            // CbQoS
            // 
            CbQoS.DropDownStyle = ComboBoxStyle.DropDownList;
            CbQoS.FormattingEnabled = true;
            CbQoS.Location = new Point(279, 22);
            CbQoS.Name = "CbQoS";
            CbQoS.Size = new Size(101, 25);
            CbQoS.TabIndex = 15;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(13, 68);
            label7.Name = "label7";
            label7.Size = new Size(89, 17);
            label7.TabIndex = 14;
            label7.Text = "内容Content：";
            // 
            // Btn_Send
            // 
            Btn_Send.Location = new Point(471, 66);
            Btn_Send.Name = "Btn_Send";
            Btn_Send.Size = new Size(75, 61);
            Btn_Send.TabIndex = 13;
            Btn_Send.Text = "发布主题";
            Btn_Send.UseVisualStyleBackColor = true;
            Btn_Send.Click += Btn_Send_Click;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(Rtb_Content);
            panel2.Location = new Point(105, 65);
            panel2.Name = "panel2";
            panel2.Size = new Size(360, 63);
            panel2.TabIndex = 12;
            // 
            // Rtb_Content
            // 
            Rtb_Content.BorderStyle = BorderStyle.None;
            Rtb_Content.Dock = DockStyle.Fill;
            Rtb_Content.Location = new Point(0, 0);
            Rtb_Content.Name = "Rtb_Content";
            Rtb_Content.Size = new Size(358, 61);
            Rtb_Content.TabIndex = 0;
            Rtb_Content.Text = "";
            // 
            // Btn_UnSubscript
            // 
            Btn_UnSubscript.Location = new Point(469, 24);
            Btn_UnSubscript.Name = "Btn_UnSubscript";
            Btn_UnSubscript.Size = new Size(75, 23);
            Btn_UnSubscript.TabIndex = 11;
            Btn_UnSubscript.Text = "取消订阅";
            Btn_UnSubscript.UseVisualStyleBackColor = true;
            Btn_UnSubscript.Click += Btn_UnSubscript_Click;
            // 
            // Btn_Subscript
            // 
            Btn_Subscript.Location = new Point(390, 24);
            Btn_Subscript.Name = "Btn_Subscript";
            Btn_Subscript.Size = new Size(75, 23);
            Btn_Subscript.TabIndex = 10;
            Btn_Subscript.Text = "订阅主题";
            Btn_Subscript.UseVisualStyleBackColor = true;
            Btn_Subscript.Click += Btn_Subscript_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(231, 27);
            label5.Name = "label5";
            label5.Size = new Size(45, 17);
            label5.TabIndex = 6;
            label5.Text = "QoS：";
            // 
            // Tb_Topic
            // 
            Tb_Topic.Location = new Point(105, 24);
            Tb_Topic.Name = "Tb_Topic";
            Tb_Topic.Size = new Size(111, 23);
            Tb_Topic.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(26, 27);
            label6.Name = "label6";
            label6.Size = new Size(76, 17);
            label6.TabIndex = 4;
            label6.Text = "主题Topic：";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(panel1);
            groupBox3.Location = new Point(21, 275);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(552, 390);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "日志信息";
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
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(597, 676);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MQTT客户端";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            panel2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private CheckBox Cb_Enable;
        private Button Btn_DisConnect;
        private TextBox Tb_Password;
        private Label label3;
        private TextBox Tb_User;
        private Label label4;
        private Button Btn_Connect;
        private TextBox Tb_Port;
        private Label label2;
        private TextBox Tb_IP;
        private Label label1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Panel panel1;
        private RichTextBox Rtb_Message;
        private Label label5;
        private TextBox Tb_Topic;
        private Label label6;
        private Button Btn_UnSubscript;
        private Button Btn_Subscript;
        private Panel panel2;
        private RichTextBox Rtb_Content;
        private Button Btn_Send;
        private Label label7;
        private ComboBox CbQoS;
    }
}
