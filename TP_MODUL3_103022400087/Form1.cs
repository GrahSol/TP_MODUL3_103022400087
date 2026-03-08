namespace TP_MODUL3_103022400087
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        int total = 0;
        bool statusTambah = false;

        private void btnAngka_Click(object sender, EventArgs e)
        {
            Button tombol = (Button)sender;
            if (label1.Text == "Label Output" || label1.Text == "0")
            {
                label1.Text = tombol.Text;
            }
            else
            {
                label1.Text += tombol.Text;
            }
        }

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            label1.Text += " + ";
            statusTambah = true;
        }

        private void buttonSamaDengan_Click(object sender, EventArgs e)
        {
            string[] kumpulanAngka = label1.Text.Split(new string[] { " + " }, StringSplitOptions.None);
            total = 0;
            foreach (string angka in kumpulanAngka)
            {
                if (!string.IsNullOrWhiteSpace(angka))
                {
                    total += int.Parse(angka);
                }
            }
            label1.Text = total.ToString();
            total = 0;
            statusTambah = true;
        }
    }
}
