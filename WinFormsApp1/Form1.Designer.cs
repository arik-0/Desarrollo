namespace WinFormsApp1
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
            nombretxt = new TextBox();
            notatxt = new TextBox();
            agregarbtn = new Button();
            modificarbtn = new Button();
            eliminarbtn = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(358, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(439, 449);
            dataGridView1.TabIndex = 0;
            // 
            // nombretxt
            // 
            nombretxt.Location = new Point(85, 88);
            nombretxt.Name = "nombretxt";
            nombretxt.Size = new Size(125, 27);
            nombretxt.TabIndex = 1;
            nombretxt.Text = "Nombre";
            // 
            // notatxt
            // 
            notatxt.Location = new Point(75, 218);
            notatxt.Name = "notatxt";
            notatxt.Size = new Size(125, 27);
            notatxt.TabIndex = 2;
            notatxt.Text = "Nota";
            // 
            // agregarbtn
            // 
            agregarbtn.Location = new Point(66, 314);
            agregarbtn.Name = "agregarbtn";
            agregarbtn.Size = new Size(94, 29);
            agregarbtn.TabIndex = 3;
            agregarbtn.Text = "agregar";
            agregarbtn.UseVisualStyleBackColor = true;
            agregarbtn.Click += agregarbtn_Click;
            // 
            // modificarbtn
            // 
            modificarbtn.Location = new Point(191, 314);
            modificarbtn.Name = "modificarbtn";
            modificarbtn.Size = new Size(94, 29);
            modificarbtn.TabIndex = 4;
            modificarbtn.Text = "modificar";
            modificarbtn.UseVisualStyleBackColor = true;
            // 
            // eliminarbtn
            // 
            eliminarbtn.Location = new Point(66, 366);
            eliminarbtn.Name = "eliminarbtn";
            eliminarbtn.Size = new Size(94, 29);
            eliminarbtn.TabIndex = 5;
            eliminarbtn.Text = "eliminar";
            eliminarbtn.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(eliminarbtn);
            Controls.Add(modificarbtn);
            Controls.Add(agregarbtn);
            Controls.Add(notatxt);
            Controls.Add(nombretxt);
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
        private TextBox nombretxt;
        private TextBox notatxt;
        private Button agregarbtn;
        private Button modificarbtn;
        private Button eliminarbtn;
    }
}
