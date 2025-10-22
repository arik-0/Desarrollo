namespace PracticaPreparcial3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            agregarbtn = new Button();
            modificarbtn = new Button();
            eliminarbtn = new Button();
            nombretxt = new TextBox();
            notatxt = new TextBox();
            idlbl = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(337, 22);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(451, 416);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // agregarbtn
            // 
            agregarbtn.Location = new Point(12, 400);
            agregarbtn.Name = "agregarbtn";
            agregarbtn.Size = new Size(94, 29);
            agregarbtn.TabIndex = 1;
            agregarbtn.Text = "Agregar";
            agregarbtn.UseVisualStyleBackColor = true;
            agregarbtn.Click += agregarbtn_Click;
            // 
            // modificarbtn
            // 
            modificarbtn.Location = new Point(112, 400);
            modificarbtn.Name = "modificarbtn";
            modificarbtn.Size = new Size(94, 29);
            modificarbtn.TabIndex = 2;
            modificarbtn.Text = "Modificar";
            modificarbtn.UseVisualStyleBackColor = true;
            modificarbtn.Click += modificarbtn_Click;
            // 
            // eliminarbtn
            // 
            eliminarbtn.Location = new Point(212, 400);
            eliminarbtn.Name = "eliminarbtn";
            eliminarbtn.Size = new Size(94, 29);
            eliminarbtn.TabIndex = 3;
            eliminarbtn.Text = "Eliminar";
            eliminarbtn.UseVisualStyleBackColor = true;
            eliminarbtn.Click += eliminarbtn_Click;
            // 
            // nombretxt
            // 
            nombretxt.Location = new Point(57, 84);
            nombretxt.Name = "nombretxt";
            nombretxt.Size = new Size(125, 27);
            nombretxt.TabIndex = 4;
            nombretxt.Text = "Nombre";
            // 
            // notatxt
            // 
            notatxt.Location = new Point(57, 134);
            notatxt.Name = "notatxt";
            notatxt.Size = new Size(125, 27);
            notatxt.TabIndex = 5;
            notatxt.Text = "Nota";
            // 
            // idlbl
            // 
            idlbl.AutoSize = true;
            idlbl.Location = new Point(49, 38);
            idlbl.Name = "idlbl";
            idlbl.Size = new Size(22, 20);
            idlbl.TabIndex = 6;
            idlbl.Text = "id";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(idlbl);
            Controls.Add(notatxt);
            Controls.Add(nombretxt);
            Controls.Add(eliminarbtn);
            Controls.Add(modificarbtn);
            Controls.Add(agregarbtn);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button agregarbtn;
        private Button modificarbtn;
        private Button eliminarbtn;
        private TextBox nombretxt;
        private TextBox notatxt;
        private Label idlbl;
    }
}
