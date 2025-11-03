using System;
using System.Drawing;
using System.Windows.Forms;
using UMGBusApp.Logic;
using UMGBusApp.Models;

namespace UMGBusApp.UI
{
    public class FormHorarios : Form
    {
        private ComboBox cmbRuta, cmbDiaSemana, cmbEstado;
        private DateTimePicker dtpSalida, dtpLlegada;
        private TextBox txtFrecuencia, txtDuracion;
        private Button btnGuardar, btnLimpiar, btnEliminar, btnVolver;
        private DataGridView dgvHorarios;
        private HorarioService service = new HorarioService();
        private RutaService rutaService = new RutaService();
        private Panel panelForm, panelHeader, panelGrid;
        private Label lblContador;
        public event EventHandler VolverAlInicio;

        public FormHorarios()
        {
            ConfigurarFormulario();
            CrearHeader();
            CrearPanelFormulario();
            CrearDataGridView();
            CargarCombos();
            CargarHorarios();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Sistema de Gestión de Horarios - UMG Bus";
            this.BackColor = Color.FromArgb(236, 240, 245);
            this.AutoScroll = true;
        }

        private void CrearHeader()
        {
            panelHeader = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1150, 80),
                BackColor = Color.FromArgb(30, 39, 46)
            };

            panelHeader.Paint += (s, e) =>
            {
                System.Drawing.Drawing2D.LinearGradientBrush brush =
                    new System.Drawing.Drawing2D.LinearGradientBrush(
                        panelHeader.ClientRectangle,
                        Color.FromArgb(30, 39, 46),
                        Color.FromArgb(45, 52, 54),
                        45f);
                e.Graphics.FillRectangle(brush, panelHeader.ClientRectangle);
            };

            btnVolver = new Button
            {
                Text = "← Volver",
                Location = new Point(20, 25),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Click += (s, e) => VolverAlInicio?.Invoke(this, EventArgs.Empty);
            btnVolver.MouseEnter += (s, e) => btnVolver.BackColor = Color.FromArgb(41, 128, 185);
            btnVolver.MouseLeave += (s, e) => btnVolver.BackColor = Color.FromArgb(52, 73, 94);
            panelHeader.Controls.Add(btnVolver);

            Panel iconPanel = new Panel
            {
                Location = new Point(140, 15),
                Size = new Size(50, 50),
                BackColor = Color.FromArgb(255, 184, 34)
            };
            iconPanel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (Font iconFont = new Font("Segoe UI", 24, FontStyle.Bold))
                {
                    e.Graphics.DrawString("🕐", iconFont, Brushes.White, new PointF(8, 5));
                }
            };
            panelHeader.Controls.Add(iconPanel);

            Label lblTitulo = new Label
            {
                Text = "GESTIÓN DE HORARIOS",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(205, 20),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitulo);

