using System;
using System.Windows.Forms;

namespace CrudWindowsFormsDataSet
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dsCrudTableAdapters.peopleTableAdapter ta =
                new dsCrudTableAdapters.peopleTableAdapter();
            dsCrud.peopleDataTable dt = ta.GetData();
            dataGridView1.DataSource = dt;
        }

        private int? GetId()
        {
            try
            {
                return int.Parse(
                    dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[0].Value.ToString()
                );
            }
            catch
            {
                return null;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FrmPeople frm = new FrmPeople();
            frm.ShowDialog();
            LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int? Id = GetId();
            if (Id != null)
            {
                FrmPeople frm = new FrmPeople(Id);
                frm.ShowDialog();
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int? Id = GetId();
            if (Id != null)
            {
                dsCrudTableAdapters.peopleTableAdapter ta =
                    new dsCrudTableAdapters.peopleTableAdapter();
                ta.Delete((int)Id);
                LoadData();
            }
        }
    }
}
