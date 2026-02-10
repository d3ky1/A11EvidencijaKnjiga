using MySql.Data.MySqlClient;

namespace A11EvidencijaKnjiga
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string konekcija = "server=localhost;user=root;password=;database=a11evidencijaknjiga;";
            MySqlConnection conn = new MySqlConnection(konekcija);
            DateTime dejt = dateTimePicker1.Value;
            DateTime sada = DateTime.Now;

            if (textBox2.Text != "" && textBox3.Text != "" && dateTimePicker1.Value != sada)
            {
                try
                {
                    conn.Open();
                    string insert = "INSERT INTO Autor (Ime,Prezime,DatumRodjenja) VALUES (@Ime,@Prezime,@DatumRodjenja)";
                    MySqlCommand cmd = new MySqlCommand(insert, conn);
                    cmd.Parameters.AddWithValue("@Ime", textBox2.Text);
                    cmd.Parameters.AddWithValue("@Prezime", textBox3.Text);
                    cmd.Parameters.AddWithValue("@DatumRodjenja", dejt);
                    int kontrola = cmd.ExecuteNonQuery();

                    if (kontrola > 0)
                    {
                        MessageBox.Show("Autor upisan!");
                        listBox1.Items.Clear();
                        Form1_Load(sender, e);
                    }



                }
                catch (Exception ex)
                { MessageBox.Show(ex.Message); }


            }
            else
            {
                MessageBox.Show("Unesite obavezna polja!");
                label12.ForeColor = Color.Red;
                label13.ForeColor = Color.Red;
                label14.ForeColor = Color.Red;

            }



        }

        private void Form1_Load(object sender, EventArgs e)
        {


            string konekcija = "server=localhost;user=root;password=;database=a11evidencijaknjiga;";
            MySqlConnection conn = new MySqlConnection(konekcija);
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd.MM.yyyy";
            DateTime dejt = dateTimePicker1.Value;
            try
            {
                conn.Open();
                string select = "SELECT * FROM Autor";
                MySqlCommand cmd = new MySqlCommand(select, conn);
                MySqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {

                    int id = Convert.ToInt32(dr["AutorID"]);
                    string ime = Convert.ToString(dr["Ime"]);
                    string prezime = Convert.ToString(dr["Prezime"]);
                    DateTime datum = Convert.ToDateTime(dr["DatumRodjenja"]);

                    listBox1.Items.Add($"{id} {ime} {prezime} {datum:dd.MM.yyyy}");
                }




            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); }

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
                return;
            button2.Enabled = false;
            button2.ForeColor = Color.Black;
            button3.Enabled = false;
            button3.ForeColor = Color.Black;
            string list = listBox1.SelectedItem.ToString();

            string[] deo = list.Split(" ");

            textBox1.Text = deo[0];
            textBox2.Text = deo[1];
            textBox3.Text = deo[2];
            dateTimePicker1.Value = Convert.ToDateTime(deo[3]);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.ClearSelected();
            button2.Enabled = true;
            button2.ForeColor = Color.White;
            button3.Enabled = true;
            button3.ForeColor = Color.White;

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            dateTimePicker1.ResetText();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            dateTimePicker1.ResetText();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form2 forma2 = new Form2();
            this.Hide();
            forma2.Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form3 forma3 = new Form3();
            this.Hide();
            forma3.Show();
        }
    }
}
