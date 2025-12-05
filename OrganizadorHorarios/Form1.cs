using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OrganizadorHorarios
{
    public partial class Form1 : Form
    {
        private List<Materia> listaMaterias;
        private string[] dias = { "LUNES", "MARTES", "MIERCOLES", "JUEVES", "VIERNES" };
        private string[] horas = {
            "7:00 a 7:50", "7:50 a 8:40", "8:40 a 9:30", "9:30 a 10:20",
            "10:40 a 11:30", "11:30 a 12:20", "12:20 a 13:10", "13:10 a 14:00"

         };

        private string[] horasInicio = { "7:00", "7:50", "8:40", "9:30", "10:40", "11:30", "12:20", "13:10" };

        public Form1()
        {
            InitializeComponent();
            listaMaterias = new List<Materia>();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ConfigurarDataGridView();
        }

        private void ConfigurarDataGridView()
        {
            // Limpiar completamente el DataGridView
            dataGridViewHorario.Columns.Clear();
            dataGridViewHorario.Rows.Clear();

            // Configurar propiedades básicas
            dataGridViewHorario.AllowUserToAddRows = false;
            dataGridViewHorario.AllowUserToDeleteRows = false;
            dataGridViewHorario.ReadOnly = true;
            dataGridViewHorario.RowHeadersVisible = false;
            dataGridViewHorario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Agregar columna de HORA
            DataGridViewTextBoxColumn colHora = new DataGridViewTextBoxColumn();
            colHora.HeaderText = "HORA";
            colHora.Name = "Hora";
            colHora.Width = 120;
            colHora.DefaultCellStyle.BackColor = Color.LightGray;
            colHora.DefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
            colHora.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewHorario.Columns.Add(colHora);

            // Agregar columnas de días
            foreach (string dia in dias)
            {
                DataGridViewTextBoxColumn colDia = new DataGridViewTextBoxColumn();
                colDia.HeaderText = dia;
                colDia.Name = dia;
                colDia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                colDia.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dataGridViewHorario.Columns.Add(colDia);
            }

            // Agregar filas con las horas
            for (int i = 0; i < horas.Length; i++)
            {
                int rowIndex = dataGridViewHorario.Rows.Add();
                dataGridViewHorario.Rows[rowIndex].Cells[0].Value = horas[i];

                // Marcar el receso
                if (horas[i] == "10:40 a 11:30")
                {
                    dataGridViewHorario.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
                    dataGridViewHorario.Rows[rowIndex].DefaultCellStyle.Font = new Font("Arial", 8, FontStyle.Italic);
                }

                // Color alternado para las filas
                else if (i % 2 == 0)
                {
                    dataGridViewHorario.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightCyan;
                }
            }

            // Estilizar headers
            dataGridViewHorario.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dataGridViewHorario.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewHorario.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dataGridViewHorario.EnableHeadersVisualStyles = false;

            // Ajustar altura de filas
            dataGridViewHorario.RowTemplate.Height = 60;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            using (FormAgregarMateria formAgregar = new FormAgregarMateria())
            {
                if (formAgregar.ShowDialog() == DialogResult.OK)
                {
                    Materia nuevaMateria = new Materia
                    {
                        Nombre = formAgregar.NombreMateria,
                        Maestro = formAgregar.NombreMaestro,
                        Dia = formAgregar.Dia,
                        HoraInicio = formAgregar.HoraInicio,
                        HoraFin = formAgregar.HoraFin,
                        Duracion = formAgregar.Duracion
                    };

                    listaMaterias.Add(nuevaMateria);
                    ActualizarHorario();
                    ActualizarContadorMaterias();

                    MessageBox.Show("Materia agregada correctamente!", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }


        private void ActualizarHorario()
        {
            // Limpiar todo el horario (excepto la columna HORA)
            for (int row = 0; row < dataGridViewHorario.Rows.Count; row++)
            {
                for (int col = 1; col < dataGridViewHorario.Columns.Count; col++)
                {
                    dataGridViewHorario.Rows[row].Cells[col].Value = "";
                    dataGridViewHorario.Rows[row].Cells[col].Style.BackColor = Color.White;
                }
            }

            // Asignar cada materia
            foreach (Materia materia in listaMaterias)
            {
                int columnaDia = Array.IndexOf(dias, materia.Dia) + 1;

                // Encontrar la fila de inicio
                int filaInicio = -1;
                for (int i = 0; i < horas.Length; i++)
                {
                    if (horas[i].StartsWith(materia.HoraInicio))
                    {
                        filaInicio = i;
                        break;
                    }
                }

                if (filaInicio != -1 && columnaDia != -1)
                {
                    // Asignar la materia a todas las horas que ocupa
                    for (int i = 0; i < materia.Duracion; i++)
                    {
                        int filaActual = filaInicio + i;
                        if (filaActual < dataGridViewHorario.Rows.Count)
                        {
                            dataGridViewHorario.Rows[filaActual].Cells[columnaDia].Value =
                                $"{materia.Nombre}\n{materia.Maestro}";
                            dataGridViewHorario.Rows[filaActual].Cells[columnaDia].Style.BackColor =
                                ObtenerColorMateria(materia.Nombre);
                        }
                    }
                }
            }
        }


        private Color ObtenerColorMateria(string nombreMateria)
        {
            // Asignar colores diferentes por materia
            int hash = nombreMateria.GetHashCode();
            Color[] colores = {
                Color.LightGreen, Color.LightBlue, Color.LightPink,
                Color.LightGoldenrodYellow, Color.LightCoral,
                Color.LightSeaGreen, Color.LightSteelBlue
            };
            return colores[Math.Abs(hash) % colores.Length];
        }

        private void ActualizarContadorMaterias()
        {
            lblMateriasAgregadas.Text = $"Materias agregadas: {listaMaterias.Count}";
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("¿Estás seguro de que quieres limpiar todo el horario?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                listaMaterias.Clear();
                ActualizarHorario();
                ActualizarContadorMaterias();
            }
        }


        private void ExportarHorarioComoImagen(string filePath)
        {
            // Calcular el tamaño necesario para la imagen
            int width = dataGridViewHorario.Width;
            int height = dataGridViewHorario.Height + 100; // Espacio extra para el título

            // Crear bitmap
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Configurar calidad de la imagen
                    graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                    // Fondo blanco
                    graphics.Clear(Color.White);

                    // Dibujar el título
                    using (Font titleFont = new Font("Arial", 16, FontStyle.Bold))
                    using (Brush titleBrush = new SolidBrush(Color.DarkBlue))
                    {
                        string title = "HORARIO UNIVERSITARIO";
                        SizeF titleSize = graphics.MeasureString(title, titleFont);
                        float titleX = (width - titleSize.Width) / 2;
                        graphics.DrawString(title, titleFont, titleBrush, titleX, 20);
                    }

                    // Dibujar la fecha
                    using (Font dateFont = new Font("Arial", 10))
                    using (Brush dateBrush = new SolidBrush(Color.Black))
                    {
                        string fecha = DateTime.Now.ToString("dd/MM/yyyy");
                        graphics.DrawString($"Generado: {fecha}", dateFont, dateBrush, 20, 60);
                    }

                    // Dibujar el DataGridView
                    DataGridViewRow[] rows = new DataGridViewRow[dataGridViewHorario.Rows.Count];
                    dataGridViewHorario.Rows.CopyTo(rows, 0);

                    DataGridViewColumn[] cols = new DataGridViewColumn[dataGridViewHorario.Columns.Count];
                    dataGridViewHorario.Columns.CopyTo(cols, 0);

                    // Posición Y donde empezará el DataGridView en la imagen
                    int startY = 100;

                    // Dibujar encabezados de columnas
                    int xPos = 0;
                    int headerHeight = 40;
                    int rowHeight = 60;

                    using (Font headerFont = new Font("Arial", 10, FontStyle.Bold))
                    using (Brush headerBrush = new SolidBrush(Color.White))
                    using (Brush headerBorderBrush = new SolidBrush(Color.Black))
                    {
                        for (int col = 0; col < cols.Length; col++)
                        {
                            int colWidth = cols[col].Width;

                            // Dibujar fondo del encabezado
                            graphics.FillRectangle(new SolidBrush(Color.Navy),
                                xPos, startY, colWidth, headerHeight);

                            // Dibujar borde
                            graphics.DrawRectangle(Pens.Black, xPos, startY, colWidth, headerHeight);

                            // Dibujar texto centrado
                            string headerText = cols[col].HeaderText;
                            SizeF textSize = graphics.MeasureString(headerText, headerFont);
                            float textX = xPos + (colWidth - textSize.Width) / 2;
                            float textY = startY + (headerHeight - textSize.Height) / 2;

                            graphics.DrawString(headerText, headerFont, headerBrush, textX, textY);

                            xPos += colWidth;
                        }
                    }

                    // Dibujar filas
                    int currentY = startY + headerHeight;

                    for (int row = 0; row < rows.Length; row++)
                    {
                        xPos = 0;
                        DataGridViewRow currentRow = rows[row];

                        for (int col = 0; col < cols.Length; col++)
                        {
                            int colWidth = cols[col].Width;
                            object cellValue = currentRow.Cells[col].Value;
                            Color cellBackColor = currentRow.Cells[col].Style.BackColor;
                            Color cellForeColor = currentRow.Cells[col].Style.ForeColor;

                            // Si no hay color de fondo, usar el default
                            if (cellBackColor == Color.Empty || cellBackColor == Color.White)
                            {
                                // Alternar colores para mejor legibilidad
                                cellBackColor = (row % 2 == 0) ? Color.LightCyan : Color.White;
                            }

                            // Dibujar fondo de la celda
                            graphics.FillRectangle(new SolidBrush(cellBackColor),
                                xPos, currentY, colWidth, rowHeight);

                            // Dibujar borde de la celda
                            graphics.DrawRectangle(Pens.Black, xPos, currentY, colWidth, rowHeight);

                            // Dibujar contenido de la celda si existe
                            if (cellValue != null && !string.IsNullOrEmpty(cellValue.ToString()))
                            {
                                using (Font cellFont = new Font("Arial", 8))
                                using (Brush cellBrush = new SolidBrush(cellForeColor == Color.Empty ? Color.Black : cellForeColor))
                                {
                                    string cellText = cellValue.ToString();

                                    // Dividir el texto en líneas si tiene \n
                                    string[] lines = cellText.Split('\n');

                                    for (int line = 0; line < lines.Length; line++)
                                    {
                                        if (!string.IsNullOrEmpty(lines[line]))
                                        {
                                            SizeF lineSize = graphics.MeasureString(lines[line], cellFont);
                                            float lineX = xPos + (colWidth - lineSize.Width) / 2;
                                            float lineY = currentY + 10 + (line * (lineSize.Height + 2));

                                            graphics.DrawString(lines[line], cellFont, cellBrush, lineX, lineY);
                                        }
                                    }
                                }
                            }

                            xPos += colWidth;
                        }

                        currentY += rowHeight;
                    }
                }

                // Guardar la imagen
                bitmap.Save(filePath, GetImageFormat(filePath));
            }
        }

        private System.Drawing.Imaging.ImageFormat GetImageFormat(string filePath)
        {
            string extension = System.IO.Path.GetExtension(filePath).ToLower();

            switch (extension)
            {
                case ".jpg":
                case ".jpeg":
                    return System.Drawing.Imaging.ImageFormat.Jpeg;
                case ".png":
                default:
                    return System.Drawing.Imaging.ImageFormat.Png;
            }
        }



        private void btnExportar_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Imagen PNG (*.png)|*.png|Imagen JPEG (*.jpg)|*.jpg";
                saveFileDialog.Title = "Exportar horario como imagen";
                saveFileDialog.FileName = $"Horario_Universidad_{DateTime.Now:yyyyMMdd}";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportarHorarioComoImagen(saveFileDialog.FileName);
                    MessageBox.Show("Horario exportado como imagen exitosamente!", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnVistaPrevia_Click(object sender, EventArgs e)
        {
            using (Form vistaPreviaForm = new Form())
            {
                vistaPreviaForm.Text = "Vista Previa del Horario - Organizador de Horarios";
                vistaPreviaForm.Size = new Size(1000, 700);
                vistaPreviaForm.StartPosition = FormStartPosition.CenterScreen;
                vistaPreviaForm.BackColor = Color.White;
                vistaPreviaForm.Icon = this.Icon; // Usar el mismo ícono del formulario principal

                // Panel para contener todo
                Panel panel = new Panel();
                panel.Dock = DockStyle.Fill;
                panel.AutoScroll = true;

                // PictureBox para mostrar la imagen
                PictureBox pictureBox = new PictureBox();
                pictureBox.SizeMode = PictureBoxSizeMode.AutoSize;
                pictureBox.BorderStyle = BorderStyle.FixedSingle;

                // Botón para cerrar
                Button btnCerrar = new Button();
                btnCerrar.Text = "Cerrar Vista Previa";
                btnCerrar.BackColor = Color.DodgerBlue;
                btnCerrar.ForeColor = Color.White;
                btnCerrar.Font = new Font("Arial", 10, FontStyle.Bold);
                btnCerrar.Size = new Size(150, 35);
                btnCerrar.Location = new Point(425, 10);
                btnCerrar.Click += (s, args) => vistaPreviaForm.Close();

                // Botón para exportar desde la vista previa
                Button btnExportarDesdeVista = new Button();
                btnExportarDesdeVista.Text = "💾 Exportar Imagen";
                btnExportarDesdeVista.BackColor = Color.ForestGreen;
                btnExportarDesdeVista.ForeColor = Color.White;
                btnExportarDesdeVista.Font = new Font("Arial", 10, FontStyle.Bold);
                btnExportarDesdeVista.Size = new Size(150, 35);
                btnExportarDesdeVista.Location = new Point(425, 55);
                btnExportarDesdeVista.Click += (s, args) =>
                {
                    using (SaveFileDialog saveDialog = new SaveFileDialog())
                    {
                        saveDialog.Filter = "Imagen PNG (*.png)|*.png|Imagen JPEG (*.jpg)|*.jpg";
                        saveDialog.FileName = $"Horario_Universidad_{DateTime.Now:yyyyMMdd}";
                        if (saveDialog.ShowDialog() == DialogResult.OK)
                        {
                            ((Bitmap)pictureBox.Image).Save(saveDialog.FileName, GetImageFormat(saveDialog.FileName));
                            MessageBox.Show("Imagen exportada exitosamente!", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                };

                // Generar la imagen del horario
                Bitmap imagenHorario = GenerarImagenHorario();
                pictureBox.Image = imagenHorario;
                pictureBox.Location = new Point(20, 100);

                // Agregar controles al formulario
                panel.Controls.Add(btnCerrar);
                panel.Controls.Add(btnExportarDesdeVista);
                panel.Controls.Add(pictureBox);
                vistaPreviaForm.Controls.Add(panel);

                vistaPreviaForm.ShowDialog();

                // Liberar recursos
                imagenHorario.Dispose();
            }
        }

        private Bitmap GenerarImagenHorario()
        { // Reutilizamos el mismo código de exportación pero retornamos el Bitmap
            int width = dataGridViewHorario.Width;
            int height = dataGridViewHorario.Height + 150; // Más espacio para el título y márgenes

            Bitmap bitmap = new Bitmap(width, height);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                graphics.Clear(Color.White);

                // Dibujar título principal
                using (Font titleFont = new Font("Arial", 18, FontStyle.Bold))
                using (Brush titleBrush = new SolidBrush(Color.DarkBlue))
                {
                    string title = "HORARIO UNIVERSITARIO";
                    SizeF titleSize = graphics.MeasureString(title, titleFont);
                    float titleX = (width - titleSize.Width) / 2;
                    graphics.DrawString(title, titleFont, titleBrush, titleX, 20);
                }

                // Dibujar fecha
                using (Font dateFont = new Font("Arial", 10))
                using (Brush dateBrush = new SolidBrush(Color.Gray))
                {
                    string fecha = DateTime.Now.ToString("dddd, dd MMMM yyyy - hh:mm tt");
                    graphics.DrawString(fecha, dateFont, dateBrush, 20, 60);
                }

                // Dibujar el DataGridView (mismo código que en ExportarHorarioComoImagen)
                // ... (copia aquí todo el código de dibujo del DataGridView del método ExportarHorarioComoImagen)
                // Comienza desde "Dibujar encabezados de columnas" hasta el final del método
            }

            return bitmap;
        }


        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            var result = MessageBox.Show("¿Estás seguro de que quieres limpiar todo el horario?",
       "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                listaMaterias.Clear();
                ActualizarHorario();
                ActualizarContadorMaterias();
                MessageBox.Show("Horario limpiado correctamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }




    }
}


