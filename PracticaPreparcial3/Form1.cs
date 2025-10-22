namespace PracticaPreparcial3
{
    public partial class Form1 : Form
    {
        Repositorio repo = new Repositorio();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Refrescar();
        }

        private void agregarbtn_Click(object sender, EventArgs e)
        {
            Alumno nuevoAlumno = new Alumno();
            nuevoAlumno.Nombre = (nombretxt.Text).ToString();
            nuevoAlumno.Nota = Convert.ToInt16(notatxt.Text);
            repo.Agregar(nuevoAlumno);
            Refrescar();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                Alumno seleccionado = dataGridView1.CurrentRow.DataBoundItem as Alumno;
                if (seleccionado != null)
                {
                    idlbl.Text = seleccionado.Id.ToString();
                    nombretxt.Text = seleccionado.Nombre;
                    notatxt.Text = seleccionado.Nota.ToString();
                }
            }
            Refrescar();

        }
        public void Refrescar()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = repo.Listar();
        }

        private void modificarbtn_Click(object sender, EventArgs e)
        {
            Alumno nuevoAlumno = new Alumno();
            nuevoAlumno.Id = Convert.ToInt16(idlbl.Text);
            nuevoAlumno.Nombre = (nombretxt.Text).ToString();
            nuevoAlumno.Nota = Convert.ToInt16(notatxt.Text);
            repo.Modificar(nuevoAlumno);
            Refrescar();
        }

        private void eliminarbtn_Click(object sender, EventArgs e)
        {
            Alumno nuevoAlumno = new Alumno();
            nuevoAlumno.Id = Convert.ToInt16(idlbl.Text);
            nuevoAlumno.Nombre = (nombretxt.Text).ToString();
            nuevoAlumno.Nota = Convert.ToInt16(notatxt.Text);
            repo.Eliminar(nuevoAlumno);
            Refrescar();
        }
    }
}
