namespace MeSh_
{
    public partial class Form1 : Form
    {
        private ExcelExporter exporter = new ExcelExporter();
        private Teacher[] teachers;

        public Form1()
        {
            InitializeComponent();
            teachers = exporter.Import();
        }

        private void LoadMed(string toLoad)
        {
            this.listBox1.Items.Clear();
            if (toLoad == "1")
            {
                for (int i = 0; i < teachers.Length; i++)
                {
                    this.listBox1.Items.Add($"{teachers[i].Name} | {teachers[i].Med1Last} | {teachers[i].Med1Next}");
                }
            }
            else if (toLoad == "2")
            {
                for (int i = 0; i < teachers.Length; i++)
                {
                    this.listBox1.Items.Add($"{teachers[i].Name} | {teachers[i].Med2Last} | {teachers[i].Med2Next}");
                }
            }
            else
            {
                for (int i = 0; i < teachers.Length; i++)
                {
                    this.listBox1.Items.Add($"{teachers[i].Name} | {teachers[i].Med3Last} | {teachers[i].Med3Next}");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Console.WriteLine("TODO: json button");
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.comboBox1.SelectedIndex == 0)
            {
                LoadMed("1");
            }
            else if (this.comboBox1.SelectedIndex == 1)
            {
                LoadMed("2");
            }
            else
            {
                LoadMed("3");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2(teachers, exporter);
            f.Show();
        }
    }
}
