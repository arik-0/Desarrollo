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

namespace testeoDusi
{
    public class DusiDb
    {
        string connectionString = @"Server=(localdb)\Servidores;Database=db1;Integrated Security=True;";
        public bool Ok()
        {
            try
            {
                S connection = new(connectionString);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
                return false;
            }
            return true;
        }
    }
}
