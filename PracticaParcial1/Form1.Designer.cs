namespace PracticaParcial1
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
            button1 = new Button();
            nombretxt = new TextBox();
            notatxt = new TextBox();
            agregarbtn = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(315, 5);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(480, 442);
            dataGridView1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(51, 88);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 1;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // nombretxt
            // 
            nombretxt.Location = new Point(75, 167);
            nombretxt.Name = "nombretxt";
            nombretxt.Size = new Size(125, 27);
            nombretxt.TabIndex = 2;
            nombretxt.Text = "Nombre";
            // 
            // notatxt
            // 
            notatxt.Location = new Point(75, 233);
            notatxt.Name = "notatxt";
            notatxt.Size = new Size(125, 27);
            notatxt.TabIndex = 3;
            notatxt.Text = "Nota";
            // 
            // agregarbtn
            // 
            agregarbtn.Location = new Point(201, 312);
            agregarbtn.Name = "agregarbtn";
            agregarbtn.Size = new Size(94, 29);
            agregarbtn.TabIndex = 4;
            agregarbtn.Text = "Agregar";
            agregarbtn.UseVisualStyleBackColor = true;
            agregarbtn.Click += agregarbtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(agregarbtn);
            Controls.Add(notatxt);
            Controls.Add(nombretxt);
            Controls.Add(button1);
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
        private Button button1;
        private TextBox nombretxt;
        private TextBox notatxt;
        private Button agregarbtn;
    }
}
