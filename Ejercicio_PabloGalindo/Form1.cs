namespace Ejercicio_PabloGalindo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //reiniciar el progresBar
            progressBar1.Value = 1;
            //Simular el llenado de la barra
            for (int i = 1; i <= 100; i++)
            {
                progressBar1.Value = i;
                Application.DoEvents();
                Thread.Sleep(30);
            }
        }
    }
}
