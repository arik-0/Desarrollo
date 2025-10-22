using Microsoft.Data.SqlClient;

namespace EntityEjemplo
{
    public partial class Form1 : Form
    {
        string cadena = "Data Source=(localdb)\\Servidores;Initial Catalog=AlumnoDb;Integrated Security=True;Persist Security Info=False;Pooling=False;Multiple Active Result Sets=False;Encrypt=False;Trust Server Certificate=False;Command Timeout=0";

        public Form1()
        {
            InitializeComponent();
            Refrescar(); // 👈 llamamos al método que lista
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        public void Refrescar()
        {
            using (var context = new AlumnoDbContext())
            {
                var alumnos = context.Alumnos.ToList();
                dataGridView1.DataSource = null; // limpia
                dataGridView1.DataSource = alumnos; // carga la lista
            }
        }
    }
}
