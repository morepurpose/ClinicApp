namespace Clinic
{
    partial class Prescription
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Prescription));
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label3 = new Label();
            label2 = new Label();
            label4 = new Label();
            AddBtn = new Button();
            PrintBtn = new Button();
            PatIdCb = new ComboBox();
            DocNameTb = new TextBox();
            label5 = new Label();
            label1 = new Label();
            panel1 = new Panel();
            PatNameTb = new TextBox();
            label11 = new Label();
            TestNameTb = new TextBox();
            label13 = new Label();
            MedTb = new TextBox();
            textbox = new Label();
            label12 = new Label();
            PrescSumTxt = new RichTextBox();
            PrescriptionDGV = new DataGridView();
            label9 = new Label();
            DocIdCb = new ComboBox();
            TestIdCb = new ComboBox();
            CostTb = new TextBox();
            label14 = new Label();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PrescriptionDGV).BeginInit();
            SuspendLayout();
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
            // AddBtn
            // 
            AddBtn.BackColor = Color.Black;
            AddBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddBtn.ForeColor = Color.White;
            AddBtn.Location = new Point(539, 319);
            AddBtn.Margin = new Padding(3, 2, 3, 2);
            AddBtn.Name = "AddBtn";
            AddBtn.Size = new Size(112, 54);
            AddBtn.TabIndex = 95;
            AddBtn.Text = "Add";
            AddBtn.UseVisualStyleBackColor = false;
            AddBtn.Click += AddBtn_Click;
            // 
            // PrintBtn
            // 
            PrintBtn.BackColor = Color.Red;
            PrintBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PrintBtn.ForeColor = Color.White;
            PrintBtn.Location = new Point(657, 319);
            PrintBtn.Margin = new Padding(3, 2, 3, 2);
            PrintBtn.Name = "PrintBtn";
            PrintBtn.Size = new Size(112, 54);
            PrintBtn.TabIndex = 94;
            PrintBtn.Text = "Print";
            PrintBtn.UseVisualStyleBackColor = false;
            PrintBtn.Click += DelBtn_Click;
            // 
            // PatIdCb
            // 
            PatIdCb.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PatIdCb.FormattingEnabled = true;
            PatIdCb.Location = new Point(287, 152);
            PatIdCb.Margin = new Padding(3, 2, 3, 2);
            PatIdCb.Name = "PatIdCb";
            PatIdCb.Size = new Size(108, 27);
            PatIdCb.TabIndex = 89;
            PatIdCb.Text = "Patient ID";
            PatIdCb.SelectionChangeCommitted += PatIdCb_SelectionChangeCommitted;
            // 
            // DocNameTb
            // 
            DocNameTb.BackColor = Color.White;
            DocNameTb.Enabled = false;
            DocNameTb.ForeColor = Color.Black;
            DocNameTb.Location = new Point(410, 122);
            DocNameTb.Margin = new Padding(3, 2, 3, 2);
            DocNameTb.Name = "DocNameTb";
            DocNameTb.Size = new Size(151, 22);
            DocNameTb.TabIndex = 82;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Red;
            label5.FlatStyle = FlatStyle.System;
            label5.Font = new Font("Arial", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(1160, 22);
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
            label1.Location = new Point(539, 39);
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
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(260, 675);
            panel1.TabIndex = 78;
            // 
            // PatNameTb
            // 
            PatNameTb.BackColor = Color.White;
            PatNameTb.Enabled = false;
            PatNameTb.ForeColor = Color.Black;
            PatNameTb.Location = new Point(410, 177);
            PatNameTb.Margin = new Padding(3, 2, 3, 2);
            PatNameTb.Name = "PatNameTb";
            PatNameTb.Size = new Size(151, 22);
            PatNameTb.TabIndex = 103;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.White;
            label11.FlatStyle = FlatStyle.System;
            label11.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Red;
            label11.Location = new Point(410, 157);
            label11.Name = "label11";
            label11.Size = new Size(103, 18);
            label11.TabIndex = 102;
            label11.Text = "Patient Name";
            label11.TextAlign = ContentAlignment.TopCenter;
            // 
            // TestNameTb
            // 
            TestNameTb.BackColor = Color.White;
            TestNameTb.Enabled = false;
            TestNameTb.ForeColor = Color.Black;
            TestNameTb.Location = new Point(584, 177);
            TestNameTb.Margin = new Padding(3, 2, 3, 2);
            TestNameTb.Name = "TestNameTb";
            TestNameTb.Size = new Size(161, 22);
            TestNameTb.TabIndex = 105;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.White;
            label13.FlatStyle = FlatStyle.System;
            label13.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.Red;
            label13.Location = new Point(584, 157);
            label13.Name = "label13";
            label13.Size = new Size(36, 18);
            label13.TabIndex = 104;
            label13.Text = "Test";
            label13.TextAlign = ContentAlignment.TopCenter;
            // 
            // MedTb
            // 
            MedTb.Location = new Point(287, 274);
            MedTb.Margin = new Padding(3, 2, 3, 2);
            MedTb.Multiline = true;
            MedTb.Name = "MedTb";
            MedTb.Size = new Size(233, 99);
            MedTb.TabIndex = 106;
            // 
            // textbox
            // 
            textbox.AutoSize = true;
            textbox.BackColor = Color.White;
            textbox.FlatStyle = FlatStyle.System;
            textbox.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textbox.ForeColor = Color.Red;
            textbox.Location = new Point(287, 254);
            textbox.Name = "textbox";
            textbox.Size = new Size(80, 18);
            textbox.TabIndex = 107;
            textbox.Text = "Medicines";
            textbox.TextAlign = ContentAlignment.TopCenter;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.White;
            label12.FlatStyle = FlatStyle.System;
            label12.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Red;
            label12.Location = new Point(584, 105);
            label12.Name = "label12";
            label12.Size = new Size(41, 18);
            label12.TabIndex = 108;
            label12.Text = "Cost";
            label12.TextAlign = ContentAlignment.TopCenter;
            // 
            // PrescSumTxt
            // 
            PrescSumTxt.Location = new Point(775, 97);
            PrescSumTxt.Name = "PrescSumTxt";
            PrescSumTxt.Size = new Size(419, 276);
            PrescSumTxt.TabIndex = 110;
            PrescSumTxt.Text = "";
            // 
            // PrescriptionDGV
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.White;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            PrescriptionDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            PrescriptionDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            PrescriptionDGV.BackgroundColor = SystemColors.Window;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Gray;
            dataGridViewCellStyle2.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            PrescriptionDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            PrescriptionDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.Gray;
            dataGridViewCellStyle3.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            PrescriptionDGV.DefaultCellStyle = dataGridViewCellStyle3;
            PrescriptionDGV.GridColor = Color.Black;
            PrescriptionDGV.Location = new Point(287, 378);
            PrescriptionDGV.Name = "PrescriptionDGV";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.Gray;
            dataGridViewCellStyle4.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            PrescriptionDGV.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.BackColor = Color.Gray;
            dataGridViewCellStyle5.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = Color.Gray;
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            PrescriptionDGV.RowsDefaultCellStyle = dataGridViewCellStyle5;
            PrescriptionDGV.Size = new Size(907, 285);
            PrescriptionDGV.TabIndex = 111;
            PrescriptionDGV.CellContentClick += PrescriptionDGV_CellContentClick;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.White;
            label9.FlatStyle = FlatStyle.System;
            label9.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Red;
            label9.Location = new Point(410, 102);
            label9.Name = "label9";
            label9.Size = new Size(101, 18);
            label9.TabIndex = 112;
            label9.Text = "Doctor Name";
            label9.TextAlign = ContentAlignment.TopCenter;
            // 
            // DocIdCb
            // 
            DocIdCb.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DocIdCb.FormattingEnabled = true;
            DocIdCb.Location = new Point(287, 102);
            DocIdCb.Margin = new Padding(3, 2, 3, 2);
            DocIdCb.Name = "DocIdCb";
            DocIdCb.Size = new Size(108, 27);
            DocIdCb.TabIndex = 113;
            DocIdCb.Text = "Doctor ID";
            DocIdCb.SelectionChangeCommitted += DocIdCb_SelectionChangeCommitted;
            // 
            // TestIdCb
            // 
            TestIdCb.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TestIdCb.FormattingEnabled = true;
            TestIdCb.Location = new Point(287, 202);
            TestIdCb.Margin = new Padding(3, 2, 3, 2);
            TestIdCb.Name = "TestIdCb";
            TestIdCb.Size = new Size(108, 27);
            TestIdCb.TabIndex = 114;
            TestIdCb.Text = "Test ID";
            TestIdCb.SelectedIndexChanged += TestIdCb_SelectedIndexChanged;
            TestIdCb.SelectionChangeCommitted += TestIdCb_SelectionChangeCommitted;
            // 
            // CostTb
            // 
            CostTb.BackColor = Color.White;
            CostTb.ForeColor = Color.Black;
            CostTb.Location = new Point(584, 122);
            CostTb.Margin = new Padding(3, 2, 3, 2);
            CostTb.Name = "CostTb";
            CostTb.Size = new Size(161, 22);
            CostTb.TabIndex = 115;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.White;
            label14.FlatStyle = FlatStyle.System;
            label14.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.Red;
            label14.Location = new Point(943, 76);
            label14.Name = "label14";
            label14.Size = new Size(131, 19);
            label14.TabIndex = 116;
            label14.Text = "PRESCRIPTION";
            label14.TextAlign = ContentAlignment.TopCenter;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // Prescription
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1208, 675);
            Controls.Add(label14);
            Controls.Add(CostTb);
            Controls.Add(TestIdCb);
            Controls.Add(DocIdCb);
            Controls.Add(label9);
            Controls.Add(PrescriptionDGV);
            Controls.Add(PrescSumTxt);
            Controls.Add(label12);
            Controls.Add(textbox);
            Controls.Add(MedTb);
            Controls.Add(TestNameTb);
            Controls.Add(label13);
            Controls.Add(PatNameTb);
            Controls.Add(label11);
            Controls.Add(AddBtn);
            Controls.Add(PrintBtn);
            Controls.Add(PatIdCb);
            Controls.Add(DocNameTb);
            Controls.Add(label5);
            Controls.Add(label1);
            Controls.Add(panel1);
            Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Prescription";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Prescription";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PrescriptionDGV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label3;
        private Label label2;
        private Label label4;
        private Button AddBtn;
        private Button PrintBtn;
        private ComboBox PatIdCb;
        private TextBox DocNameTb;
        private Label label5;
        private Label label1;
        private Panel panel1;
        private TextBox PatNameTb;
        private Label label11;
        private TextBox TestNameTb;
        private Label label13;
        private TextBox MedTb;
        private Label textbox;
        private Label label12;
        private RichTextBox PrescSumTxt;
        private DataGridView PrescriptionDGV;
        private Label label9;
        private ComboBox DocIdCb;
        private ComboBox TestIdCb;
        private TextBox CostTb;
        private Label label14;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
    }
}