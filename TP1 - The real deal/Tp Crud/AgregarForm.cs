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
    public partial class AgregarForm : Form
    {AlumnosDb db = new AlumnosDb();
        public AgregarForm()
        {
            InitializeComponent();
        }
        private void ABMForm_Load(object sender, EventArgs e)
        {
                    
        }
        private void agregarbtn_Click(object sender, EventArgs e)
        {
            string nombre = nombretxt.Text;
            string apellido = apellidotxt.Text;
            Alumno alumno = new Alumno { Nombre = nombre, Apellido = apellido };
            db.Add(alumno);
            this.Close();
        }

        
    }
}
