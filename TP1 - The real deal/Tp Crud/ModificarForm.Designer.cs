namespace Tp_Crud
{
    partial class ModificarForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            modificarbtn = new Button();
            nombretxt = new TextBox();
            apellidotxt = new TextBox();
            id = new Label();
            label2 = new Label();
            label3 = new Label();
            idupdw = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)idupdw).BeginInit();
            SuspendLayout();
            // 
            // modificarbtn
            // 
            modificarbtn.Location = new Point(110, 269);
            modificarbtn.Name = "modificarbtn";
            modificarbtn.Size = new Size(94, 29);
            modificarbtn.TabIndex = 0;
            modificarbtn.Text = "Modificar";
            modificarbtn.UseVisualStyleBackColor = true;
            modificarbtn.Click += modificarbtn_Click;
            // 
            // nombretxt
            // 
            nombretxt.Location = new Point(100, 127);
            nombretxt.Name = "nombretxt";
            nombretxt.Size = new Size(125, 27);
            nombretxt.TabIndex = 2;
            // 
            // apellidotxt
            // 
            apellidotxt.Location = new Point(100, 199);
            apellidotxt.Name = "apellidotxt";
            apellidotxt.Size = new Size(125, 27);
            apellidotxt.TabIndex = 3;
            // 
            // id
            // 
            id.AutoSize = true;
            id.Location = new Point(100, 36);
            id.Name = "id";
            id.Size = new Size(22, 20);
            id.TabIndex = 4;
            id.Text = "id";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(100, 104);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 5;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(100, 178);
            label3.Name = "label3";
            label3.Size = new Size(66, 20);
            label3.TabIndex = 6;
            label3.Text = "Apellido";
            // 
            // idupdw
            // 
            idupdw.Location = new Point(86, 59);
            idupdw.Name = "idupdw";
            idupdw.Size = new Size(150, 27);
            idupdw.TabIndex = 7;
            // 
            // ModificarForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(323, 336);
            Controls.Add(idupdw);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(id);
            Controls.Add(apellidotxt);
            Controls.Add(nombretxt);
            Controls.Add(modificarbtn);
            Name = "ModificarForm";
            Text = "ModificarForm";
            ((System.ComponentModel.ISupportInitialize)idupdw).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button modificarbtn;
        private TextBox nombretxt;
        private TextBox apellidotxt;
        private Label id;
        private Label label2;
        private Label label3;
        private NumericUpDown idupdw;
    }
}