namespace Personnel_Tracking_System
{
    public partial class Start : Form
    {
        public Start()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Personnell personnel = new Personnell();
            personnel.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Brancch brancch = new Brancch();
            brancch.Show();
            this.Hide();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Positionn position = new Positionn();
            position.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Departmentt department = new Departmentt();
            department.Show();
            this.Hide();
        }
    }
}
