using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace T2_Student
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCreateStudents_Click(object sender, EventArgs e)
        {
            Student student1 = new Student();
            Student student2 = new Student("Мария");
            Student student3 = new Student("Петр", 22);

            listBoxInfo.Items.Clear();
            listBoxInfo.Items.Add("Список студентов:");
            student1.PrintInfo(listBoxInfo);
            student2.PrintInfo(listBoxInfo);
            student3.PrintInfo(listBoxInfo);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            listBoxInfo.Items.Clear();
        }
    }
}
