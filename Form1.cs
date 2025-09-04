namespace Ulangan_Harian
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            gblistabsensi.Text = "Nama kamu = " + txtnama.Text + "\n Absen = " + txtabsen.Text;
            this.Close();
        }

        private void btnsumbit_Click(object sender, EventArgs e)
        {
            string hasil = "Nama saya" + txtnama.Text + "\n Absen" + txtabsen.Text;

            if (cmbketerangan.SelectedIndex != null)
                hasil += "\n Keterangan " + cmbketerangan.SelectedIndex.ToString();
            else
                hasil += "\n Keterangan Belum Di Pilih";

            gblistabsensi.Text = hasil;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void gblistabsensi_Enter(object sender, EventArgs e)
        {

        }
    }
}
