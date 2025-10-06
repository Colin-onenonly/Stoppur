namespace Stoppur
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int min = 0;
        int sec = 0;
        int milisec = 0;

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Milli.Enabled = true;

        }

        private void Milli_Tick(object sender, EventArgs e)
        {
            milisec = milisec + 1;
            textBox3.Text = milisec.ToString();
            textBox2.Text = sec.ToString();
            textBox1.Text = min.ToString();
            textBox3.ReadOnly = true;
            textBox2.ReadOnly = true;
            textBox1.ReadOnly = true;
            if (milisec >= 100)
            {
                sec = sec + 1;
                milisec = 0;

            }
            else if (sec >= 60)
            {
                min = min + 1;
                sec = 0;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Milli.Stop();
            milisec = 0;
            sec = 0;
            min = 0;
            textBox3.Text = milisec.ToString();
            textBox2.Text = sec.ToString();
            textBox1.Text = min.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = min + " : " + sec + " : " + milisec + Environment.NewLine + richTextBox1.Text;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (Milli.Enabled == true)
            {
                Milli.Stop();
                button4.Text = "Kör";
            }
            else
            {
                Milli.Start();
                button4.Text = "Pause";
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
