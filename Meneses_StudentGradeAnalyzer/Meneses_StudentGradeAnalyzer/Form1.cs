using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Meneses_StudentGradeAnalyzer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        struct Student
        {
            public string studentNo;
            public string studentName;
            public double prelim;
            public double midterm;
            public double final;
            public double average;
            public string remarks;
        }

        double ComputeAverage(double p, double m, double f)
        {
            return (p + m + f) / 3.0;
        }


        static string GetRemarks(double avg)
        {
            if (avg >= 75)
                return "Passed";
            else
                return "Failed";
        }

        void DisplayStudent(Student s)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Student Number: " + s.studentNo + " | ");
            sb.AppendLine("Student Name: " + s.studentName + " | ");
            sb.AppendLine("Prelim: " + s.prelim + " | ");
            sb.AppendLine("Midterm: " + s.midterm + " | ");
            sb.AppendLine("Final: " + s.final + " | ");
            sb.AppendLine("Average: " + s.average.ToString("F2") + " | ");
            sb.AppendLine("Remarks: " + s.remarks);

            lstOutput.Items.Add(sb.ToString());
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtPrelim.Text, out double prelim) ||
                !double.TryParse(txtMidterm.Text, out double midterm) ||
                !double.TryParse(txtFinal.Text, out double final))
            {
                MessageBox.Show("Please enter valid grades.");
                return;
            }

            Student s = new Student();
            s.studentNo = txtStudentNo.Text;
            s.studentName = txtStudentName.Text;
            s.prelim = prelim;
            s.midterm = midterm;
            s.final = final;

            s.average = ComputeAverage(prelim, midterm, final);
    
            s.remarks = GetRemarks(s.average);

            DisplayStudent(s);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtStudentNo.Clear();
            txtStudentName.Clear();
            txtPrelim.Clear();
            txtMidterm.Clear();
            txtFinal.Clear();

            lstOutput.Items.Clear();

            txtStudentNo.Focus();
        }
    }
}
