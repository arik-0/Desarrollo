namespace Ejercicio_D4_g0r_1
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
            agregarbtn = new Button();
            modificarbtn = new Button();
            eliminarbtn = new Button();
            dataGridView1 = new DataGridView();
            nombretxt = new TextBox();
            apellidotxt = new TextBox();
            listBox1 = new ListBox();
            label1 = new Label();
            monthCalendar1 = new MonthCalendar();
            nrosocioud = new NumericUpDown();
            dniud = new NumericUpDown();
            label2 = new Label();
            label3 = new Label();
            idlbl = new Label();
            sociosmayoresbtn = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nrosocioud).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dniud).BeginInit();
            SuspendLayout();
            // 
            // agregarbtn
            // 
            agregarbtn.Location = new Point(14, 375);
            agregarbtn.Name = "agregarbtn";
            agregarbtn.Size = new Size(94, 29);
            agregarbtn.TabIndex = 0;
            agregarbtn.Text = "Agregar";
            agregarbtn.UseVisualStyleBackColor = true;
            agregarbtn.Click += agregarbtn_Click;
            // 
            // modificarbtn
            // 
            modificarbtn.Location = new Point(114, 375);
            modificarbtn.Name = "modificarbtn";
            modificarbtn.Size = new Size(94, 29);
            modificarbtn.TabIndex = 1;
            modificarbtn.Text = "Modificar";
            modificarbtn.UseVisualStyleBackColor = true;
            modificarbtn.Click += modificarbtn_Click;
            // 
            // eliminarbtn
            // 
            eliminarbtn.Location = new Point(214, 375);
            eliminarbtn.Name = "eliminarbtn";
            eliminarbtn.Size = new Size(94, 29);
            eliminarbtn.TabIndex = 2;
            eliminarbtn.Text = "Eliminar";
            eliminarbtn.UseVisualStyleBackColor = true;
            eliminarbtn.Click += eliminarbtn_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(331, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(457, 426);
            dataGridView1.TabIndex = 3;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // nombretxt
            // 
            nombretxt.Location = new Point(19, 30);
            nombretxt.Name = "nombretxt";
            nombretxt.Size = new Size(125, 27);
            nombretxt.TabIndex = 4;
            nombretxt.Text = "Nombre";
            // 
            // apellidotxt
            // 
            apellidotxt.Location = new Point(19, 63);
            apellidotxt.Name = "apellidotxt";
            apellidotxt.Size = new Size(125, 27);
            apellidotxt.TabIndex = 5;
            apellidotxt.Text = "Apellido";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Items.AddRange(new object[] { "Si", "No" });
            listBox1.Location = new Point(114, 96);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(30, 44);
            listBox1.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 117);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 10;
            label1.Text = "Cuota Al dia?";
            // 
            // monthCalendar1
            // 
            monthCalendar1.Location = new Point(32, 149);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 11;
            // 
            // nrosocioud
            // 
            nrosocioud.Location = new Point(155, 96);
            nrosocioud.Maximum = new decimal(new int[] { 1215752191, 23, 0, 0 });
            nrosocioud.Name = "nrosocioud";
            nrosocioud.Size = new Size(125, 27);
            nrosocioud.TabIndex = 12;
            // 
            // dniud
            // 
            dniud.Location = new Point(155, 30);
            dniud.Maximum = new decimal(new int[] { 1215752191, 23, 0, 0 });
            dniud.Name = "dniud";
            dniud.Size = new Size(125, 27);
            dniud.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(155, 12);
            label2.Name = "label2";
            label2.Size = new Size(32, 20);
            label2.TabIndex = 14;
            label2.Text = "Dni";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(155, 75);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 15;
            label3.Text = "Nro Socio";
            // 
            // idlbl
            // 
            idlbl.AutoSize = true;
            idlbl.Location = new Point(30, 7);
            idlbl.Name = "idlbl";
            idlbl.Size = new Size(22, 20);
            idlbl.TabIndex = 16;
            idlbl.Text = "id";
            // 
            // sociosmayoresbtn
            // 
            sociosmayoresbtn.Location = new Point(114, 409);
            sociosmayoresbtn.Name = "sociosmayoresbtn";
            sociosmayoresbtn.Size = new Size(194, 29);
            sociosmayoresbtn.TabIndex = 17;
            sociosmayoresbtn.Text = "Socios mayores";
            sociosmayoresbtn.UseVisualStyleBackColor = true;
            sociosmayoresbtn.Click += sociosmayoresbtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(sociosmayoresbtn);
            Controls.Add(idlbl);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dniud);
            Controls.Add(nrosocioud);
            Controls.Add(monthCalendar1);
            Controls.Add(label1);
            Controls.Add(listBox1);
            Controls.Add(apellidotxt);
            Controls.Add(nombretxt);
            Controls.Add(dataGridView1);
            Controls.Add(eliminarbtn);
            Controls.Add(modificarbtn);
            Controls.Add(agregarbtn);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nrosocioud).EndInit();
            ((System.ComponentModel.ISupportInitialize)dniud).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button agregarbtn;
        private Button modificarbtn;
        private Button eliminarbtn;
        private DataGridView dataGridView1;
        private TextBox nombretxt;
        private TextBox apellidotxt;
        private ListBox listBox1;
        private Label label1;
        private MonthCalendar monthCalendar1;
        private NumericUpDown nrosocioud;
        private NumericUpDown dniud;
        private Label label2;
        private Label label3;
        private Label idlbl;
        private Button sociosmayoresbtn;
    }
}
