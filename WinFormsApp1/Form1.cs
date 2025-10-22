namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        RepoAlumnos repo = new RepoAlumnos();
        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
            dataGridView1.DataSource = repo.Listar();
        }

        private void agregarbtn_Click(object sender, EventArgs e)
        {
            var alumno = new Alumno
            {
                Nombre = nombretxt.Text,
                Nota = int.Parse(notatxt.Text)
            };
            repo.Agregar();
            
        }
    }
}
