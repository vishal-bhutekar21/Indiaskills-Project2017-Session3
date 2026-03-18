using Session3.Models;

namespace Session3
{

    public partial class Form1 : Form

    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Session3Context db = new Session3Context();

            var airportsfrom = db.Airports.ToList();
            comboBox1.DataSource = airportsfrom;
            comboBox1.DisplayMember = "Iatacode";

            var airportto = db.Airports.ToList();

            comboBox2.DataSource = airportto;
            comboBox2.DisplayMember = "Iatacode";

            var cabintype = db.CabinTypes.ToList();
            comboBox3.DataSource = cabintype;
            comboBox3.DisplayMember = "Name";






        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Session3Context db = new Session3Context();
            var fromid=(comboBox1.SelectedItem as Airport).Name;
            var toid=(comboBox2.SelectedItem as Airport).Name;
            var date = dateTimePicker1.Value.Date;

            MessageBox.Show($"From: {fromid} To: {toid} Date: {date}");

        }
    }
}

