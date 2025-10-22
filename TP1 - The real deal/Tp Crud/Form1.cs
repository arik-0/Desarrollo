using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Tp_Crud
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = new AlumnosDb().Get();
        }

        private void Conectar_Click(object sender, EventArgs e)
        {
            AlumnosDb db = new AlumnosDb();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = db.Get();
        }

        private void aBMbtn_Click(object sender, EventArgs e)
        {
            Form abm = new AgregarForm();
            abm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un alumno para eliminar");
                return;
            }

            // Tomamos la fila seleccionada
            DataGridViewRow fila = dataGridView1.SelectedRows[0];
            Alumno alumno = (Alumno)fila.DataBoundItem;

            if (alumno != null && alumno.Id > 0)
            {
                var result = MessageBox.Show($"¿Eliminar al alumno {alumno.Nombre} {alumno.Apellido}?",
                                             "Confirmar borrado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    AlumnosDb db = new AlumnosDb();
                    db.Delete(alumno.Id);    // Borra de la base de datos // Borra de la grilla
                }
            }
        }

        private void modbtn_Click(object sender, EventArgs e)
        {
            ModificarForm mod = new ModificarForm();
            mod.Show();
        }
    }
}
