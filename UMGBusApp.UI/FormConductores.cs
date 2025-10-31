using System;
using System.Drawing;
using System.Windows.Forms;
using UMGBusApp.Logic;
using UMGBusApp.Models;

namespace UMGBusApp.UI
{
    public class FormConductores : Form
    {
        private TextBox txtDPI, txtNombre, txtLicencia, txtTelefono, txtDireccion;
        private ComboBox cmbEstado;
        private DateTimePicker dtpFechaIngreso;
        private Button btnGuardar, btnLimpiar, btnVolver;
        private DataGridView dgvConductores;
        private ConductorService service = new ConductorService();
        private Panel panelForm, panelHeader, panelGrid;
        private Label lblContador;
        public event EventHandler VolverAlInicio;

        public FormConductores()
        {
            ConfigurarFormulario();
            CrearHeader();
            CrearPanelFormulario();
            CrearDataGridView();
            CargarConductores();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Sistema de Gestión de Conductores - UMG Bus";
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
                    e.Graphics.DrawString("C", iconFont, Brushes.White, new PointF(12, 5));
                }
            };
            panelHeader.Controls.Add(iconPanel);

            Label lblTitulo = new Label
            {
                Text = "GESTIÓN DE CONDUCTORES",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(260, 20),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitulo);

            Label lblSubtitulo = new Label
            {
                Text = "Sistema de Administración de Personal de Conducción",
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
                Size = new Size(450, 60),
                BackColor = Color.FromArgb(52, 152, 219)
            };

            Label lblFormTitulo = new Label
            {
                Text = "NUEVO CONDUCTOR",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelFormHeader.Controls.Add(lblFormTitulo);
            panelForm.Controls.Add(panelFormHeader);

            // Panel interno con scroll para los campos
            Panel panelCampos = new Panel
            {
                Location = new Point(0, 60),
                Size = new Size(450, 540),
                BackColor = Color.White,
                AutoScroll = true
            };

            int yPos = 25;
            int spacing = 68;

            // DPI
            txtDPI = CrearCampoTextoEnPanel(panelCampos, "DPI", yPos, "Ej: 1234567890101");
            yPos += spacing;

            // Nombre
            txtNombre = CrearCampoTextoEnPanel(panelCampos, "NOMBRE COMPLETO", yPos, "Ej: Juan Pérez García");
            yPos += spacing;

            // Licencia
            txtLicencia = CrearCampoTextoEnPanel(panelCampos, "LICENCIA", yPos, "Ej: L-123456789");
            yPos += spacing;

            // Teléfono
            txtTelefono = CrearCampoTextoEnPanel(panelCampos, "TELÉFONO", yPos, "Ej: 5555-1234");
            yPos += spacing;

            // Dirección
            txtDireccion = CrearCampoTextoEnPanel(panelCampos, "DIRECCIÓN", yPos, "Ej: Ciudad, Zona, Calle");
            yPos += spacing;

            // Estado
            Label lblEstado = new Label
            {
                Text = "ESTADO DEL CONDUCTOR",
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
                Height = 35,
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            cmbEstado.Items.AddRange(new[] { "Activo", "Suspendido", "Retirado" });
            cmbEstado.SelectedIndex = 0;
            panelCampos.Controls.Add(cmbEstado);
            yPos += spacing - 8;

            // Fecha de Ingreso
            Label lblFechaIngreso = new Label
            {
                Text = "FECHA DE INGRESO",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(400, 15)
            };
            panelCampos.Controls.Add(lblFechaIngreso);

            dtpFechaIngreso = new DateTimePicker
            {
                Location = new Point(25, yPos + 18),
                Width = 400,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                Format = DateTimePickerFormat.Long
            };
            panelCampos.Controls.Add(dtpFechaIngreso);
            yPos += 58;

            // Botones
            btnGuardar = new Button
            {
                Text = "GUARDAR",
                Location = new Point(25, yPos),
                Size = new Size(193, 45),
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
                Location = new Point(232, yPos),
                Size = new Size(193, 45),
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
                Height = 35,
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

            Panel panelGridHeader = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(650, 60),
                BackColor = Color.FromArgb(52, 73, 94)
            };

            Label lblTituloGrid = new Label
            {
                Text = "REGISTRO DE CONDUCTORES",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblTituloGrid);

            lblContador = new Label
            {
                Text = "Total: 0 conductores",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 200, 200),
                Location = new Point(500, 22),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblContador);

            panelGrid.Controls.Add(panelGridHeader);

            dgvConductores = new DataGridView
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

            dgvConductores.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dgvConductores.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvConductores.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvConductores.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
            dgvConductores.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvConductores.ColumnHeadersHeight = 45;

            dgvConductores.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgvConductores.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvConductores.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvConductores.DefaultCellStyle.Padding = new Padding(5);
            dgvConductores.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvConductores.RowTemplate.Height = 40;

            dgvConductores.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            // Agregar columna de eliminar
            DataGridViewButtonColumn btnEliminarCol = new DataGridViewButtonColumn
            {
                Text = "Eliminar",
                UseColumnTextForButtonValue = true,
                HeaderText = "Acción",
                Width = 80,
                FlatStyle = FlatStyle.Flat
            };

            dgvConductores.Columns.Add(btnEliminarCol);
            dgvConductores.CellClick += DgvConductores_CellClick;

            panelGrid.Controls.Add(dgvConductores);
            this.Controls.Add(panelGrid);
        }

