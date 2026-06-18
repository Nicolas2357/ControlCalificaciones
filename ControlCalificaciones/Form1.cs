namespace ControlCalificaciones
{
    public partial class Form1 : Form
    {
        private TextBox[] txtNombres;
        private TextBox[] txtCalificaciones;

        public Form1()
        {
            InitializeComponent();
        }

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

            // Limpiar el panel antes de generar nuevos campos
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
    
       
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
