namespace Clinic
{
    partial class Home
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            label1 = new Label();
            label5 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            label8 = new Label();
            ReceLbl = new Label();
            LabLbl = new Label();
            DoctorLbl = new Label();
            PatLbl = new Label();
            label4 = new Label();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            panel3 = new Panel();
            panel6 = new Panel();
            LabTestLbl = new Label();
            label6 = new Label();
            panel5 = new Panel();
            DocNumLbl = new Label();
            label3 = new Label();
            panel4 = new Panel();
            PatNumLbl = new Label();
            label2 = new Label();
            panel7 = new Panel();
            HIVLbl = new Label();
            label7 = new Label();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.FlatStyle = FlatStyle.System;
            label1.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(553, 39);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(371, 32);
            label1.TabIndex = 13;
            label1.Text = "Clinic Management System";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Red;
            label5.FlatStyle = FlatStyle.System;
            label5.Font = new Font("Arial", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(1144, 19);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(34, 35);
            label5.TabIndex = 14;
            label5.Text = "X";
            label5.TextAlign = ContentAlignment.TopCenter;
            label5.Click += label5_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(ReceLbl);
            panel1.Controls.Add(LabLbl);
            panel1.Controls.Add(DoctorLbl);
            panel1.Controls.Add(PatLbl);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(254, 675);
            panel1.TabIndex = 35;
            // 
            // panel2
            // 
            panel2.Location = new Point(258, 411);
            panel2.Name = "panel2";
            panel2.Size = new Size(938, 264);
            panel2.TabIndex = 36;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.LightGray;
            label8.FlatStyle = FlatStyle.System;
            label8.Font = new Font("Arial", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(78, 582);
            label8.Name = "label8";
            label8.Size = new Size(111, 32);
            label8.TabIndex = 19;
            label8.Text = "Log Out";
            label8.TextAlign = ContentAlignment.TopCenter;
            label8.Click += label8_Click;
            // 
            // ReceLbl
            // 
            ReceLbl.AutoSize = true;
            ReceLbl.BackColor = Color.LightGray;
            ReceLbl.FlatStyle = FlatStyle.System;
            ReceLbl.Font = new Font("Arial", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ReceLbl.ForeColor = Color.Black;
            ReceLbl.Location = new Point(45, 359);
            ReceLbl.Name = "ReceLbl";
            ReceLbl.Size = new Size(179, 32);
            ReceLbl.TabIndex = 18;
            ReceLbl.Text = "Receptionists";
            ReceLbl.TextAlign = ContentAlignment.TopCenter;
            ReceLbl.Click += ReceLbl_Click;
            // 
            // LabLbl
            // 
            LabLbl.AutoSize = true;
            LabLbl.BackColor = Color.LightGray;
            LabLbl.FlatStyle = FlatStyle.System;
            LabLbl.Font = new Font("Arial", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LabLbl.ForeColor = Color.Black;
            LabLbl.Location = new Point(45, 307);
            LabLbl.Name = "LabLbl";
            LabLbl.Size = new Size(144, 32);
            LabLbl.TabIndex = 17;
            LabLbl.Text = "Laboratory";
            LabLbl.TextAlign = ContentAlignment.TopCenter;
            LabLbl.Click += LabLbl_Click;
            // 
            // DoctorLbl
            // 
            DoctorLbl.AutoSize = true;
            DoctorLbl.BackColor = Color.LightGray;
            DoctorLbl.FlatStyle = FlatStyle.System;
            DoctorLbl.Font = new Font("Arial", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DoctorLbl.ForeColor = Color.Black;
            DoctorLbl.Location = new Point(45, 254);
            DoctorLbl.Name = "DoctorLbl";
            DoctorLbl.Size = new Size(109, 32);
            DoctorLbl.TabIndex = 16;
            DoctorLbl.Text = "Doctors";
            DoctorLbl.TextAlign = ContentAlignment.TopCenter;
            DoctorLbl.Click += DoctorLbl_Click;
            // 
            // PatLbl
            // 
            PatLbl.AutoSize = true;
            PatLbl.BackColor = Color.LightGray;
            PatLbl.FlatStyle = FlatStyle.System;
            PatLbl.Font = new Font("Arial", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PatLbl.ForeColor = Color.Black;
            PatLbl.Location = new Point(45, 202);
            PatLbl.Name = "PatLbl";
            PatLbl.Size = new Size(112, 32);
            PatLbl.TabIndex = 15;
            PatLbl.Text = "Patients";
            PatLbl.TextAlign = ContentAlignment.TopCenter;
            PatLbl.Click += PatLbl_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.FlatStyle = FlatStyle.System;
            label4.Font = new Font("Arial", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Red;
            label4.Location = new Point(79, 39);
            label4.Name = "label4";
            label4.Size = new Size(78, 74);
            label4.TabIndex = 11;
            label4.Text = "H";
            label4.TextAlign = ContentAlignment.TopCenter;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Black;
            panel3.Controls.Add(panel6);
            panel3.Controls.Add(panel5);
            panel3.Controls.Add(panel4);
            panel3.Location = new Point(258, 480);
            panel3.Name = "panel3";
            panel3.Size = new Size(948, 195);
            panel3.TabIndex = 36;
            // 
            // panel6
            // 
            panel6.BackColor = Color.White;
            panel6.Controls.Add(LabTestLbl);
            panel6.Controls.Add(label6);
            panel6.ForeColor = Color.White;
            panel6.Location = new Point(686, 46);
            panel6.Name = "panel6";
            panel6.Size = new Size(234, 122);
            panel6.TabIndex = 2;
            // 
            // LabTestLbl
            // 
            LabTestLbl.AutoSize = true;
            LabTestLbl.BackColor = Color.White;
            LabTestLbl.FlatStyle = FlatStyle.System;
            LabTestLbl.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabTestLbl.ForeColor = Color.Orange;
            LabTestLbl.Location = new Point(69, 56);
            LabTestLbl.Margin = new Padding(2, 0, 2, 0);
            LabTestLbl.Name = "LabTestLbl";
            LabTestLbl.Size = new Size(102, 19);
            LabTestLbl.TabIndex = 39;
            LabTestLbl.Text = "HIV Patients";
            LabTestLbl.TextAlign = ContentAlignment.TopCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.FlatStyle = FlatStyle.System;
            label6.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Red;
            label6.Location = new Point(31, 17);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(176, 24);
            label6.TabIndex = 37;
            label6.Text = "Labroratory Test";
            label6.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(DocNumLbl);
            panel5.Controls.Add(label3);
            panel5.ForeColor = Color.White;
            panel5.Location = new Point(374, 46);
            panel5.Name = "panel5";
            panel5.Size = new Size(234, 122);
            panel5.TabIndex = 1;
            // 
            // DocNumLbl
            // 
            DocNumLbl.AutoSize = true;
            DocNumLbl.BackColor = Color.White;
            DocNumLbl.FlatStyle = FlatStyle.System;
            DocNumLbl.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DocNumLbl.ForeColor = Color.Orange;
            DocNumLbl.Location = new Point(62, 56);
            DocNumLbl.Margin = new Padding(2, 0, 2, 0);
            DocNumLbl.Name = "DocNumLbl";
            DocNumLbl.Size = new Size(102, 19);
            DocNumLbl.TabIndex = 39;
            DocNumLbl.Text = "HIV Patients";
            DocNumLbl.TextAlign = ContentAlignment.TopCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.FlatStyle = FlatStyle.System;
            label3.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Red;
            label3.Location = new Point(62, 17);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(90, 24);
            label3.TabIndex = 37;
            label3.Text = "Doctors";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(PatNumLbl);
            panel4.Controls.Add(label2);
            panel4.ForeColor = Color.White;
            panel4.Location = new Point(57, 46);
            panel4.Name = "panel4";
            panel4.Size = new Size(234, 122);
            panel4.TabIndex = 0;
            // 
            // PatNumLbl
            // 
            PatNumLbl.AutoSize = true;
            PatNumLbl.BackColor = Color.White;
            PatNumLbl.FlatStyle = FlatStyle.System;
            PatNumLbl.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PatNumLbl.ForeColor = Color.Orange;
            PatNumLbl.Location = new Point(59, 56);
            PatNumLbl.Margin = new Padding(2, 0, 2, 0);
            PatNumLbl.Name = "PatNumLbl";
            PatNumLbl.Size = new Size(102, 19);
            PatNumLbl.TabIndex = 39;
            PatNumLbl.Text = "HIV Patients";
            PatNumLbl.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.FlatStyle = FlatStyle.System;
            label2.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(69, 17);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(92, 24);
            label2.TabIndex = 37;
            label2.Text = "Patients";
            label2.TextAlign = ContentAlignment.TopCenter;
            label2.Click += label2_Click;
            // 
            // panel7
            // 
            panel7.BackColor = Color.Orange;
            panel7.Controls.Add(HIVLbl);
            panel7.Controls.Add(label7);
            panel7.ForeColor = Color.White;
            panel7.Location = new Point(632, 342);
            panel7.Name = "panel7";
            panel7.Size = new Size(234, 122);
            panel7.TabIndex = 37;
            // 
            // HIVLbl
            // 
            HIVLbl.AutoSize = true;
            HIVLbl.BackColor = Color.Orange;
            HIVLbl.FlatStyle = FlatStyle.System;
            HIVLbl.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            HIVLbl.ForeColor = Color.White;
            HIVLbl.Location = new Point(62, 61);
            HIVLbl.Margin = new Padding(2, 0, 2, 0);
            HIVLbl.Name = "HIVLbl";
            HIVLbl.Size = new Size(102, 19);
            HIVLbl.TabIndex = 38;
            HIVLbl.Text = "HIV Patients";
            HIVLbl.TextAlign = ContentAlignment.TopCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Orange;
            label7.FlatStyle = FlatStyle.System;
            label7.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Red;
            label7.Location = new Point(52, 20);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(130, 24);
            label7.TabIndex = 37;
            label7.Text = "HIV Patients";
            label7.TextAlign = ContentAlignment.TopCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(271, 78);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(925, 256);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 38;
            pictureBox1.TabStop = false;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1208, 675);
            Controls.Add(pictureBox1);
            Controls.Add(panel7);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(label5);
            Controls.Add(label1);
            Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.None;
            Name = "Home";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Home";
            Load += Home_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label5;
        private Panel panel1;
        private Label label8;
        private Label ReceLbl;
        private Label LabLbl;
        private Label DoctorLbl;
        private Label PatLbl;
        private Label label4;
        private Panel panel2;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Panel panel3;
        private Panel panel6;
        private Label label6;
        private Panel panel5;
        private Label label3;
        private Panel panel4;
        private Label label2;
        private Panel panel7;
        private Label HIVLbl;
        private Label label7;
        private Label LabTestLbl;
        private Label DocNumLbl;
        private Label PatNumLbl;
        private PictureBox pictureBox1;
    }
}