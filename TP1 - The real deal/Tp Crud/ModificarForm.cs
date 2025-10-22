using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tp_Crud
{
    public partial class ModificarForm : Form
    {
        AlumnosDb db = new AlumnosDb();
        public ModificarForm()
        {
            InitializeComponent();
        }

        private void modificarbtn_Click(object sender, EventArgs e)
        {
            int id = (int)idupdw.Value;
            string nombre = nombretxt.Text; 
            string apellido = apellidotxt.Text;
            Alumno alumno = new Alumno { Id = id, Nombre = nombre, Apellido = apellido };
            db.Update(alumno);
            this.Close();
        }
    }
}