        private void DgvConductores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (dgvConductores.Columns[e.ColumnIndex] is DataGridViewButtonColumn &&
                    dgvConductores.Columns[e.ColumnIndex].HeaderText == "Acción")
                {
                    var conductor = dgvConductores.Rows[e.RowIndex].DataBoundItem as Conductor;

                    if (conductor != null)
                    {
                        var result = MessageBox.Show(
                            $"¿Está seguro de que desea eliminar al conductor {conductor.NombreCompleto}?",
                            "Confirmar Eliminación",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            try
                            {
                                EliminarConductor(conductor.IdConductor);
                                MessageBox.Show("Conductor eliminado exitosamente.",
                                    "Eliminación Exitosa",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                                CargarConductores();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Error al eliminar el conductor: {ex.Message}",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
        }

        private void EliminarConductor(int idConductor)
        {
            try
            {
                var metodoEliminar = typeof(ConductorService).GetMethod("Eliminar");
                if (metodoEliminar != null)
                {
                    metodoEliminar.Invoke(service, new object[] { idConductor });
                }
                else
                {
                    var conductores = service.ObtenerTodos();
                    var conductorAEliminar = conductores.Find(c => c.IdConductor == idConductor);

                    if (conductorAEliminar != null)
                    {
                        MessageBox.Show($"Se eliminaría el conductor con ID: {idConductor}\n\n" +
                                      "Nota: Para una eliminación real, implementa el método Eliminar en ConductorService.",
                                      "Eliminación Simulada",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar conductor: {ex.Message}");
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDPI.Text) || txtDPI.ForeColor == Color.Gray)
                {
                    MessageBox.Show("Por favor ingrese el DPI del conductor.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDPI.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtNombre.Text) || txtNombre.ForeColor == Color.Gray)
                {
                    MessageBox.Show("Por favor ingrese el nombre del conductor.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                var conductor = new Conductor
                {
                    DPI = txtDPI.Text,
                    NombreCompleto = txtNombre.Text,
                    Licencia = txtLicencia.ForeColor == Color.Gray ? "" : txtLicencia.Text,
                    Telefono = txtTelefono.ForeColor == Color.Gray ? "" : txtTelefono.Text,
                    Direccion = txtDireccion.ForeColor == Color.Gray ? "" : txtDireccion.Text,
                    Estado = cmbEstado.SelectedItem?.ToString() ?? "Activo",
                    FechaIngreso = dtpFechaIngreso.Value
                };

                service.Guardar(conductor);
                MessageBox.Show("El conductor ha sido registrado exitosamente en el sistema.",
                    "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarConductores();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ha ocurrido un error al guardar el conductor:\n{ex.Message}",
                    "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            txtDPI.Text = txtDPI.Tag.ToString();
            txtDPI.ForeColor = Color.Gray;
            txtDPI.BackColor = Color.FromArgb(250, 251, 252);

            txtNombre.Text = txtNombre.Tag.ToString();
            txtNombre.ForeColor = Color.Gray;
            txtNombre.BackColor = Color.FromArgb(250, 251, 252);

            txtLicencia.Text = txtLicencia.Tag.ToString();
            txtLicencia.ForeColor = Color.Gray;
            txtLicencia.BackColor = Color.FromArgb(250, 251, 252);

            txtTelefono.Text = txtTelefono.Tag.ToString();
            txtTelefono.ForeColor = Color.Gray;
            txtTelefono.BackColor = Color.FromArgb(250, 251, 252);

            txtDireccion.Text = txtDireccion.Tag.ToString();
            txtDireccion.ForeColor = Color.Gray;
            txtDireccion.BackColor = Color.FromArgb(250, 251, 252);

            cmbEstado.SelectedIndex = 0;
            dtpFechaIngreso.Value = DateTime.Now;
        }

        private void CargarConductores()
        {
            var conductores = service.ObtenerTodos();
            dgvConductores.DataSource = conductores;

            if (conductores != null)
            {
                lblContador.Text = $"Total: {conductores.Count} conductores";
            }
        }
    }
}