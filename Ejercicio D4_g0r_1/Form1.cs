namespace Ejercicio_D4_g0r_1
{
    public partial class Form1 : Form
    {
        Repositorio repo;
        public Form1()
        {
            InitializeComponent();
            repo = new Repositorio();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Refrescar();
        }
        public void Refrescar()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = repo.Listar();
        }

        private void agregarbtn_Click(object sender, EventArgs e)
        {
            try
            {
                Socio nuevoSocio = new();

                // Validaciones básicas
                if (string.IsNullOrWhiteSpace(nombretxt.Text) || string.IsNullOrWhiteSpace(apellidotxt.Text))
                {
                    throw new ExcepcionNoAsignadoPago("Debe ingresar nombre y apellido.");
                }

                nuevoSocio.Nombre = nombretxt.Text;
                nuevoSocio.Apellido = apellidotxt.Text;
                nuevoSocio.DNI = (int)dniud.Value;
                nuevoSocio.NroSocio = (int)nrosocioud.Value;
                nuevoSocio.FechaNac = monthCalendar1.SelectionRange.Start;

                // Validación de cuota al día
                if (listBox1.SelectedIndex != -1)
                {
                    if (listBox1.SelectedItem.ToString() == "Si")
                    {
                        nuevoSocio.CuotaAldia = 1;   // bool en lugar de int
                    }
                    else if (listBox1.SelectedItem.ToString() == "No")
                    {
                        nuevoSocio.CuotaAldia = 0;
                    }
                }
                else
                {
                    throw new ExcepcionNoAsignadoPago("Debe seleccionar si el socio tiene la cuota al día (Sí/No).");
                }

                // Guardar en la BD
                repo.Agregar(nuevoSocio);

                // Refrescar la vista
                Refrescar();

                MessageBox.Show("Socio agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ExcepcionNoAsignadoPago ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void modificarbtn_Click(object sender, EventArgs e)
        {
            Socio nuevoSocio = new();
            nuevoSocio.Id = Convert.ToInt32(idlbl.Text);
            nuevoSocio.Nombre = nombretxt.Text;
            nuevoSocio.Apellido = apellidotxt.Text;
            nuevoSocio.DNI = (int)dniud.Value;
            nuevoSocio.NroSocio = (int)nrosocioud.Value;
            nuevoSocio.FechaNac = monthCalendar1.SelectionRange.Start;
            if (listBox1.SelectedItem.ToString() == "Si")
            {
                nuevoSocio.CuotaAldia = 1;
            }
            else if (listBox1.SelectedItem.ToString() == "No") { nuevoSocio.CuotaAldia = 0; }
            else { throw (new Exception()); }
            repo.Modificar(nuevoSocio);
            Refrescar();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                Socio seleccionado = dataGridView1.CurrentRow.DataBoundItem as Socio;
                if (seleccionado != null)
                {
                    idlbl.Text = seleccionado.Id.ToString();
                    nombretxt.Text = seleccionado.Nombre.ToString();
                    apellidotxt.Text = seleccionado.Apellido.ToString();
                    dniud.Value = Convert.ToInt64(seleccionado.DNI.ToString());
                    monthCalendar1.SelectionStart = seleccionado.FechaNac;
                    monthCalendar1.SelectionEnd = seleccionado.FechaNac;
                    nrosocioud.Value = seleccionado.NroSocio;

                }
            }
            Refrescar();
        }

        private void eliminarbtn_Click(object sender, EventArgs e)
        {
            Socio nuevoSocio = new();
            nuevoSocio.Id = Convert.ToInt32(idlbl.Text);
            repo.Eliminar(nuevoSocio);
            Refrescar();
        }

        private void sociosmayoresbtn_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = repo.ListarSociosMayoresA(18);
        }
    }
}
