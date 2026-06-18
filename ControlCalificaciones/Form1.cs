namespace ControlCalificaciones
{
    public partial class Form1 : Form
    {
        // --- Actividad 1 ---
        private TextBox[] txtNombres;
        private TextBox[] txtCalificaciones;

        // --- Actividad 2 ---
        private TextBox[] txtNombresAlumnos2;
        private TextBox[] txtNombresMaterias2;
        private TextBox[,,] txtCalifMatriz; // [alumno, materia, parcial]
        private int cantidadAlumnos2;
        private int cantidadMaterias2;
        private const int PARCIALES = 3;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // =================== ACTIVIDAD 1 ===================

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            int cantidad;
            bool esValido = int.TryParse(txtCantidadAlumnos.Text, out cantidad);

            if (!esValido || cantidad <= 0)
            {
                MessageBox.Show("Ingresa un numero valido mayor a 0.", "Dato invalido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panelAlumnos.Controls.Clear();

            txtNombres = new TextBox[cantidad];
            txtCalificaciones = new TextBox[cantidad];

            int espaciado = 30;

            for (int i = 0; i < cantidad; i++)
            {
                Label lblNombre = new Label();
                lblNombre.Text = $"Alumno {i + 1} - Nombre:";
                lblNombre.Location = new System.Drawing.Point(10, 10 + i * espaciado);
                lblNombre.AutoSize = true;

                TextBox txtNombre = new TextBox();
                txtNombre.Location = new System.Drawing.Point(140, 8 + i * espaciado);
                txtNombre.Width = 120;

                Label lblCalif = new Label();
                lblCalif.Text = "Calificacion:";
                lblCalif.Location = new System.Drawing.Point(270, 10 + i * espaciado);
                lblCalif.AutoSize = true;

                TextBox txtCalif = new TextBox();
                txtCalif.Location = new System.Drawing.Point(350, 8 + i * espaciado);
                txtCalif.Width = 60;

                panelAlumnos.Controls.Add(lblNombre);
                panelAlumnos.Controls.Add(txtNombre);
                panelAlumnos.Controls.Add(lblCalif);
                panelAlumnos.Controls.Add(txtCalif);

                txtNombres[i] = txtNombre;
                txtCalificaciones[i] = txtCalif;
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtNombres == null || txtNombres.Length == 0)
            {
                MessageBox.Show("Primero genera los campos de alumnos.", "Atencion",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cantidad = txtNombres.Length;
            string[] nombres = new string[cantidad];
            double[] calificaciones = new double[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                string nombre = txtNombres[i].Text.Trim();
                if (string.IsNullOrEmpty(nombre))
                {
                    nombre = $"Alumno {i + 1}";
                }
                nombres[i] = nombre;

                double calif;
                bool esValido = double.TryParse(txtCalificaciones[i].Text, out calif);
                if (!esValido)
                {
                    MessageBox.Show($"Calificacion invalida para {nombre}.", "Dato invalido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                calificaciones[i] = calif;
            }

            GestorCalificaciones gestor = new GestorCalificaciones(nombres, calificaciones);
            txtResultados.Text = gestor.GenerarReporteCompleto();
        }

        // =================== ACTIVIDAD 2 ===================

        private void btnGenerarMatriz_Click(object sender, EventArgs e)
        {
            bool alumnosValido = int.TryParse(txtCantidadAlumnos2.Text, out cantidadAlumnos2);
            bool materiasValido = int.TryParse(txtCantidadMaterias.Text, out cantidadMaterias2);

            if (!alumnosValido || cantidadAlumnos2 <= 0 || !materiasValido || cantidadMaterias2 <= 0)
            {
                MessageBox.Show("Ingresa numeros validos mayores a 0 para alumnos y materias.",
                    "Dato invalido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- Generar campos de nombres de alumnos ---
            panelMaterias.Controls.Clear();
            panelCalificaciones.Controls.Clear();

            txtNombresMaterias2 = new TextBox[cantidadMaterias2];
            int espaciadoMaterias = 30;

            for (int m = 0; m < cantidadMaterias2; m++)
            {
                Label lbl = new Label();
                lbl.Text = $"Materia {m + 1}:";
                lbl.Location = new System.Drawing.Point(10, 10 + m * espaciadoMaterias);
                lbl.AutoSize = true;

                TextBox txt = new TextBox();
                txt.Location = new System.Drawing.Point(100, 8 + m * espaciadoMaterias);
                txt.Width = 150;

                panelMaterias.Controls.Add(lbl);
                panelMaterias.Controls.Add(txt);

                txtNombresMaterias2[m] = txt;
            }

            // --- Generar campos de calificaciones: alumno x materia x parcial ---
            txtNombresAlumnos2 = new TextBox[cantidadAlumnos2];
            txtCalifMatriz = new TextBox[cantidadAlumnos2, cantidadMaterias2, PARCIALES];

            int y = 10;
            int filaAltura = 28;
            int anchoCalif = 50;
            int separacionCalif = 55;

            for (int a = 0; a < cantidadAlumnos2; a++)
            {
                Label lblAlumno = new Label();
                lblAlumno.Text = $"Alumno {a + 1}:";
                lblAlumno.Location = new System.Drawing.Point(10, y);
                lblAlumno.AutoSize = true;

                TextBox txtAlumno = new TextBox();
                txtAlumno.Location = new System.Drawing.Point(90, y - 2);
                txtAlumno.Width = 100;

                panelCalificaciones.Controls.Add(lblAlumno);
                panelCalificaciones.Controls.Add(txtAlumno);
                txtNombresAlumnos2[a] = txtAlumno;

                int xCalif = 200;

                for (int m = 0; m < cantidadMaterias2; m++)
                {
                    Label lblMat = new Label();
                    lblMat.Text = $"M{m + 1}:";
                    lblMat.Location = new System.Drawing.Point(xCalif, y);
                    lblMat.AutoSize = true;
                    panelCalificaciones.Controls.Add(lblMat);
                    xCalif += 30;

                    for (int p = 0; p < PARCIALES; p++)
                    {
                        TextBox txtC = new TextBox();
                        txtC.Location = new System.Drawing.Point(xCalif, y - 2);
                        txtC.Width = anchoCalif - 10;

                        panelCalificaciones.Controls.Add(txtC);
                        txtCalifMatriz[a, m, p] = txtC;

                        xCalif += separacionCalif - 10;
                    }
                    xCalif += 10;
                }

                y += filaAltura;
            }
        }

        private void btnCalcularMatriz_Click(object sender, EventArgs e)
        {
            if (txtCalifMatriz == null)
            {
                MessageBox.Show("Primero genera la matriz de calificaciones.", "Atencion",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] nombresAlumnos = new string[cantidadAlumnos2];
            string[] nombresMaterias = new string[cantidadMaterias2];

            for (int a = 0; a < cantidadAlumnos2; a++)
            {
                string nombre = txtNombresAlumnos2[a].Text.Trim();
                nombresAlumnos[a] = string.IsNullOrEmpty(nombre) ? $"Alumno {a + 1}" : nombre;
            }

            for (int m = 0; m < cantidadMaterias2; m++)
            {
                string nombre = txtNombresMaterias2[m].Text.Trim();
                nombresMaterias[m] = string.IsNullOrEmpty(nombre) ? $"Materia {m + 1}" : nombre;
            }

            GestorMatrizCalificaciones gestor = new GestorMatrizCalificaciones(nombresAlumnos, nombresMaterias);

            for (int a = 0; a < cantidadAlumnos2; a++)
            {
                for (int m = 0; m < cantidadMaterias2; m++)
                {
                    for (int p = 0; p < PARCIALES; p++)
                    {
                        double valor;
                        bool valido = double.TryParse(txtCalifMatriz[a, m, p].Text, out valor);
                        if (!valido)
                        {
                            MessageBox.Show(
                                $"Calificacion invalida: {nombresAlumnos[a]} - {nombresMaterias[m]} - Parcial {p + 1}",
                                "Dato invalido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        gestor.AsignarCalificacion(a, m, p, valor);
                    }
                }
            }

            txtResultadosMatriz.Text = gestor.GenerarReporteCompleto();
        }

        
    }
}
