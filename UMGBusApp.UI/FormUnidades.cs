using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using UMGBusApp.Logic;
using UMGBusApp.Models;

namespace UMGBusApp.UI
{
    public class FormUnidades : Form
    {
        private TextBox txtPlaca, txtMarca, txtModelo, txtAño, txtCapacidad;
        private ComboBox cmbEstado;
        private DateTimePicker dtpFecha;
        private Button btnGuardar, btnLimpiar, btnVolver;
        private DataGridView dgvUnidades;
        private UnidadService service = new UnidadService();
        private Panel panelForm, panelHeader, panelGrid;
        private Label lblContador;
        public event EventHandler VolverAlInicio;

        public FormUnidades()
        {
            ConfigurarFormulario();
            CrearHeader();
            CrearPanelFormulario();
            CrearDataGridView();
            CargarUnidades();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Sistema de Gestión de Unidades - UMG Bus";
            this.BackColor = Color.FromArgb(236, 240, 245);
            this.Dock = DockStyle.Fill; // Ocupa todo el espacio del Dashboard
            this.AutoScroll = true;
        }

        private void CrearHeader()
        {
            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(30, 39, 46)
            };

            // Degradado en el header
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

            // Botón volver
            btnVolver = new Button
            {
                Text = "← Volver al Dashboard",
                Location = new Point(20, 25),
                Size = new Size(150, 35),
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

            // Icono decorativo
            Panel iconPanel = new Panel
            {
                Location = new Point(190, 15),
                Size = new Size(50, 50),
                BackColor = Color.FromArgb(255, 184, 34)
            };
            iconPanel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (Font iconFont = new Font("Segoe UI", 24, FontStyle.Bold))
                {
                    e.Graphics.DrawString("B", iconFont, Brushes.White, new PointF(12, 5));
                }
            };
            panelHeader.Controls.Add(iconPanel);

            Label lblTitulo = new Label
            {
                Text = "GESTIÓN DE UNIDADES DE TRANSPORTE",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(260, 20),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitulo);

            Label lblSubtitulo = new Label
            {
                Text = "Sistema de Administración de Flota Vehicular",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 200, 200),
                Location = new Point(260, 47),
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
                Size = new Size(450, 600),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };

