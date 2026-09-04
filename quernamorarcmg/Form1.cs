namespace quernamorarcmg
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Eu sabia que você iria fazer isso!");
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            Random random = new Random();


            int x = random.Next(0, this.ClientSize.Width - button1.Width);
            int y = random.Next(50, this.ClientSize.Height - button1.Height);
            button1.Location = new Point(x, y);

        }
    }
}
