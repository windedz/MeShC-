using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MeSh_
{
    public partial class Form2 : Form
    {
        private string name;

        private DateTime med1n;
        private DateTime med1l;
        private DateTime med2n;
        private DateTime med2l;
        private DateTime med3n;
        private DateTime med3l;

        private Teacher[] teachers;
        private ExcelExporter exporter;

        public Form2(Teacher[] teachers, ExcelExporter exporter)
        {
            InitializeComponent();
            this.teachers = teachers;
            this.exporter = exporter;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            name = this.textBox1.Text;
            med1n = this.dateTimePicker1.Value;
            med1l = this.dateTimePicker2.Value;
            med2n = this.dateTimePicker4.Value;
            med2l = this.dateTimePicker3.Value;
            med3n = this.dateTimePicker6.Value;
            med3l = this.dateTimePicker5.Value;
            Teacher temp = new Teacher(name, med1n, med2n, med3n, med1l, med2l, med3l);
            Teacher[] newTeachers = new Teacher[teachers.Length + 1];
            for (int i = 0; i < teachers.Length; i++)
            {
                newTeachers[i] = teachers[i];
            }
            newTeachers[newTeachers.Length - 1] = temp;
            teachers = newTeachers;
            exporter.Export(teachers);

            this.Close();
        }
    }
}