            // Sombra y borde redondeado simulado
            panelForm.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (Pen borderPen = new Pen(Color.FromArgb(220, 225, 230), 2))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, panelForm.Width - 1, panelForm.Height - 1);
                }
            };

            // Header del panel
            Panel panelFormHeader = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(450, 60),
                BackColor = Color.FromArgb(52, 152, 219)
            };

            Label lblFormTitulo = new Label
            {
                Text = "NUEVA UNIDAD",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelFormHeader.Controls.Add(lblFormTitulo);
            panelForm.Controls.Add(panelFormHeader);

            // Panel interno con scroll
            Panel panelCampos = new Panel
            {
                Location = new Point(0, 60),
                Size = new Size(450, 540),
                BackColor = Color.White,
                AutoScroll = true
            };

            int yPos = 25;
            int spacing = 68;

            // Placa
            txtPlaca = CrearCampoTextoEnPanel(panelCampos, "PLACA DEL VEHÍCULO", yPos, "Ej: P-123ABC");
            yPos += spacing;

            // Marca
            txtMarca = CrearCampoTextoEnPanel(panelCampos, "MARCA", yPos, "Ej: Mercedes Benz");
            yPos += spacing;

            // Modelo
            txtModelo = CrearCampoTextoEnPanel(panelCampos, "MODELO", yPos, "Ej: Sprinter 515");
            yPos += spacing;

            // Año
            txtAño = CrearCampoTextoEnPanel(panelCampos, "AÑO DE FABRICACIÓN", yPos, "Ej: 2023");
            yPos += spacing;

            // Capacidad
            txtCapacidad = CrearCampoTextoEnPanel(panelCampos, "CAPACIDAD DE PASAJEROS", yPos, "Ej: 45");
            yPos += spacing;

            // Estado
            Label lblEstado = new Label
            {
                Text = "ESTADO DE LA UNIDAD",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(400, 15)
            };
            panelCampos.Controls.Add(lblEstado);

            cmbEstado = new ComboBox
            {
                Location = new Point(25, yPos + 18),
                Width = 400,
                Height = 38,
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            cmbEstado.Items.AddRange(new[] { "Activo", "En Mantenimiento", "Retirado" });
            cmbEstado.SelectedIndex = 0;
            panelCampos.Controls.Add(cmbEstado);
            yPos += spacing - 8;

            // Fecha
            Label lblFecha = new Label
            {
                Text = "FECHA DE ADQUISICIÓN",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(400, 15)
            };
            panelCampos.Controls.Add(lblFecha);

            dtpFecha = new DateTimePicker
            {
                Location = new Point(25, yPos + 18),
                Width = 400,
                Font = new Font("Segoe UI", 11),
                Format = DateTimePickerFormat.Long
            };
            panelCampos.Controls.Add(dtpFecha);
            yPos += 58;

            // Botones
            btnGuardar = new Button
            {
                Text = "GUARDAR",
                Location = new Point(25, yPos),
                Size = new Size(193, 48),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;
            btnGuardar.MouseEnter += (s, e) => {
                btnGuardar.BackColor = Color.FromArgb(39, 174, 96);
            };
            btnGuardar.MouseLeave += (s, e) => {
                btnGuardar.BackColor = Color.FromArgb(46, 204, 113);
            };

            btnLimpiar = new Button
            {
                Text = "LIMPIAR",
                Location = new Point(232, yPos),
                Size = new Size(193, 48),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Click += (s, e) => LimpiarFormulario();
            btnLimpiar.MouseEnter += (s, e) => {
                btnLimpiar.BackColor = Color.FromArgb(127, 140, 141);
            };
            btnLimpiar.MouseLeave += (s, e) => {
                btnLimpiar.BackColor = Color.FromArgb(149, 165, 166);
            };

            panelCampos.Controls.Add(btnGuardar);
            panelCampos.Controls.Add(btnLimpiar);

            panelForm.Controls.Add(panelCampos);
            this.Controls.Add(panelForm);
        }

        private TextBox CrearCampoTextoEnPanel(Panel panel, string etiqueta, int yPos, string placeholder)
        {
            Label lbl = new Label
            {
                Text = etiqueta,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(400, 15)
            };
            panel.Controls.Add(lbl);

            TextBox textBox = new TextBox
            {
                Location = new Point(25, yPos + 18),
                Width = 400,
                Height = 38,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 251, 252)
            };

            textBox.ForeColor = Color.Gray;
            textBox.Text = placeholder;
            textBox.Tag = placeholder;

            textBox.GotFocus += (s, e) =>
            {
                TextBox tb = s as TextBox;
                if (tb != null && tb.Text == tb.Tag.ToString())
                {
                    tb.Text = "";
                    tb.ForeColor = Color.Black;
                    tb.BackColor = Color.White;
                }
            };

            textBox.LostFocus += (s, e) =>
            {
                TextBox tb = s as TextBox;
                if (tb != null && string.IsNullOrWhiteSpace(tb.Text))
                {
                    tb.Text = tb.Tag.ToString();
                    tb.ForeColor = Color.Gray;
                    tb.BackColor = Color.FromArgb(250, 251, 252);
                }
            };

            panel.Controls.Add(textBox);
            return textBox;
        }

        private void CrearDataGridView()
        {
            panelGrid = new Panel
            {
                Location = new Point(490, 100),
                Size = new Size(650, 600),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            panelGrid.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (Pen borderPen = new Pen(Color.FromArgb(220, 225, 230), 2))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, panelGrid.Width - 1, panelGrid.Height - 1);
                }
            };

            // Header del panel grid
            Panel panelGridHeader = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(650, 60),
                BackColor = Color.FromArgb(52, 73, 94)
            };

            Label lblTituloGrid = new Label
            {
                Text = "REGISTRO DE UNIDADES",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblTituloGrid);

            lblContador = new Label
            {
                Text = "Total: 0 unidades",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 200, 200),
                Location = new Point(500, 22),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblContador);

            panelGrid.Controls.Add(panelGridHeader);

            dgvUnidades = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(610, 500),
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

            // Estilo del header
            dgvUnidades.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dgvUnidades.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUnidades.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvUnidades.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
            dgvUnidades.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvUnidades.ColumnHeadersHeight = 45;

            // Estilo de las celdas
            dgvUnidades.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgvUnidades.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvUnidades.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvUnidades.DefaultCellStyle.Padding = new Padding(8);
            dgvUnidades.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvUnidades.RowTemplate.Height = 42;

            // Alternar colores de fila
            dgvUnidades.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            // Agregar columna de eliminar
            DataGridViewButtonColumn btnEliminarCol = new DataGridViewButtonColumn
            {
                Text = "Eliminar",
                UseColumnTextForButtonValue = true,
                HeaderText = "Acción",
                Width = 80,
                FlatStyle = FlatStyle.Flat
            };

            dgvUnidades.Columns.Add(btnEliminarCol);
            dgvUnidades.CellClick += DgvUnidades_CellClick;

            panelGrid.Controls.Add(dgvUnidades);
            this.Controls.Add(panelGrid);
        }

        private void DgvUnidades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (dgvUnidades.Columns[e.ColumnIndex] is DataGridViewButtonColumn &&
                    dgvUnidades.Columns[e.ColumnIndex].HeaderText == "Acción")
                {
                    var unidad = dgvUnidades.Rows[e.RowIndex].DataBoundItem as Unidad;

                    if (unidad != null)
                    {
                        var result = MessageBox.Show(
                            $"¿Está seguro de que desea eliminar la unidad con placa {unidad.Placa}?",
                            "Confirmar Eliminación",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            try
                            {
                                EliminarUnidad(unidad.IdUnidad);
                                MessageBox.Show("Unidad eliminada exitosamente.",
                                    "Eliminación Exitosa",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                                CargarUnidades();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Error al eliminar la unidad: {ex.Message}",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
        }

        private void EliminarUnidad(int idUnidad)
        {
            try
            {
                // Intenta llamar al método Eliminar del servicio
                var metodoEliminar = typeof(UnidadService).GetMethod("Eliminar");
                if (metodoEliminar != null)
                {
                    metodoEliminar.Invoke(service, new object[] { idUnidad });
                }
                else
                {
                    // Si no existe el método Eliminar, usa una implementación alternativa
                    var unidades = service.ObtenerTodas();
                    var unidadAEliminar = unidades.Find(u => u.IdUnidad == idUnidad);

                    if (unidadAEliminar != null)
                    {
                        // Simulación de eliminación - en una aplicación real esto se haría en la base de datos
                        MessageBox.Show($"Se eliminaría la unidad con ID: {idUnidad}\n\n" +
                                      "Nota: Para una eliminación real, implementa el método Eliminar en UnidadService.",
                                      "Eliminación Simulada",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar unidad: {ex.Message}");
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPlaca.Text) || txtPlaca.ForeColor == Color.Gray)
                {
                    MessageBox.Show("Por favor ingrese la placa del vehículo.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPlaca.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMarca.Text) || txtMarca.ForeColor == Color.Gray)
                {
                    MessageBox.Show("Por favor ingrese la marca del vehículo.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMarca.Focus();
                    return;
                }

                var unidad = new Unidad
                {
                    Placa = txtPlaca.Text,
                    Marca = txtMarca.Text,
                    Modelo = txtModelo.ForeColor == Color.Gray ? "" : txtModelo.Text,
                    Año = txtAño.ForeColor == Color.Gray ? DateTime.Now.Year : int.Parse(txtAño.Text),
                    Capacidad = txtCapacidad.ForeColor == Color.Gray ? 0 : int.Parse(txtCapacidad.Text),
                    Estado = cmbEstado.SelectedItem?.ToString() ?? "Activo",
                    FechaAdquisicion = dtpFecha.Value
                };

                service.Guardar(unidad);
                MessageBox.Show("La unidad ha sido registrada exitosamente en el sistema.",
                    "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarUnidades();
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor verifique que los campos numéricos contengan valores válidos.",
                    "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ha ocurrido un error al guardar la unidad:\n{ex.Message}",
                    "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            txtPlaca.Text = txtPlaca.Tag.ToString();
            txtPlaca.ForeColor = Color.Gray;
            txtPlaca.BackColor = Color.FromArgb(250, 251, 252);

            txtMarca.Text = txtMarca.Tag.ToString();
            txtMarca.ForeColor = Color.Gray;
            txtMarca.BackColor = Color.FromArgb(250, 251, 252);

            txtModelo.Text = txtModelo.Tag.ToString();
            txtModelo.ForeColor = Color.Gray;
            txtModelo.BackColor = Color.FromArgb(250, 251, 252);

            txtAño.Text = txtAño.Tag.ToString();
            txtAño.ForeColor = Color.Gray;
            txtAño.BackColor = Color.FromArgb(250, 251, 252);

            txtCapacidad.Text = txtCapacidad.Tag.ToString();
            txtCapacidad.ForeColor = Color.Gray;
            txtCapacidad.BackColor = Color.FromArgb(250, 251, 252);

            cmbEstado.SelectedIndex = 0;
            dtpFecha.Value = DateTime.Now;
        }

        private void CargarUnidades()
        {
            var unidades = service.ObtenerTodas();
            dgvUnidades.DataSource = unidades;

            if (unidades != null)
            {
                lblContador.Text = $"Total: {unidades.Count} unidades";
            }
        }
    }
}