using Entidades;

namespace Vista
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void RellenarGrilla()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Controladora.Controladora.Instancia.Listar();
        }

        List<Jugador> listaAuxJugadores = new List<Jugador>();

        private void button1_Click(object sender, EventArgs e)
        {
            Jugador j = new();
            j.Nombre = textBox1.Text;
            j.FechaNacimiento = dateTimePicker1.Value;
            listaAuxJugadores.Add(j);

            dataGridView2.DataSource = null;
            dataGridView2.DataSource = listaAuxJugadores.ToList();

            dataGridView3.DataSource = null;
            dataGridView3.DataSource = listaAuxJugadores.ToList();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
