namespace POGRESSBAR
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int contador = 0;
        }


        private void timer1_Tick(object sender, EventArgs e)
        {



            if (progressBar1.Value < 100)
            {
                progressBar1.Increment(1);
                txttimer.Text = Convert.ToString(progressBar1.Value);
            }

            else
            {
                timer1.Stop();
            }
        }


        private void btniniciar_Click_1(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void btndetener_Click_1(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            
            if (progressBar1.Value < 100)
            {
                progressBar1.Increment(1);
                txttimer.Text = Convert.ToString(progressBar1.Value);
            }

            else
            {
                timer1.Stop();
            }
        }
    }
}