namespace WinFormsAppOOP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TextShape rectangle = new TextShape(5,7);
            rectangle.letter = "X";
            rectangle.DrawRectangle();
            textBox1.Text = rectangle.result;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TextShape triangle = new TextShape(0,9);
            triangle.letter = "X";
            triangle.DrawTriangle();
            textBox1.Text = triangle.result;
        }
    }
}
