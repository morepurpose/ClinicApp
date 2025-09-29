using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic
{
    public partial class Prescription : Form
    {
        public Prescription()
        {
            InitializeComponent();
            DisplayPrescription();
            GetDocId();
            GetPatId();
            GetTestId();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\ngoph\OneDrive\Documents\ClinicDb.mdf;Integrated Security=True;Connect Timeout=30");
        private void DisplayPrescription()
        {
            Con.Open();
            string Query = "Select * from PrescriptionTb1";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            PrescriptionDGV.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void Clear()
        {
            DocIdCb.SelectedIndex = 0;
            PatIdCb.SelectedIndex = 0;
            TestIdCb.SelectedIndex = 0;

            DocNameTb.Text = "";
            PatNameTb.Text = "";
            TestNameTb.Text = "";
            CostTb.Text = "";
            MedTb.Text = "";

            ///Key = 0;
        }
        private void GetDocId()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("select DocId from DoctorTb1", Con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("DocId", typeof(int));
            dt.Load(Rdr);
            DocIdCb.ValueMember = "DocId";
            DocIdCb.DataSource = dt;
            Con.Close();
        }
        private void GetPatId()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("select PatId from PatientTb1", Con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("PatId", typeof(int));
            dt.Load(Rdr);
            PatIdCb.ValueMember = "PatId";
            PatIdCb.DataSource = dt;
            Con.Close();
        }
        private void GetTestId()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("select TestNum from TestTb1", Con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("TestNum", typeof(int)); // Use TestNum, not TestId
            dt.Load(Rdr);
            TestIdCb.ValueMember = "TestNum";
            TestIdCb.DataSource = dt;
            Con.Close();
        }
        private void GetDocName()
        {
            Con.Open();
            if (DocIdCb.SelectedValue == null)
            {
                return;
            }

            string Query = "Select * from DoctorTb1 where DocId=" + DocIdCb.SelectedValue.ToString() + "";
            SqlCommand cmd = new SqlCommand(Query, Con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                DocNameTb.Text = dr["DocName"].ToString();
            }
            Con.Close();
        }
        private void GetPatName()
        {
            Con.Open();
            if (PatIdCb.SelectedValue == null)
            {
                return;
            }
            string Query = "Select * from PatientTb1 where PatId=" + PatIdCb.SelectedValue.ToString() + "";
            SqlCommand cmd = new SqlCommand(Query, Con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                PatNameTb.Text = dr["PatName"].ToString();
            }
            Con.Close();
        }
        private void GetTestName()
        {
            Con.Open();
            if (TestIdCb.SelectedValue == null)
            {
                return;
            }
            string Query = "Select * from TestTb1 where TestNum=" + TestIdCb.SelectedValue.ToString();
            SqlCommand cmd = new SqlCommand(Query, Con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                TestNameTb.Text = dr["TestName"].ToString();
                CostTb.Text = dr["TestCost"].ToString();
            }
            Con.Close();
        }
        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void DocIdCb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetDocName();
        }

        private void PatIdCb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetPatName();
        }
        private void TestIdCb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetTestName();
        }

        // Add this method to the Prescription class to fix CS0103
        private void TestIdCb_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Add your logic here if needed, or leave empty if not required
        }
        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (PatNameTb.Text == "" || DocNameTb.Text == "" || TestNameTb.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    // Null checks for ComboBox SelectedValue to fix CS8602
                    if (DocIdCb.SelectedValue == null || PatIdCb.SelectedValue == null || TestIdCb.SelectedValue == null)
                    {
                        MessageBox.Show("Please select Doctor, Patient, and Test.");
                        return;
                    }

                    Con.Open();
                    SqlCommand cmd = new SqlCommand("insert into PrescriptionTb1(DocId,DocName,PatId,PatName,LabTestId,LabTestName,Medicines,Cost)values(@DI,@DN,@PI,@PN,@TI,@TN,@Med,@Co)", Con);
                    cmd.Parameters.AddWithValue("@DI", DocIdCb.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@DN", DocNameTb.Text);
                    cmd.Parameters.AddWithValue("@PI", PatIdCb.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@PN", PatNameTb.Text);
                    cmd.Parameters.AddWithValue("@TI", TestIdCb.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@TN", TestNameTb.Text);
                    cmd.Parameters.AddWithValue("@Med", MedTb.Text);
                    cmd.Parameters.AddWithValue("@Co", CostTb.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Prescription Added");
                    Con.Close();
                    DisplayPrescription();
                    Clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void PrescriptionDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) // Ignore header clicks
                return;

            var row = PrescriptionDGV.Rows[e.RowIndex];
            PrescSumTxt.Text = "";
            PrescSumTxt.Text = "                             MyCodeSpaceClinic\n\n" + "                           PRESCRIPTION\n\n" +
                "Doctor: " + row.Cells[2].Value?.ToString() + "\n\n" +
                "Patient: " + row.Cells[4].Value?.ToString() + "\n\n" +
                "Lab Test: " + row.Cells[6].Value?.ToString() + "\n\n" +
                "Medicines: " + row.Cells[7].Value?.ToString() + "\n\n" +
                "Cost: $" + row.Cells[8].Value?.ToString() + "\n\n" +
                "=============================\n\n" +
                "Signature";
        }
        private void DelBtn_Click(object sender, EventArgs e)
        {
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString("\n\n" + PrescSumTxt.Text + "\n", new Font("Century Gothic", 20, FontStyle.Bold), Brushes.Red, new Point(100));
            e.Graphics.DrawString("\n\t", new Font("Century Gothic", 25, FontStyle.Bold), Brushes.Blue, new Point(230));
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Login Obj = new Login();
            Obj.Show();
            this.Hide();
        }
    }
}
