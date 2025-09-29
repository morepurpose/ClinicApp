namespace Clinic
{
    partial class Doctors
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            EditBtn = new Button();
            AddBtn = new Button();
            DelBtn = new Button();
            DocAddTb = new TextBox();
            label14 = new Label();
            DocExpTb = new TextBox();
            DocSpecCb = new ComboBox();
            DocPhoneTb = new TextBox();
            label12 = new Label();
            DocDOB = new DateTimePicker();
            label10 = new Label();
            DNameTb = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label3 = new Label();
            label2 = new Label();
            DocGenCb = new ComboBox();
            label5 = new Label();
            label1 = new Label();
            panel1 = new Panel();
            label13 = new Label();
            label4 = new Label();
            DocPassWordTb = new TextBox();
            label15 = new Label();
            DoctorsDGV = new DataGridView();
            label8 = new Label();
            label9 = new Label();
            label11 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DoctorsDGV).BeginInit();
            SuspendLayout();
            // 
            // EditBtn
            // 
            EditBtn.BackColor = Color.Green;
            EditBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EditBtn.ForeColor = Color.White;
            EditBtn.Location = new Point(833, 278);
            EditBtn.Margin = new Padding(3, 2, 3, 2);
            EditBtn.Name = "EditBtn";
            EditBtn.Size = new Size(112, 54);
            EditBtn.TabIndex = 52;
            EditBtn.Text = "Edit";
            EditBtn.UseVisualStyleBackColor = false;
            EditBtn.Click += EditBtn_Click;
            // 
            // AddBtn
            // 
            AddBtn.BackColor = Color.Black;
            AddBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddBtn.ForeColor = Color.White;
            AddBtn.Location = new Point(665, 278);
            AddBtn.Margin = new Padding(3, 2, 3, 2);
            AddBtn.Name = "AddBtn";
            AddBtn.Size = new Size(112, 54);
            AddBtn.TabIndex = 51;
            AddBtn.Text = "Add";
            AddBtn.UseVisualStyleBackColor = false;
            AddBtn.Click += AddBtn_Click;
            // 
            // DelBtn
            // 
            DelBtn.BackColor = Color.Red;
            DelBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DelBtn.ForeColor = Color.White;
            DelBtn.Location = new Point(503, 278);
            DelBtn.Margin = new Padding(3, 2, 3, 2);
            DelBtn.Name = "DelBtn";
            DelBtn.Size = new Size(112, 54);
            DelBtn.TabIndex = 50;
            DelBtn.Text = "Delete";
            DelBtn.UseVisualStyleBackColor = false;
            DelBtn.Click += DelBtn_Click;
            // 
            // DocAddTb
            // 
            DocAddTb.Location = new Point(987, 138);
            DocAddTb.Margin = new Padding(3, 2, 3, 2);
            DocAddTb.Multiline = true;
            DocAddTb.Name = "DocAddTb";
            DocAddTb.Size = new Size(155, 98);
            DocAddTb.TabIndex = 49;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.White;
            label14.FlatStyle = FlatStyle.System;
            label14.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.Red;
            label14.Location = new Point(987, 115);
            label14.Name = "label14";
            label14.Size = new Size(67, 18);
            label14.TabIndex = 48;
            label14.Text = "Address";
            label14.TextAlign = ContentAlignment.TopCenter;
            // 
            // DocExpTb
            // 
            DocExpTb.Location = new Point(806, 137);
            DocExpTb.Margin = new Padding(3, 2, 3, 2);
            DocExpTb.Multiline = true;
            DocExpTb.Name = "DocExpTb";
            DocExpTb.Size = new Size(155, 26);
            DocExpTb.TabIndex = 47;
            // 
            // DocSpecCb
            // 
            DocSpecCb.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DocSpecCb.FormattingEnabled = true;
            DocSpecCb.Items.AddRange(new object[] { "Urology", "Gemecology", "Surgery", "Ophtalmo", "Dermato", "Generalist", "" });
            DocSpecCb.Location = new Point(653, 136);
            DocSpecCb.Margin = new Padding(3, 2, 3, 2);
            DocSpecCb.Name = "DocSpecCb";
            DocSpecCb.Size = new Size(124, 27);
            DocSpecCb.TabIndex = 45;
            DocSpecCb.Text = "Specialisation";
            // 
            // DocPhoneTb
            // 
            DocPhoneTb.Location = new Point(535, 212);
            DocPhoneTb.Margin = new Padding(3, 2, 3, 2);
            DocPhoneTb.Name = "DocPhoneTb";
            DocPhoneTb.Size = new Size(241, 22);
            DocPhoneTb.TabIndex = 44;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.White;
            label12.FlatStyle = FlatStyle.System;
            label12.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Red;
            label12.Location = new Point(535, 191);
            label12.Name = "label12";
            label12.Size = new Size(53, 18);
            label12.TabIndex = 43;
            label12.Text = "Phone";
            label12.TextAlign = ContentAlignment.TopCenter;
            // 
            // DocDOB
            // 
            DocDOB.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DocDOB.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DocDOB.Format = DateTimePickerFormat.Short;
            DocDOB.Location = new Point(308, 212);
            DocDOB.Margin = new Padding(3, 2, 3, 2);
            DocDOB.Name = "DocDOB";
            DocDOB.Size = new Size(189, 27);
            DocDOB.TabIndex = 41;
            DocDOB.Value = new DateTime(2025, 9, 26, 19, 59, 34, 0);
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.White;
            label10.FlatStyle = FlatStyle.System;
            label10.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Red;
            label10.Location = new Point(535, 115);
            label10.Name = "label10";
            label10.Size = new Size(60, 18);
            label10.TabIndex = 40;
            label10.Text = "Gender";
            label10.TextAlign = ContentAlignment.TopCenter;
            // 
            // DNameTb
            // 
            DNameTb.Location = new Point(308, 137);
            DNameTb.Margin = new Padding(3, 2, 3, 2);
            DNameTb.Name = "DNameTb";
            DNameTb.Size = new Size(189, 22);
            DNameTb.TabIndex = 38;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.LightGray;
            label7.FlatStyle = FlatStyle.System;
            label7.Font = new Font("Arial", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(45, 359);
            label7.Name = "label7";
            label7.Size = new Size(179, 32);
            label7.TabIndex = 18;
            label7.Text = "Receptionists";
            label7.TextAlign = ContentAlignment.TopCenter;
            label7.Click += label7_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.LightGray;
            label6.FlatStyle = FlatStyle.System;
            label6.Font = new Font("Arial", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(45, 307);
            label6.Name = "label6";
            label6.Size = new Size(144, 32);
            label6.TabIndex = 17;
            label6.Text = "Laboratory";
            label6.TextAlign = ContentAlignment.TopCenter;
            label6.Click += label6_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.LightGray;
            label3.FlatStyle = FlatStyle.System;
            label3.Font = new Font("Arial", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(45, 254);
            label3.Name = "label3";
            label3.Size = new Size(109, 32);
            label3.TabIndex = 16;
            label3.Text = "Doctors";
            label3.TextAlign = ContentAlignment.TopCenter;
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.LightGray;
            label2.FlatStyle = FlatStyle.System;
            label2.Font = new Font("Arial", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(45, 202);
            label2.Name = "label2";
            label2.Size = new Size(112, 32);
            label2.TabIndex = 15;
            label2.Text = "Patients";
            label2.TextAlign = ContentAlignment.TopCenter;
            label2.Click += label2_Click;
            // 
            // DocGenCb
            // 
            DocGenCb.FormattingEnabled = true;
            DocGenCb.Items.AddRange(new object[] { "Male", "Female" });
            DocGenCb.Location = new Point(535, 137);
            DocGenCb.Margin = new Padding(3, 2, 3, 2);
            DocGenCb.Name = "DocGenCb";
            DocGenCb.Size = new Size(112, 24);
            DocGenCb.TabIndex = 39;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Red;
            label5.FlatStyle = FlatStyle.System;
            label5.Font = new Font("Arial", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(1154, 22);
            label5.Name = "label5";
            label5.Size = new Size(34, 35);
            label5.TabIndex = 36;
            label5.Text = "X";
            label5.TextAlign = ContentAlignment.TopCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.FlatStyle = FlatStyle.System;
            label1.Font = new Font("Arial", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(533, 39);
            label1.Name = "label1";
            label1.Size = new Size(346, 32);
            label1.TabIndex = 35;
            label1.Text = "Clinic Management System";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.Controls.Add(label13);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(254, 675);
            panel1.TabIndex = 34;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.LightGray;
            label13.FlatStyle = FlatStyle.System;
            label13.Font = new Font("Arial", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.Black;
            label13.Location = new Point(79, 587);
            label13.Name = "label13";
            label13.Size = new Size(111, 32);
            label13.TabIndex = 21;
            label13.Text = "Log Out";
            label13.TextAlign = ContentAlignment.TopCenter;
            label13.Click += label13_Click;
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
            // DocPassWordTb
            // 
            DocPassWordTb.Location = new Point(806, 212);
            DocPassWordTb.Margin = new Padding(3, 2, 3, 2);
            DocPassWordTb.Multiline = true;
            DocPassWordTb.Name = "DocPassWordTb";
            DocPassWordTb.Size = new Size(155, 26);
            DocPassWordTb.TabIndex = 54;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = Color.White;
            label15.FlatStyle = FlatStyle.System;
            label15.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.Red;
            label15.Location = new Point(806, 191);
            label15.Name = "label15";
            label15.Size = new Size(78, 18);
            label15.TabIndex = 53;
            label15.Text = "Password";
            label15.TextAlign = ContentAlignment.TopCenter;
            // 
            // DoctorsDGV
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.White;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            DoctorsDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            DoctorsDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DoctorsDGV.BackgroundColor = SystemColors.Window;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Gray;
            dataGridViewCellStyle2.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            DoctorsDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            DoctorsDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.Gray;
            dataGridViewCellStyle3.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            DoctorsDGV.DefaultCellStyle = dataGridViewCellStyle3;
            DoctorsDGV.GridColor = Color.Black;
            DoctorsDGV.Location = new Point(260, 337);
            DoctorsDGV.Name = "DoctorsDGV";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.Gray;
            dataGridViewCellStyle4.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            DoctorsDGV.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.BackColor = Color.Gray;
            dataGridViewCellStyle5.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            DoctorsDGV.RowsDefaultCellStyle = dataGridViewCellStyle5;
            DoctorsDGV.Size = new Size(936, 326);
            DoctorsDGV.TabIndex = 100;
            DoctorsDGV.CellContentClick += DoctorsDGV_CellContentClick;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.White;
            label8.FlatStyle = FlatStyle.System;
            label8.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Red;
            label8.Location = new Point(308, 191);
            label8.Name = "label8";
            label8.Size = new Size(98, 18);
            label8.TabIndex = 101;
            label8.Text = "Date Of Birth";
            label8.TextAlign = ContentAlignment.TopCenter;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.White;
            label9.FlatStyle = FlatStyle.System;
            label9.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Red;
            label9.Location = new Point(308, 115);
            label9.Name = "label9";
            label9.Size = new Size(101, 18);
            label9.TabIndex = 102;
            label9.Text = "Doctor Name";
            label9.TextAlign = ContentAlignment.TopCenter;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.White;
            label11.FlatStyle = FlatStyle.System;
            label11.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Red;
            label11.Location = new Point(806, 115);
            label11.Name = "label11";
            label11.Size = new Size(87, 18);
            label11.TabIndex = 103;
            label11.Text = "Experience";
            label11.TextAlign = ContentAlignment.TopCenter;
            // 
            // Doctors
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1208, 675);
            Controls.Add(label11);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(DoctorsDGV);
            Controls.Add(DocPassWordTb);
            Controls.Add(label15);
            Controls.Add(EditBtn);
            Controls.Add(AddBtn);
            Controls.Add(DelBtn);
            Controls.Add(DocAddTb);
            Controls.Add(label14);
            Controls.Add(DocExpTb);
            Controls.Add(DocSpecCb);
            Controls.Add(DocPhoneTb);
            Controls.Add(label12);
            Controls.Add(DocDOB);
            Controls.Add(label10);
            Controls.Add(DNameTb);
            Controls.Add(DocGenCb);
            Controls.Add(label5);
            Controls.Add(label1);
            Controls.Add(panel1);
            Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.None;
            Name = "Doctors";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DoctorsDGV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button EditBtn;
        private Button AddBtn;
        private Button DelBtn;
        private TextBox DocAddTb;
        private Label label14;
        private TextBox DocExpTb;
        private ComboBox DocSpecCb;
        private TextBox DocPhoneTb;
        private Label label12;
        private DateTimePicker DocDOB;
        private Label label10;
        private TextBox DNameTb;
        private Label label7;
        private Label label6;
        private Label label3;
        private Label label2;
        private ComboBox DocGenCb;
        private Label label5;
        private Label label1;
        private Panel panel1;
        private Label label4;
        private TextBox DocPassWordTb;
        private Label label15;
        private DataGridView DoctorsDGV;
        private Label label8;
        private Label label9;
        private Label label11;
        private Label label13;
    }
}