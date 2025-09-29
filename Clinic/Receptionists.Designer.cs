namespace Clinic
{
    partial class Receptionists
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
            ReceptionDGV = new DataGridView();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label3 = new Label();
            label2 = new Label();
            label4 = new Label();
            EditBtn = new Button();
            AddBtn = new Button();
            DelBtn = new Button();
            RAddressTb = new TextBox();
            textBox1 = new Label();
            RPhoneTb = new TextBox();
            textBox3 = new Label();
            RNameTb = new TextBox();
            textBox4 = new Label();
            label5 = new Label();
            label1 = new Label();
            panel1 = new Panel();
            RPasswordTb = new TextBox();
            textBox2 = new Label();
            ((System.ComponentModel.ISupportInitialize)ReceptionDGV).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // ReceptionDGV
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.White;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            ReceptionDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            ReceptionDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ReceptionDGV.BackgroundColor = SystemColors.Window;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Gray;
            dataGridViewCellStyle2.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            ReceptionDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            ReceptionDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.Gray;
            dataGridViewCellStyle3.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            ReceptionDGV.DefaultCellStyle = dataGridViewCellStyle3;
            ReceptionDGV.GridColor = Color.Black;
            ReceptionDGV.Location = new Point(258, 339);
            ReceptionDGV.Name = "ReceptionDGV";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.Gray;
            dataGridViewCellStyle4.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            ReceptionDGV.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.BackColor = Color.Gray;
            dataGridViewCellStyle5.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            ReceptionDGV.RowsDefaultCellStyle = dataGridViewCellStyle5;
            ReceptionDGV.Size = new Size(936, 326);
            ReceptionDGV.TabIndex = 99;
            ReceptionDGV.CellContentClick += ReceptionDGV_CellContentClick;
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
            // EditBtn
            // 
            EditBtn.BackColor = Color.Green;
            EditBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EditBtn.ForeColor = Color.White;
            EditBtn.Location = new Point(831, 280);
            EditBtn.Margin = new Padding(3, 2, 3, 2);
            EditBtn.Name = "EditBtn";
            EditBtn.Size = new Size(112, 54);
            EditBtn.TabIndex = 96;
            EditBtn.Text = "Edit";
            EditBtn.UseVisualStyleBackColor = false;
            EditBtn.Click += EditBtn_Click;
            // 
            // AddBtn
            // 
            AddBtn.BackColor = Color.Black;
            AddBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddBtn.ForeColor = Color.White;
            AddBtn.Location = new Point(663, 280);
            AddBtn.Margin = new Padding(3, 2, 3, 2);
            AddBtn.Name = "AddBtn";
            AddBtn.Size = new Size(112, 54);
            AddBtn.TabIndex = 95;
            AddBtn.Text = "Add";
            AddBtn.UseVisualStyleBackColor = false;
            AddBtn.Click += AddBtn_Click;
            // 
            // DelBtn
            // 
            DelBtn.BackColor = Color.Red;
            DelBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DelBtn.ForeColor = Color.White;
            DelBtn.Location = new Point(501, 280);
            DelBtn.Margin = new Padding(3, 2, 3, 2);
            DelBtn.Name = "DelBtn";
            DelBtn.Size = new Size(112, 54);
            DelBtn.TabIndex = 94;
            DelBtn.Text = "Delete";
            DelBtn.UseVisualStyleBackColor = false;
            DelBtn.Click += DelBtn_Click;
            // 
            // RAddressTb
            // 
            RAddressTb.Location = new Point(958, 140);
            RAddressTb.Margin = new Padding(3, 2, 3, 2);
            RAddressTb.Multiline = true;
            RAddressTb.Name = "RAddressTb";
            RAddressTb.Size = new Size(228, 148);
            RAddressTb.TabIndex = 93;
            // 
            // textBox1
            // 
            textBox1.AutoSize = true;
            textBox1.BackColor = Color.White;
            textBox1.FlatStyle = FlatStyle.System;
            textBox1.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.ForeColor = Color.Red;
            textBox1.Location = new Point(958, 117);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(67, 18);
            textBox1.TabIndex = 92;
            textBox1.Text = "Address";
            textBox1.TextAlign = ContentAlignment.TopCenter;
            // 
            // RPhoneTb
            // 
            RPhoneTb.Location = new Point(513, 138);
            RPhoneTb.Margin = new Padding(3, 2, 3, 2);
            RPhoneTb.Name = "RPhoneTb";
            RPhoneTb.Size = new Size(179, 22);
            RPhoneTb.TabIndex = 88;
            // 
            // textBox3
            // 
            textBox3.AutoSize = true;
            textBox3.BackColor = Color.White;
            textBox3.FlatStyle = FlatStyle.System;
            textBox3.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox3.ForeColor = Color.Red;
            textBox3.Location = new Point(513, 117);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(53, 18);
            textBox3.TabIndex = 87;
            textBox3.Text = "Phone";
            textBox3.TextAlign = ContentAlignment.TopCenter;
            // 
            // RNameTb
            // 
            RNameTb.Location = new Point(306, 139);
            RNameTb.Margin = new Padding(3, 2, 3, 2);
            RNameTb.Name = "RNameTb";
            RNameTb.Size = new Size(165, 22);
            RNameTb.TabIndex = 82;
            // 
            // textBox4
            // 
            textBox4.AutoSize = true;
            textBox4.BackColor = Color.White;
            textBox4.FlatStyle = FlatStyle.System;
            textBox4.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox4.ForeColor = Color.Red;
            textBox4.Location = new Point(306, 112);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(50, 18);
            textBox4.TabIndex = 81;
            textBox4.Text = "Name";
            textBox4.TextAlign = ContentAlignment.TopCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Red;
            label5.FlatStyle = FlatStyle.System;
            label5.Font = new Font("Arial", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(1152, 24);
            label5.Name = "label5";
            label5.Size = new Size(34, 35);
            label5.TabIndex = 80;
            label5.Text = "X";
            label5.TextAlign = ContentAlignment.TopCenter;
            label5.Click += label5_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.FlatStyle = FlatStyle.System;
            label1.Font = new Font("Arial", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(531, 41);
            label1.Name = "label1";
            label1.Size = new Size(346, 32);
            label1.TabIndex = 79;
            label1.Text = "Clinic Management System";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(-2, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(254, 675);
            panel1.TabIndex = 78;
            // 
            // RPasswordTb
            // 
            RPasswordTb.Location = new Point(742, 138);
            RPasswordTb.Margin = new Padding(3, 2, 3, 2);
            RPasswordTb.Name = "RPasswordTb";
            RPasswordTb.Size = new Size(179, 22);
            RPasswordTb.TabIndex = 101;
            // 
            // textBox2
            // 
            textBox2.AutoSize = true;
            textBox2.BackColor = Color.White;
            textBox2.FlatStyle = FlatStyle.System;
            textBox2.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.ForeColor = Color.Red;
            textBox2.Location = new Point(742, 117);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(78, 18);
            textBox2.TabIndex = 100;
            textBox2.Text = "Password";
            textBox2.TextAlign = ContentAlignment.TopCenter;
            // 
            // Receptionists
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1208, 675);
            Controls.Add(RPasswordTb);
            Controls.Add(textBox2);
            Controls.Add(ReceptionDGV);
            Controls.Add(EditBtn);
            Controls.Add(AddBtn);
            Controls.Add(DelBtn);
            Controls.Add(RAddressTb);
            Controls.Add(textBox1);
            Controls.Add(RPhoneTb);
            Controls.Add(textBox3);
            Controls.Add(RNameTb);
            Controls.Add(textBox4);
            Controls.Add(label5);
            Controls.Add(label1);
            Controls.Add(panel1);
            Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Receptionists";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Receptionists";
            Load += Receptionists_Load;
            ((System.ComponentModel.ISupportInitialize)ReceptionDGV).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView ReceptionDGV;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label3;
        private Label label2;
        private Label label4;
        private Button EditBtn;
        private Button AddBtn;
        private Button DelBtn;
        private TextBox RAddressTb;
        private Label textBox1;
        private TextBox RPhoneTb;
        private Label textBox3;
        private TextBox RNameTb;
        private Label textBox4;
        private Label label5;
        private Label label1;
        private Panel panel1;
        private TextBox RPasswordTb;
        private Label textBox2;
    }
}