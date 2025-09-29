namespace Clinic
{
    partial class Login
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
            panel1 = new Panel();
            label3 = new Label();
            label5 = new Label();
            RoleCb = new ComboBox();
            UnameTb = new TextBox();
            PassTb = new TextBox();
            LoginBtn = new Button();
            ResetBtn = new Button();
            label4 = new Label();
            label1 = new Label();
            label2 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label5);
            panel1.Dock = DockStyle.Top;
            panel1.ForeColor = Color.LightGray;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2, 3, 2, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(538, 111);
            panel1.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Black;
            label3.FlatStyle = FlatStyle.System;
            label3.Font = new Font("Arial", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(74, 41);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(392, 34);
            label3.TabIndex = 16;
            label3.Text = "Clinic Management System";
            label3.TextAlign = ContentAlignment.TopCenter;
            label3.Click += label3_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Red;
            label5.FlatStyle = FlatStyle.System;
            label5.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(503, 11);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(24, 24);
            label5.TabIndex = 11;
            label5.Text = "X";
            label5.TextAlign = ContentAlignment.TopCenter;
            label5.Click += label5_Click;
            // 
            // RoleCb
            // 
            RoleCb.FormattingEnabled = true;
            RoleCb.Items.AddRange(new object[] { "Admin", "Doctors", "Receptionists" });
            RoleCb.Location = new Point(180, 300);
            RoleCb.Margin = new Padding(2, 3, 2, 3);
            RoleCb.Name = "RoleCb";
            RoleCb.Size = new Size(177, 24);
            RoleCb.TabIndex = 5;
            RoleCb.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // UnameTb
            // 
            UnameTb.Location = new Point(144, 377);
            UnameTb.Margin = new Padding(2, 3, 2, 3);
            UnameTb.Name = "UnameTb";
            UnameTb.Size = new Size(240, 22);
            UnameTb.TabIndex = 6;
            // 
            // PassTb
            // 
            PassTb.Location = new Point(144, 447);
            PassTb.Margin = new Padding(2, 3, 2, 3);
            PassTb.Name = "PassTb";
            PassTb.Size = new Size(240, 22);
            PassTb.TabIndex = 7;
            PassTb.TextChanged += PassTb_TextChanged;
            // 
            // LoginBtn
            // 
            LoginBtn.BackColor = Color.SeaGreen;
            LoginBtn.Font = new Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LoginBtn.ForeColor = Color.White;
            LoginBtn.Location = new Point(180, 488);
            LoginBtn.Margin = new Padding(2, 3, 2, 3);
            LoginBtn.Name = "LoginBtn";
            LoginBtn.Size = new Size(177, 51);
            LoginBtn.TabIndex = 8;
            LoginBtn.Text = "Login";
            LoginBtn.UseVisualStyleBackColor = false;
            LoginBtn.Click += button1_Click;
            // 
            // ResetBtn
            // 
            ResetBtn.BackColor = Color.White;
            ResetBtn.ForeColor = Color.Black;
            ResetBtn.Location = new Point(216, 544);
            ResetBtn.Margin = new Padding(2, 3, 2, 3);
            ResetBtn.Name = "ResetBtn";
            ResetBtn.Size = new Size(101, 33);
            ResetBtn.TabIndex = 9;
            ResetBtn.Text = "Reset";
            ResetBtn.UseVisualStyleBackColor = false;
            ResetBtn.Click += button2_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.FlatStyle = FlatStyle.System;
            label4.Font = new Font("Arial", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Red;
            label4.Location = new Point(233, 140);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(78, 74);
            label4.TabIndex = 10;
            label4.Text = "H";
            label4.TextAlign = ContentAlignment.TopCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.FlatStyle = FlatStyle.System;
            label1.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(144, 350);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(108, 24);
            label1.TabIndex = 14;
            label1.Text = "UserName";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.FlatStyle = FlatStyle.System;
            label2.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(144, 420);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(103, 24);
            label2.TabIndex = 15;
            label2.Text = "Password";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(538, 632);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(label4);
            Controls.Add(ResetBtn);
            Controls.Add(LoginBtn);
            Controls.Add(PassTb);
            Controls.Add(UnameTb);
            Controls.Add(RoleCb);
            Controls.Add(panel1);
            Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private ComboBox RoleCb;
        private TextBox UnameTb;
        private TextBox PassTb;
        private Button LoginBtn;
        private Button ResetBtn;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label1;
        private Label label2;
    }
}
