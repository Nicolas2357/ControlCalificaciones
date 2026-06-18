namespace ControlCalificaciones
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tabControlPrincipal = new TabControl();
            tabActividad1 = new TabPage();
            lblCantidad = new Label();
            txtCantidadAlumnos = new TextBox();
            btnGenerar = new Button();
            panelAlumnos = new Panel();
            btnCalcular = new Button();
            txtResultados = new TextBox();
            tabActividad2 = new TabPage();
            lblCantidadAlumnos2 = new Label();
            txtCantidadAlumnos2 = new TextBox();
            lblCantidadMaterias = new Label();
            txtCantidadMaterias = new TextBox();
            btnGenerarMatriz = new Button();
            panelMaterias = new Panel();
            panelCalificaciones = new Panel();
            btnCalcularMatriz = new Button();
            txtResultadosMatriz = new TextBox();
            tabControlPrincipal.SuspendLayout();
            tabActividad1.SuspendLayout();
            tabActividad2.SuspendLayout();
            SuspendLayout();
            //
            // tabControlPrincipal
            //
            tabControlPrincipal.Controls.Add(tabActividad1);
            tabControlPrincipal.Controls.Add(tabActividad2);
            tabControlPrincipal.Dock = DockStyle.Fill;
            tabControlPrincipal.Location = new Point(0, 0);
            tabControlPrincipal.Name = "tabControlPrincipal";
            tabControlPrincipal.SelectedIndex = 0;
            tabControlPrincipal.Size = new Size(1148, 491);
            tabControlPrincipal.TabIndex = 0;
            //
            // tabActividad1
            //
            tabActividad1.Controls.Add(lblCantidad);
            tabActividad1.Controls.Add(txtCantidadAlumnos);
            tabActividad1.Controls.Add(btnGenerar);
            tabActividad1.Controls.Add(panelAlumnos);
            tabActividad1.Controls.Add(btnCalcular);
            tabActividad1.Controls.Add(txtResultados);
            tabActividad1.Location = new Point(4, 29);
            tabActividad1.Name = "tabActividad1";
            tabActividad1.Padding = new Padding(3);
            tabActividad1.Size = new Size(1140, 458);
            tabActividad1.TabIndex = 0;
            tabActividad1.Text = "Actividad 1 - Elementos del arreglo";
            tabActividad1.UseVisualStyleBackColor = true;
            //
            // lblCantidad
            //
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(20, 20);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(136, 20);
            lblCantidad.TabIndex = 0;
            lblCantidad.Text = "¿Cuántos alumnos?";
            //
            // txtCantidadAlumnos
            //
            txtCantidadAlumnos.Location = new Point(170, 17);
            txtCantidadAlumnos.Name = "txtCantidadAlumnos";
            txtCantidadAlumnos.Size = new Size(100, 27);
            txtCantidadAlumnos.TabIndex = 1;
            //
            // btnGenerar
            //
            btnGenerar.Location = new Point(20, 55);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(212, 33);
            btnGenerar.TabIndex = 2;
            btnGenerar.Text = "Generar campos";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            //
            // panelAlumnos
            //
            panelAlumnos.AutoScroll = true;
            panelAlumnos.BorderStyle = BorderStyle.FixedSingle;
            panelAlumnos.Location = new Point(20, 100);
            panelAlumnos.Name = "panelAlumnos";
            panelAlumnos.Size = new Size(500, 280);
            panelAlumnos.TabIndex = 3;
            //
            // btnCalcular
            //
            btnCalcular.Location = new Point(560, 100);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(150, 40);
            btnCalcular.TabIndex = 4;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            //
            // txtResultados
            //
            txtResultados.Location = new Point(560, 155);
            txtResultados.Multiline = true;
            txtResultados.Name = "txtResultados";
            txtResultados.ScrollBars = ScrollBars.Vertical;
            txtResultados.Size = new Size(550, 225);
            txtResultados.TabIndex = 5;
            //
            // tabActividad2
            //
            tabActividad2.Controls.Add(lblCantidadAlumnos2);
            tabActividad2.Controls.Add(txtCantidadAlumnos2);
            tabActividad2.Controls.Add(lblCantidadMaterias);
            tabActividad2.Controls.Add(txtCantidadMaterias);
            tabActividad2.Controls.Add(btnGenerarMatriz);
            tabActividad2.Controls.Add(panelMaterias);
            tabActividad2.Controls.Add(panelCalificaciones);
            tabActividad2.Controls.Add(btnCalcularMatriz);
            tabActividad2.Controls.Add(txtResultadosMatriz);
            tabActividad2.Location = new Point(4, 29);
            tabActividad2.Name = "tabActividad2";
            tabActividad2.Padding = new Padding(3);
            tabActividad2.Size = new Size(1140, 458);
            tabActividad2.TabIndex = 1;
            tabActividad2.Text = "Actividad 2 - Arreglos multidimensionales";
            tabActividad2.UseVisualStyleBackColor = true;
            //
            // lblCantidadAlumnos2
            //
            lblCantidadAlumnos2.AutoSize = true;
            lblCantidadAlumnos2.Location = new Point(20, 15);
            lblCantidadAlumnos2.Name = "lblCantidadAlumnos2";
            lblCantidadAlumnos2.Size = new Size(136, 20);
            lblCantidadAlumnos2.TabIndex = 0;
            lblCantidadAlumnos2.Text = "¿Cuántos alumnos?";
            //
            // txtCantidadAlumnos2
            //
            txtCantidadAlumnos2.Location = new Point(170, 12);
            txtCantidadAlumnos2.Name = "txtCantidadAlumnos2";
            txtCantidadAlumnos2.Size = new Size(80, 27);
            txtCantidadAlumnos2.TabIndex = 1;
            //
            // lblCantidadMaterias
            //
            lblCantidadMaterias.AutoSize = true;
            lblCantidadMaterias.Location = new Point(280, 15);
            lblCantidadMaterias.Name = "lblCantidadMaterias";
            lblCantidadMaterias.Size = new Size(136, 20);
            lblCantidadMaterias.TabIndex = 2;
            lblCantidadMaterias.Text = "¿Cuántas materias?";
            //
            // txtCantidadMaterias
            //
            txtCantidadMaterias.Location = new Point(430, 12);
            txtCantidadMaterias.Name = "txtCantidadMaterias";
            txtCantidadMaterias.Size = new Size(80, 27);
            txtCantidadMaterias.TabIndex = 3;
            //
            // btnGenerarMatriz
            //
            btnGenerarMatriz.Location = new Point(540, 9);
            btnGenerarMatriz.Name = "btnGenerarMatriz";
            btnGenerarMatriz.Size = new Size(180, 33);
            btnGenerarMatriz.TabIndex = 4;
            btnGenerarMatriz.Text = "Generar matriz";
            btnGenerarMatriz.UseVisualStyleBackColor = true;
            btnGenerarMatriz.Click += btnGenerarMatriz_Click;
            //
            // panelMaterias
            //
            panelMaterias.AutoScroll = true;
            panelMaterias.BorderStyle = BorderStyle.FixedSingle;
            panelMaterias.Location = new Point(20, 55);
            panelMaterias.Name = "panelMaterias";
            panelMaterias.Size = new Size(300, 150);
            panelMaterias.TabIndex = 5;
            //
            // panelCalificaciones
            //
            panelCalificaciones.AutoScroll = true;
            panelCalificaciones.BorderStyle = BorderStyle.FixedSingle;
            panelCalificaciones.Location = new Point(340, 55);
            panelCalificaciones.Name = "panelCalificaciones";
            panelCalificaciones.Size = new Size(770, 280);
            panelCalificaciones.TabIndex = 6;
            //
            // btnCalcularMatriz
            //
            btnCalcularMatriz.Location = new Point(20, 215);
            btnCalcularMatriz.Name = "btnCalcularMatriz";
            btnCalcularMatriz.Size = new Size(300, 40);
            btnCalcularMatriz.TabIndex = 7;
            btnCalcularMatriz.Text = "Calcular resultados";
            btnCalcularMatriz.UseVisualStyleBackColor = true;
            btnCalcularMatriz.Click += btnCalcularMatriz_Click;
            //
            // txtResultadosMatriz
            //
            txtResultadosMatriz.Location = new Point(20, 265);
            txtResultadosMatriz.Multiline = true;
            txtResultadosMatriz.Name = "txtResultadosMatriz";
            txtResultadosMatriz.ScrollBars = ScrollBars.Vertical;
            txtResultadosMatriz.Size = new Size(1090, 180);
            txtResultadosMatriz.TabIndex = 8;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1148, 491);
            Controls.Add(tabControlPrincipal);
            Name = "Form1";
            Text = "Sistema de Control de Calificaciones";
            Load += Form1_Load;
            tabControlPrincipal.ResumeLayout(false);
            tabActividad1.ResumeLayout(false);
            tabActividad1.PerformLayout();
            tabActividad2.ResumeLayout(false);
            tabActividad2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControlPrincipal;
        private TabPage tabActividad1;
        private Label lblCantidad;
        private TextBox txtCantidadAlumnos;
        private Button btnGenerar;
        private Panel panelAlumnos;
        private Button btnCalcular;
        private TextBox txtResultados;
        private TabPage tabActividad2;
        private Label lblCantidadAlumnos2;
        private TextBox txtCantidadAlumnos2;
        private Label lblCantidadMaterias;
        private TextBox txtCantidadMaterias;
        private Button btnGenerarMatriz;
        private Panel panelMaterias;
        private Panel panelCalificaciones;
        private Button btnCalcularMatriz;
        private TextBox txtResultadosMatriz;
    }
}