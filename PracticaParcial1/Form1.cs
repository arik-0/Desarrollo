namespace PracticaParcial1
{
    public partial class Form1 : Form
    {
        RepoAlumnos repo = new();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CargarAprovados();
        }
        public void CargarAprovados()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = repo.ListarAprobados();
        }

        public void RefrescarGrilla()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = repo.Listar();
        }

        private void agregarbtn_Click(object sender, EventArgs e)
        {
            Alumno nuevoAlumno = new Alumno();
            nuevoAlumno.Nombre = nombretxt.Text;
            nuevoAlumno.Nota = int.Parse(notatxt.Text);
            repo.Agregar(nuevoAlumno);
            RefrescarGrilla();
        }
    }
}
