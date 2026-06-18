namespace ControlCalificaciones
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
            lblCantidad = new Label();
            txtCantidadAlumnos = new TextBox();
            btnGenerar = new Button();
            panelAlumnos = new Panel();
            btnCalcular = new Button();
            txtResultados = new TextBox();
            SuspendLayout();
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(113, 46);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(136, 20);
            lblCantidad.TabIndex = 0;
            lblCantidad.Text = "¿Cuántos alumnos?";
            // 
            // txtCantidadAlumnos
            // 
            txtCantidadAlumnos.Location = new Point(327, 39);
            txtCantidadAlumnos.Name = "txtCantidadAlumnos";
            txtCantidadAlumnos.Size = new Size(186, 27);
            txtCantidadAlumnos.TabIndex = 1;
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(83, 96);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(212, 33);
            btnGenerar.TabIndex = 2;
            btnGenerar.Text = "Generar campos";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // panelAlumnos
            // 
            panelAlumnos.Location = new Point(12, 135);
            panelAlumnos.Name = "panelAlumnos";
            panelAlumnos.Size = new Size(758, 281);
            panelAlumnos.TabIndex = 3;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(910, 46);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(120, 57);
            btnCalcular.TabIndex = 4;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // txtResultados
            // 
            txtResultados.Location = new Point(789, 192);
            txtResultados.Multiline = true;
            txtResultados.Name = "txtResultados";
            txtResultados.ScrollBars = ScrollBars.Vertical;
            txtResultados.Size = new Size(325, 199);
            txtResultados.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1148, 491);
            Controls.Add(txtResultados);
            Controls.Add(btnCalcular);
            Controls.Add(panelAlumnos);
            Controls.Add(btnGenerar);
            Controls.Add(txtCantidadAlumnos);
            Controls.Add(lblCantidad);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCantidad;
        private TextBox txtCantidadAlumnos;
        private Button btnGenerar;
        private Panel panelAlumnos;
        private Button btnCalcular;
        private TextBox txtResultados;
    }
}