            Label lblSubtitulo = new Label
            {
                Text = "Sistema de Programación de Horarios y Frecuencias",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 200, 200),
                Location = new Point(205, 47),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblSubtitulo);

            this.Controls.Add(panelHeader);
        }

        private void CrearPanelFormulario()
        {
            panelForm = new Panel
            {
                Location = new Point(20, 100),
                Size = new Size(420, 600),
                BackColor = Color.White
            };

            panelForm.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (Pen borderPen = new Pen(Color.FromArgb(220, 225, 230), 2))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, panelForm.Width - 1, panelForm.Height - 1);
                }
            };

            Panel panelFormHeader = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(420, 60),
                BackColor = Color.FromArgb(22, 160, 133)
            };

            Label lblFormTitulo = new Label
            {
                Text = "PROGRAMAR HORARIO",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelFormHeader.Controls.Add(lblFormTitulo);
            panelForm.Controls.Add(panelFormHeader);

            int yPos = 85;
            int spacing = 78;

            // Ruta
            Label lblRuta = new Label
            {
                Text = "RUTA",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblRuta);

            cmbRuta = new ComboBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            panelForm.Controls.Add(cmbRuta);
            yPos += spacing;

            // Día de la Semana
            Label lblDia = new Label
            {
                Text = "DÍA DE LA SEMANA",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblDia);

            cmbDiaSemana = new ComboBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            cmbDiaSemana.Items.AddRange(new[] { "Todos los días", "Lunes a Viernes", "Fines de Semana",
                "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" });
            cmbDiaSemana.SelectedIndex = 0;
            panelForm.Controls.Add(cmbDiaSemana);
            yPos += spacing;

            // Hora de Salida
            Label lblSalida = new Label
            {
                Text = "HORA DE SALIDA",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(175, 15)
            };
            panelForm.Controls.Add(lblSalida);

            dtpSalida = new DateTimePicker
            {
                Location = new Point(25, yPos + 18),
                Width = 175,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true
            };
            panelForm.Controls.Add(dtpSalida);

            // Hora de Llegada
            Label lblLlegada = new Label
            {
                Text = "HORA DE LLEGADA",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(220, yPos),
                Size = new Size(175, 15)
            };
            panelForm.Controls.Add(lblLlegada);

            dtpLlegada = new DateTimePicker
            {
                Location = new Point(220, yPos + 18),
                Width = 175,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true
            };
            panelForm.Controls.Add(dtpLlegada);
            yPos += 68;

            // Duración Estimada
            Label lblDuracion = new Label
            {
                Text = "DURACIÓN ESTIMADA",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(175, 15)
            };
            panelForm.Controls.Add(lblDuracion);

            txtDuracion = new TextBox
            {
                Location = new Point(25, yPos + 18),
                Width = 175,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 251, 252),
                ReadOnly = true
            };
            panelForm.Controls.Add(txtDuracion);

            // Calcular duración automáticamente
            dtpSalida.ValueChanged += CalcularDuracion;
            dtpLlegada.ValueChanged += CalcularDuracion;

            // Frecuencia (minutos)
            Label lblFrecuencia = new Label
            {
                Text = "FRECUENCIA (MIN)",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(220, yPos),
                Size = new Size(175, 15)
            };
            panelForm.Controls.Add(lblFrecuencia);

            txtFrecuencia = new TextBox
            {
                Location = new Point(220, yPos + 18),
                Width = 175,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            txtFrecuencia.ForeColor = Color.Gray;
            txtFrecuencia.Text = "Ej: 30";
            txtFrecuencia.Tag = "Ej: 30";
            txtFrecuencia.GotFocus += (s, e) =>
            {
                if (txtFrecuencia.Text == txtFrecuencia.Tag.ToString())
                {
                    txtFrecuencia.Text = "";
                    txtFrecuencia.ForeColor = Color.Black;
                }
            };
            txtFrecuencia.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtFrecuencia.Text))
                {
                    txtFrecuencia.Text = txtFrecuencia.Tag.ToString();
                    txtFrecuencia.ForeColor = Color.Gray;
                }
            };
            panelForm.Controls.Add(txtFrecuencia);
            yPos += 68;

            // Estado
            Label lblEstado = new Label
            {
                Text = "ESTADO",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblEstado);

            cmbEstado = new ComboBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            cmbEstado.Items.AddRange(new[] { "Activo", "Suspendido", "Cancelado" });
            cmbEstado.SelectedIndex = 0;
            panelForm.Controls.Add(cmbEstado);
            yPos += 58;

            // Botones
            btnGuardar = new Button
            {
                Text = "GUARDAR",
                Location = new Point(25, yPos),
                Size = new Size(172, 45),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;
            btnGuardar.MouseEnter += (s, e) => btnGuardar.BackColor = Color.FromArgb(39, 174, 96);
            btnGuardar.MouseLeave += (s, e) => btnGuardar.BackColor = Color.FromArgb(46, 204, 113);

            btnLimpiar = new Button
            {
                Text = "LIMPIAR",
                Location = new Point(207, yPos),
                Size = new Size(188, 45),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Click += (s, e) => LimpiarFormulario();
            btnLimpiar.MouseEnter += (s, e) => btnLimpiar.BackColor = Color.FromArgb(127, 140, 141);
            btnLimpiar.MouseLeave += (s, e) => btnLimpiar.BackColor = Color.FromArgb(149, 165, 166);

            panelForm.Controls.Add(btnGuardar);
            panelForm.Controls.Add(btnLimpiar);

            this.Controls.Add(panelForm);
        }

        private void CalcularDuracion(object sender, EventArgs e)
        {
            TimeSpan salida = dtpSalida.Value.TimeOfDay;
            TimeSpan llegada = dtpLlegada.Value.TimeOfDay;

            TimeSpan duracion = llegada > salida ? llegada - salida : TimeSpan.FromHours(24) - salida + llegada;

            int horas = (int)duracion.TotalHours;
            int minutos = duracion.Minutes;

            txtDuracion.Text = $"{horas:D2}:{minutos:D2} hrs";
        }

        private void CrearDataGridView()
        {
            panelGrid = new Panel
            {
                Location = new Point(460, 100),
                Size = new Size(670, 600),
                BackColor = Color.White
            };

            panelGrid.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (Pen borderPen = new Pen(Color.FromArgb(220, 225, 230), 2))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, panelGrid.Width - 1, panelGrid.Height - 1);
                }
            };

            Panel panelGridHeader = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(670, 60),
                BackColor = Color.FromArgb(52, 73, 94)
            };

            Label lblTituloGrid = new Label
            {
                Text = "HORARIOS PROGRAMADOS",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblTituloGrid);

            lblContador = new Label
            {
                Text = "Total: 0 horarios",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 200, 200),
                Location = new Point(530, 22),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblContador);

            panelGrid.Controls.Add(panelGridHeader);

            dgvHorarios = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(630, 440),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(240, 240, 240)
            };

            dgvHorarios.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 160, 133);
            dgvHorarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHorarios.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvHorarios.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
            dgvHorarios.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvHorarios.ColumnHeadersHeight = 45;

            dgvHorarios.DefaultCellStyle.SelectionBackColor = Color.FromArgb(22, 160, 133);
            dgvHorarios.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvHorarios.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvHorarios.DefaultCellStyle.Padding = new Padding(5);
            dgvHorarios.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvHorarios.RowTemplate.Height = 40;

            dgvHorarios.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            dgvHorarios.SelectionChanged += DgvHorarios_SelectionChanged;

            panelGrid.Controls.Add(dgvHorarios);

            // Botón eliminar
            btnEliminar = new Button
            {
                Text = "🗑️ Eliminar Seleccionado",
                Location = new Point(20, 535),
                Size = new Size(630, 45),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += BtnEliminar_Click;
            btnEliminar.MouseEnter += (s, e) => { if (btnEliminar.Enabled) btnEliminar.BackColor = Color.FromArgb(192, 57, 43); };
            btnEliminar.MouseLeave += (s, e) => { if (btnEliminar.Enabled) btnEliminar.BackColor = Color.FromArgb(231, 76, 60); };
            panelGrid.Controls.Add(btnEliminar);

            this.Controls.Add(panelGrid);
        }

        private void DgvHorarios_SelectionChanged(object sender, EventArgs e)
        {
            btnEliminar.Enabled = dgvHorarios.SelectedRows.Count > 0;
        }

        private void CargarCombos()
        {
            try
            {
                var rutas = rutaService.ObtenerTodas();
                cmbRuta.DisplayMember = "Origen";
                cmbRuta.ValueMember = "IdRuta";
                cmbRuta.DataSource = rutas;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar rutas: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbRuta.SelectedValue == null)
                {
                    MessageBox.Show("Por favor seleccione una ruta.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dtpLlegada.Value.TimeOfDay <= dtpSalida.Value.TimeOfDay)
                {
                    var result = MessageBox.Show(
                        "La hora de llegada es anterior o igual a la hora de salida.\n¿El viaje continúa al día siguiente?",
                        "Confirmar Horario", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.No)
                        return;
                }

                var horario = new Horario
                {
                    IdRuta = Convert.ToInt32(cmbRuta.SelectedValue),
                    HoraSalida = dtpSalida.Value.TimeOfDay,
                    HoraLlegada = dtpLlegada.Value.TimeOfDay
                };

                service.Guardar(horario);
                MessageBox.Show("Horario programado exitosamente en el sistema.",
                    "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarHorarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el horario:\n{ex.Message}",
                    "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvHorarios.SelectedRows.Count > 0)
                {
                    var result = MessageBox.Show(
                        "¿Está seguro de que desea eliminar este horario?\n\nEsta acción no se puede deshacer.",
                        "Confirmar Eliminación",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        int id = Convert.ToInt32(dgvHorarios.SelectedRows[0].Cells["IdHorario"].Value);

                        // Intentar eliminar usando reflexión
                        var metodoEliminar = typeof(HorarioService).GetMethod("Eliminar");
                        if (metodoEliminar != null)
                        {
                            metodoEliminar.Invoke(service, new object[] { id });
                            MessageBox.Show("Horario eliminado exitosamente.",
                                "Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Función de eliminación no disponible en el servicio.",
                                "Función No Disponible", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                        CargarHorarios();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar el horario:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            if (cmbRuta.Items.Count > 0) cmbRuta.SelectedIndex = 0;
            cmbDiaSemana.SelectedIndex = 0;
            dtpSalida.Value = DateTime.Today.AddHours(8);
            dtpLlegada.Value = DateTime.Today.AddHours(10);
            txtFrecuencia.Text = txtFrecuencia.Tag.ToString();
            txtFrecuencia.ForeColor = Color.Gray;
            cmbEstado.SelectedIndex = 0;
            txtDuracion.Clear();
        }

        private void CargarHorarios()
        {
            var horarios = service.ObtenerTodos();
            dgvHorarios.DataSource = horarios;

            if (horarios != null)
            {
                lblContador.Text = $"Total: {horarios.Count} horarios";
            }
        }
    }
}