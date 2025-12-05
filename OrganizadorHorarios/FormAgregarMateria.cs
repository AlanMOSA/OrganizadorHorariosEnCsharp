using System;
using System.Windows.Forms;

namespace OrganizadorHorarios
{
    public partial class FormAgregarMateria : Form
    {
        public string NombreMateria { get; private set; }
        public string NombreMaestro { get; private set; }
        public string Dia { get; private set; }
        public string HoraInicio { get; private set; }
        public string HoraFin { get; private set; }
        public int Duracion { get; private set; }

        // Horas disponibles según tu universidad
        private string[] horasCompletas = {
           "7:00 a 7:50", "7:50 a 8:40", "8:40 a 9:30", "9:30 a 10:20",
            "10:40 a 11:30", "11:30 a 12:20", "12:20 a 13:10", "13:10 a 14:00"
        };

        public FormAgregarMateria()
        {
            InitializeComponent();
        }

        private void FormAgregarMateria_Load(object sender, EventArgs e)
        {
            // Llenar combobox de días
            cmbDia.Items.AddRange(new string[] { "LUNES", "MARTES", "MIERCOLES", "JUEVES", "VIERNES" });

            // Llenar combobox de horas de inicio
            foreach (string hora in horasCompletas)
            {
                cmbHoraInicio.Items.Add(hora);
            }

            // Llenar combobox de duración
            cmbDuracion.Items.AddRange(new string[] { "1 hora", "2 horas", "3 horas" });
            cmbDuracion.SelectedIndex = 0;

            // Actualizar horas fin inicialmente
            ActualizarHorasFin();
        }

        private void cmbHoraInicio_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarHorasFin();
        }

        private void cmbDuracion_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarHorasFin();
        }

        private void ActualizarHorasFin()
        {
            cmbHoraFin.Items.Clear();

            if (cmbHoraInicio.SelectedIndex == -1 || cmbDuracion.SelectedIndex == -1)
                return;

            int inicioIndex = cmbHoraInicio.SelectedIndex;
            int duracion = cmbDuracion.SelectedIndex + 1; // 1, 2 o 3 horas

            // CORRECIÓN: Para 1 hora, debe ser el MISMO índice
            // Para 2 horas: inicioIndex + 1, para 3 horas: inicioIndex + 2
            int finIndex = inicioIndex + (duracion - 1);

            Console.WriteLine($"DEBUG: InicioIndex: {inicioIndex}, Duración: {duracion}, FinIndex: {finIndex}");

            // Verificar que no exceda el límite de horas
            if (finIndex < horasCompletas.Length && finIndex >= 0)
            {
                string horaFinCompleta = horasCompletas[finIndex];
                // Extraer solo la hora final del formato "7:00 a 7:50" -> "7:50"
                string[] partes = horaFinCompleta.Split(' ');
                string horaFinSimple = partes[2]; // "7:50"

                cmbHoraFin.Items.Add(horaFinSimple);
                cmbHoraFin.SelectedIndex = 0;

                Console.WriteLine($"DEBUG: Hora fin calculada: {horaFinSimple}");
            }
            else
            {
                MessageBox.Show("La duración seleccionada excede el horario disponible.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbHoraFin.Text = "";
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (ValidarDatos())
            {
                NombreMateria = txtMateria.Text.Trim();
                NombreMaestro = txtMaestro.Text.Trim();
                Dia = cmbDia.Text;

                // Extraer horas del formato completo
                string horaCompleta = cmbHoraInicio.Text;
                string[] partes = horaCompleta.Split(' ');
                HoraInicio = partes[0]; // "7:00"
                HoraFin = cmbHoraFin.Text; // "7:50" (ya viene en formato simple)

                Duracion = cmbDuracion.SelectedIndex + 1;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtMateria.Text))
            {
                MessageBox.Show("Por favor ingresa el nombre de la materia", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMateria.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMaestro.Text))
            {
                MessageBox.Show("Por favor ingresa el nombre del maestro", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaestro.Focus();
                return false;
            }

            if (cmbDia.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor selecciona un día", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbDia.Focus();
                return false;
            }

            if (cmbHoraInicio.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor selecciona la hora de inicio", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbHoraInicio.Focus();
                return false;
            }

            if (cmbHoraFin.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor selecciona la hora de fin", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
    }
}