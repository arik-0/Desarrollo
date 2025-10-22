namespace Tp_Crud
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
            Conectar = new Button();
            aBMbtn = new Button();
            modbtn = new Button();
            borrarbtn = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 21);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(592, 417);
            dataGridView1.TabIndex = 0;
            // 
            // Conectar
            // 
            Conectar.Location = new Point(649, 36);
            Conectar.Name = "Conectar";
            Conectar.Size = new Size(94, 29);
            Conectar.TabIndex = 1;
            Conectar.Text = "Refrescar";
            Conectar.UseVisualStyleBackColor = true;
            Conectar.Click += Conectar_Click;
            // 
            // aBMbtn
            // 
            aBMbtn.Location = new Point(649, 95);
            aBMbtn.Name = "aBMbtn";
            aBMbtn.Size = new Size(94, 29);
            aBMbtn.TabIndex = 2;
            aBMbtn.Text = "Agregar";
            aBMbtn.UseVisualStyleBackColor = true;
            aBMbtn.Click += aBMbtn_Click;
            // 
            // modbtn
            // 
            modbtn.Location = new Point(649, 151);
            modbtn.Name = "modbtn";
            modbtn.Size = new Size(94, 29);
            modbtn.TabIndex = 3;
            modbtn.Text = "Modificar";
            modbtn.UseVisualStyleBackColor = true;
            modbtn.Click += modbtn_Click;
            // 
            // borrarbtn
            // 
            borrarbtn.Location = new Point(649, 202);
            borrarbtn.Name = "borrarbtn";
            borrarbtn.Size = new Size(94, 29);
            borrarbtn.TabIndex = 4;
            borrarbtn.Text = "Eliminar";
            borrarbtn.UseVisualStyleBackColor = true;
            borrarbtn.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(borrarbtn);
            Controls.Add(modbtn);
            Controls.Add(aBMbtn);
            Controls.Add(Conectar);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button Conectar;
        private Button aBMbtn;
        private Button modbtn;
        private Button borrarbtn;
    }
}
