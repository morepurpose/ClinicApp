namespace Clinic
{
    partial class Patients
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
            label4 = new Label();
            label5 = new Label();
            panel1 = new Panel();
            label13 = new Label();
            label7 = new Label();
            label6 = new Label();
            label3 = new Label();
            label2 = new Label();
            PatNameTb = new TextBox();
            label9 = new Label();
            PatGenCb = new ComboBox();
            label10 = new Label();
            PatDOB = new DateTimePicker();
            PatPhoneTb = new TextBox();
            PatHIVCb = new ComboBox();
            PatAlTb = new TextBox();
            label14 = new Label();
            PatAddTb = new TextBox();
            DelBtn = new Button();
            AddBtn = new Button();
            EditBtn = new Button();
            PatientsDGV = new DataGridView();
            label1 = new Label();
            label8 = new Label();
            label11 = new Label();
            label12 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PatientsDGV).BeginInit();
            SuspendLayout();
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
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(78, 74);
            label4.TabIndex = 11;
            label4.Text = "H";
            label4.TextAlign = ContentAlignment.TopCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Red;
            label5.FlatStyle = FlatStyle.System;
            label5.Font = new Font("Arial", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(1143, 21);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(34, 35);
            label5.TabIndex = 17;
            label5.Text = "X";
            label5.TextAlign = ContentAlignment.TopCenter;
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
            panel1.Margin = new Padding(4, 2, 4, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(254, 675);
            panel1.TabIndex = 15;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.LightGray;
            label13.FlatStyle = FlatStyle.System;
            label13.Font = new Font("Arial", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.Black;
            label13.Location = new Point(78, 601);
            label13.Name = "label13";
            label13.Size = new Size(111, 32);
            label13.TabIndex = 20;
            label13.Text = "Log Out";
            label13.TextAlign = ContentAlignment.TopCenter;
            label13.Click += label13_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.LightGray;
            label7.FlatStyle = FlatStyle.System;
            label7.Font = new Font("Arial", 20.25F);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(45, 361);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(179, 32);
            label7.TabIndex = 18;
            label7.Text = "Receptionists";
            label7.TextAlign = ContentAlignment.TopCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.LightGray;
            label6.FlatStyle = FlatStyle.System;
            label6.Font = new Font("Arial", 20.25F);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(45, 309);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(144, 32);
            label6.TabIndex = 17;
            label6.Text = "Laboratory";
            label6.TextAlign = ContentAlignment.TopCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.LightGray;
            label3.FlatStyle = FlatStyle.System;
            label3.Font = new Font("Arial", 20.25F);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(45, 257);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(109, 32);
            label3.TabIndex = 16;
            label3.Text = "Doctors";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.LightGray;
            label2.FlatStyle = FlatStyle.System;
            label2.Font = new Font("Arial", 20.25F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(45, 203);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(85, 32);
            label2.TabIndex = 15;
            label2.Text = "Home";
            label2.TextAlign = ContentAlignment.TopCenter;
            label2.Click += label2_Click;
            // 
            // PatNameTb
            // 
            PatNameTb.Location = new Point(298, 135);
            PatNameTb.Margin = new Padding(4, 2, 4, 2);
            PatNameTb.Name = "PatNameTb";
            PatNameTb.Size = new Size(190, 22);
            PatNameTb.TabIndex = 19;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.White;
            label9.FlatStyle = FlatStyle.System;
            label9.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Red;
            label9.Location = new Point(298, 109);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(103, 18);
            label9.TabIndex = 18;
            label9.Text = "Patient Name";
            label9.TextAlign = ContentAlignment.TopCenter;
            // 
            // PatGenCb
            // 
            PatGenCb.FormattingEnabled = true;
            PatGenCb.Items.AddRange(new object[] { "Male", "Female" });
            PatGenCb.Location = new Point(524, 135);
            PatGenCb.Margin = new Padding(4, 2, 4, 2);
            PatGenCb.Name = "PatGenCb";
            PatGenCb.Size = new Size(112, 24);
            PatGenCb.TabIndex = 20;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.White;
            label10.FlatStyle = FlatStyle.System;
            label10.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Red;
            label10.Location = new Point(524, 114);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(60, 18);
            label10.TabIndex = 21;
            label10.Text = "Gender";
            label10.TextAlign = ContentAlignment.TopCenter;
            // 
            // PatDOB
            // 
            PatDOB.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PatDOB.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PatDOB.Format = DateTimePickerFormat.Short;
            PatDOB.Location = new Point(298, 211);
            PatDOB.Margin = new Padding(4, 2, 4, 2);
            PatDOB.Name = "PatDOB";
            PatDOB.Size = new Size(190, 27);
            PatDOB.TabIndex = 22;
            PatDOB.Value = new DateTime(2025, 9, 26, 19, 59, 34, 0);
            // 
            // PatPhoneTb
            // 
            PatPhoneTb.Location = new Point(524, 211);
            PatPhoneTb.Margin = new Padding(4, 2, 4, 2);
            PatPhoneTb.Name = "PatPhoneTb";
            PatPhoneTb.Size = new Size(241, 22);
            PatPhoneTb.TabIndex = 25;
            // 
            // PatHIVCb
            // 
            PatHIVCb.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PatHIVCb.FormattingEnabled = true;
            PatHIVCb.Items.AddRange(new object[] { "Positive", "Negative" });
            PatHIVCb.Location = new Point(654, 132);
            PatHIVCb.Margin = new Padding(4, 2, 4, 2);
            PatHIVCb.Name = "PatHIVCb";
            PatHIVCb.Size = new Size(112, 27);
            PatHIVCb.TabIndex = 26;
            PatHIVCb.Text = "HIV";
            // 
            // PatAlTb
            // 
            PatAlTb.Location = new Point(794, 137);
            PatAlTb.Margin = new Padding(4, 2, 4, 2);
            PatAlTb.Multiline = true;
            PatAlTb.Name = "PatAlTb";
            PatAlTb.Size = new Size(154, 98);
            PatAlTb.TabIndex = 28;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.White;
            label14.FlatStyle = FlatStyle.System;
            label14.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.Red;
            label14.Location = new Point(794, 114);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(69, 18);
            label14.TabIndex = 29;
            label14.Text = "Allergies";
            label14.TextAlign = ContentAlignment.TopCenter;
            // 
            // PatAddTb
            // 
            PatAddTb.Location = new Point(985, 137);
            PatAddTb.Margin = new Padding(4, 2, 4, 2);
            PatAddTb.Multiline = true;
            PatAddTb.Name = "PatAddTb";
            PatAddTb.Size = new Size(154, 98);
            PatAddTb.TabIndex = 30;
            // 
            // DelBtn
            // 
            DelBtn.BackColor = Color.Red;
            DelBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DelBtn.ForeColor = Color.White;
            DelBtn.Location = new Point(492, 277);
            DelBtn.Margin = new Padding(4, 2, 4, 2);
            DelBtn.Name = "DelBtn";
            DelBtn.Size = new Size(112, 53);
            DelBtn.TabIndex = 31;
            DelBtn.Text = "Delete";
            DelBtn.UseVisualStyleBackColor = false;
            DelBtn.Click += DelBtn_Click;
            // 
            // AddBtn
            // 
            AddBtn.BackColor = Color.Black;
            AddBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddBtn.ForeColor = Color.White;
            AddBtn.Location = new Point(654, 277);
            AddBtn.Margin = new Padding(4, 2, 4, 2);
            AddBtn.Name = "AddBtn";
            AddBtn.Size = new Size(112, 53);
            AddBtn.TabIndex = 32;
            AddBtn.Text = "Add";
            AddBtn.UseVisualStyleBackColor = false;
            AddBtn.Click += AddBtn_Click;
            // 
            // EditBtn
            // 
            EditBtn.BackColor = Color.Green;
            EditBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EditBtn.ForeColor = Color.White;
            EditBtn.Location = new Point(822, 277);
            EditBtn.Margin = new Padding(4, 2, 4, 2);
            EditBtn.Name = "EditBtn";
            EditBtn.Size = new Size(112, 53);
            EditBtn.TabIndex = 33;
            EditBtn.Text = "Edit";
            EditBtn.UseVisualStyleBackColor = false;
            EditBtn.Click += EditBtn_Click;
            // 
            // PatientsDGV
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.White;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            PatientsDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            PatientsDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            PatientsDGV.BackgroundColor = SystemColors.Window;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Gray;
            dataGridViewCellStyle2.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            PatientsDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            PatientsDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.Gray;
            dataGridViewCellStyle3.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            PatientsDGV.DefaultCellStyle = dataGridViewCellStyle3;
            PatientsDGV.GridColor = Color.Black;
            PatientsDGV.Location = new Point(261, 335);
            PatientsDGV.Name = "PatientsDGV";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.Gray;
            dataGridViewCellStyle4.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            PatientsDGV.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.BackColor = Color.Gray;
            dataGridViewCellStyle5.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            PatientsDGV.RowsDefaultCellStyle = dataGridViewCellStyle5;
            PatientsDGV.Size = new Size(936, 326);
            PatientsDGV.TabIndex = 100;
            PatientsDGV.CellContentClick += PatientsDGV_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.FlatStyle = FlatStyle.System;
            label1.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(298, 191);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(95, 18);
            label1.TabIndex = 101;
            label1.Text = "Date of Birth";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.White;
            label8.FlatStyle = FlatStyle.System;
            label8.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Red;
            label8.Location = new Point(524, 191);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(53, 18);
            label8.TabIndex = 102;
            label8.Text = "Phone";
            label8.TextAlign = ContentAlignment.TopCenter;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.White;
            label11.FlatStyle = FlatStyle.System;
            label11.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Red;
            label11.Location = new Point(985, 109);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(67, 18);
            label11.TabIndex = 103;
            label11.Text = "Address";
            label11.TextAlign = ContentAlignment.TopCenter;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.White;
            label12.FlatStyle = FlatStyle.System;
            label12.Font = new Font("Arial", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(557, 39);
            label12.Name = "label12";
            label12.Size = new Size(346, 32);
            label12.TabIndex = 104;
            label12.Text = "Clinic Management System";
            label12.TextAlign = ContentAlignment.TopCenter;
            // 
            // Patients
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1208, 675);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label8);
            Controls.Add(label1);
            Controls.Add(PatientsDGV);
            Controls.Add(EditBtn);
            Controls.Add(AddBtn);
            Controls.Add(DelBtn);
            Controls.Add(PatAddTb);
            Controls.Add(label14);
            Controls.Add(PatAlTb);
            Controls.Add(PatHIVCb);
            Controls.Add(PatPhoneTb);
            Controls.Add(PatDOB);
            Controls.Add(label10);
            Controls.Add(PatGenCb);
            Controls.Add(PatNameTb);
            Controls.Add(label9);
            Controls.Add(label5);
            Controls.Add(panel1);
            Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 2, 4, 2);
            Name = "Patients";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Patients";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PatientsDGV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private Label label5;
        private Panel panel1;
        private Label label7;
        private Label label6;
        private Label label3;
        private Label label2;
        private TextBox PatNameTb;
        private Label label9;
        private ComboBox PatGenCb;
        private Label label10;
        private DateTimePicker PatDOB;
        private TextBox PatPhoneTb;
        private ComboBox PatHIVCb;
        private TextBox PatAlTb;
        private Label label14;
        private TextBox PatAddTb;
        private Button DelBtn;
        private Button AddBtn;
        private Button EditBtn;
        private DataGridView PatientsDGV;
        private Label label1;
        private Label label8;
        private Label label11;
        private Label label12;
        private Label label13;
    }
}