using System.Text;

namespace RegistroDeEstudiantes
{
    public partial class Form1 : Form
    {
        private readonly StringBuilder ListaEstudiantes = new StringBuilder();

        public Form1()
        {
            InitializeComponent();

            this.AcceptButton = Agregar;
            this.CancelButton = Limpiar;

            Estudiantes.Text = Encabezado();
        }

        private static string Encabezado()
            => "Listado de Estudiantes:" + Environment.NewLine;

        private void Agregar_Click(object sender, EventArgs e)
        {
            string nombre = Nombre.Text.Trim();
            string carnet = Carnet.Text.Trim();
            string carrera = Carrera.Text.Trim();
            
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El campo Nombre no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Nombre.Focus();
                return;
            }
            if (carnet.Length != 7)
            {
                MessageBox.Show("El Carnet debe tener exactamente 7 caracteres.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Carnet.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(carrera))
            {
                MessageBox.Show("El campo Carrera no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Carrera.Focus();
                return;
            }

            ListaEstudiantes.AppendLine($"{nombre} - {carnet} - {carrera}");

            Estudiantes.Text = Encabezado() + ListaEstudiantes.ToString();

            Nombre.Clear();
            Carnet.Clear();
            Carrera.SelectedIndex = -1;
            Carrera.Text = "";
            Nombre.Focus();
        }

        private void Limpiar_Click(object sender, EventArgs e)
        {
            Nombre.Clear();
            Carnet.Clear();
            Carrera.SelectedIndex = -1;
            Carrera.Text = "";
            ListaEstudiantes.Clear();
            Estudiantes.Text = Encabezado();
            Nombre.Focus();
        }
    }
}