namespace RegistroDeEstudiantes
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
            Nombre = new TextBox();
            Carnet = new TextBox();
            Carrera = new ComboBox();
            Agregar = new Button();
            Limpiar = new Button();
            Estudiantes = new Label();
            SuspendLayout();
            // 
            // Nombre
            // 
            Nombre.Location = new Point(128, 32);
            Nombre.Name = "Nombre";
            Nombre.Size = new Size(100, 23);
            Nombre.TabIndex = 0;
            // 
            // Carnet
            // 
            Carnet.Location = new Point(262, 32);
            Carnet.Name = "Carnet";
            Carnet.Size = new Size(100, 23);
            Carnet.TabIndex = 1;
            // 
            // Carrera
            // 
            Carrera.FormattingEnabled = true;
            Carrera.Location = new Point(390, 32);
            Carrera.Name = "Carrera";
            Carrera.Size = new Size(121, 23);
            Carrera.TabIndex = 2;
            // 
            // Agregar
            // 
            Agregar.Location = new Point(205, 83);
            Agregar.Name = "Agregar";
            Agregar.Size = new Size(75, 23);
            Agregar.TabIndex = 3;
            Agregar.Text = "Agregar";
            Agregar.UseVisualStyleBackColor = true;
            Agregar.Click += Agregar_Click;
            // 
            // Limpiar
            // 
            Limpiar.Location = new Point(340, 83);
            Limpiar.Name = "Limpiar";
            Limpiar.Size = new Size(75, 23);
            Limpiar.TabIndex = 4;
            Limpiar.Text = "Limpiar";
            Limpiar.UseVisualStyleBackColor = true;
            Limpiar.Click += Limpiar_Click;
            // 
            // Estudiantes
            // 
            Estudiantes.AutoSize = true;
            Estudiantes.Location = new Point(296, 143);
            Estudiantes.Name = "Estudiantes";
            Estudiantes.Size = new Size(70, 15);
            Estudiantes.TabIndex = 5;
            Estudiantes.Text = "Estudiantes:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Estudiantes);
            Controls.Add(Limpiar);
            Controls.Add(Agregar);
            Controls.Add(Carrera);
            Controls.Add(Carnet);
            Controls.Add(Nombre);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Nombre;
        private TextBox Carnet;
        private ComboBox Carrera;
        private Button Agregar;
        private Button Limpiar;
        private Label Estudiantes;
    }
}
