namespace Tp_Crud
{
    partial class AgregarForm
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
            agregarbtn = new Button();
            apellidotxt = new TextBox();
            nombretxt = new TextBox();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // agregarbtn
            // 
            agregarbtn.Location = new Point(103, 205);
            agregarbtn.Name = "agregarbtn";
            agregarbtn.Size = new Size(94, 29);
            agregarbtn.TabIndex = 0;
            agregarbtn.Text = "Agregar";
            agregarbtn.UseVisualStyleBackColor = true;
            agregarbtn.Click += agregarbtn_Click;
            // 
            // apellidotxt
            // 
            apellidotxt.Location = new Point(38, 126);
            apellidotxt.Multiline = true;
            apellidotxt.Name = "apellidotxt";
            apellidotxt.Size = new Size(223, 55);
            apellidotxt.TabIndex = 2;
            // 
            // nombretxt
            // 
            nombretxt.Location = new Point(38, 42);
            nombretxt.Multiline = true;
            nombretxt.Name = "nombretxt";
            nombretxt.Size = new Size(223, 55);
            nombretxt.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(45, 28);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 7;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(45, 113);
            label3.Name = "label3";
            label3.Size = new Size(66, 20);
            label3.TabIndex = 8;
            label3.Text = "Apellido";
            // 
            // AgregarForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(285, 252);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(nombretxt);
            Controls.Add(apellidotxt);
            Controls.Add(agregarbtn);
            Name = "AgregarForm";
            Text = "ABMForm";
            Load += ABMForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button agregarbtn;
        private TextBox apellidotxt;
        private TextBox nombretxt;
        private Label label2;
        private Label label3;
    }
}