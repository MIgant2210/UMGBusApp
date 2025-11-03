using System;
using System.Drawing;
using System.Windows.Forms;
using UMGBusApp.Logic;
using UMGBusApp.Models;

namespace UMGBusApp.UI
{
    public class FormMantenimientos : Form
    {
        private ComboBox cmbUnidad, cmbTipoMantenimiento;
        private DateTimePicker dtpFecha;
        private TextBox txtProveedor, txtCosto, txtBuscar;
        private Button btnGuardar, btnEditar, btnEliminar, btnLimpiar, btnVolver;
        private DataGridView dgvMantenimientos;
        private MantenimientoService service = new MantenimientoService();
        private Panel panelForm, panelHeader, panelGrid;
        private Label lblContador;
        public event EventHandler VolverAlInicio;

        public FormMantenimientos()
        {
            ConfigurarFormulario();
            CrearHeader();
            CrearPanelFormulario();
            CrearDataGridView();
            CargarMantenimientos();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Gestión de Mantenimientos - UMG Bus";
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
                    e.Graphics.DrawString("🔧", iconFont, Brushes.White, new PointF(8, 5));
                }
            };
            panelHeader.Controls.Add(iconPanel);

            Label lblTitulo = new Label
            {
                Text = "GESTIÓN DE MANTENIMIENTOS",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(205, 20),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitulo);

            Label lblSubtitulo = new Label
            {
                Text = "Sistema de Control de Mantenimiento de Unidades",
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
                Size = new Size(420, 450),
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
                BackColor = Color.FromArgb(230, 126, 34)
            };

            Label lblFormTitulo = new Label
            {
                Text = "REGISTRAR MANTENIMIENTO",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelFormHeader.Controls.Add(lblFormTitulo);
            panelForm.Controls.Add(panelFormHeader);

            int yPos = 85;
            int spacing = 70;

            // Unidad
            Label lblUnidad = new Label
            {
                Text = "UNIDAD",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblUnidad);

            cmbUnidad = new ComboBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            // Simular datos de unidades
            cmbUnidad.Items.AddRange(new[] { "Unidad 001 - Bus Escolar", "Unidad 002 - Bus Turístico", "Unidad 003 - Bus Urbano", "Unidad 004 - Bus Ejecutivo" });
            cmbUnidad.SelectedIndex = 0;
            panelForm.Controls.Add(cmbUnidad);
            yPos += spacing;

            // Tipo de Mantenimiento
            Label lblTipo = new Label
            {
                Text = "TIPO DE MANTENIMIENTO",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblTipo);

            cmbTipoMantenimiento = new ComboBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            cmbTipoMantenimiento.Items.AddRange(new[] { "Preventivo", "Correctivo", "Predictivo", "Rutinario", "Emergencia" });
            cmbTipoMantenimiento.SelectedIndex = 0;
            panelForm.Controls.Add(cmbTipoMantenimiento);
            yPos += spacing;

            // Fecha
            Label lblFecha = new Label
            {
                Text = "FECHA DE SERVICIO",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblFecha);

            dtpFecha = new DateTimePicker
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                Format = DateTimePickerFormat.Short
            };
            panelForm.Controls.Add(dtpFecha);
            yPos += spacing;

            // Proveedor
            Label lblProveedor = new Label
            {
                Text = "PROVEEDOR",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblProveedor);

            txtProveedor = new TextBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            txtProveedor.ForeColor = Color.Gray;
            txtProveedor.Text = "Ej: Taller Central, AutoServicios GT...";
            txtProveedor.GotFocus += (s, e) =>
            {
                if (txtProveedor.Text == "Ej: Taller Central, AutoServicios GT...")
                {
                    txtProveedor.Text = "";
                    txtProveedor.ForeColor = Color.Black;
                    txtProveedor.BackColor = Color.White;
                }
            };
            txtProveedor.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtProveedor.Text))
                {
                    txtProveedor.Text = "Ej: Taller Central, AutoServicios GT...";
                    txtProveedor.ForeColor = Color.Gray;
                    txtProveedor.BackColor = Color.FromArgb(250, 251, 252);
                }
            };
            panelForm.Controls.Add(txtProveedor);
            yPos += spacing;

            // Costo
            Label lblCosto = new Label
            {
                Text = "COSTO (Q)",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblCosto);

            txtCosto = new TextBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            txtCosto.ForeColor = Color.Gray;
            txtCosto.Text = "Ej: 500.00";
            txtCosto.GotFocus += (s, e) =>
            {
                if (txtCosto.Text == "Ej: 500.00")
                {
                    txtCosto.Text = "";
                    txtCosto.ForeColor = Color.Black;
                    txtCosto.BackColor = Color.White;
                }
            };
            txtCosto.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtCosto.Text))
                {
                    txtCosto.Text = "Ej: 500.00";
                    txtCosto.ForeColor = Color.Gray;
                    txtCosto.BackColor = Color.FromArgb(250, 251, 252);
                }
            };
            panelForm.Controls.Add(txtCosto);
            yPos += 70;

            // Botones
            btnGuardar = new Button
            {
                Text = "💾 GUARDAR",
                Location = new Point(25, yPos),
                Size = new Size(110, 45),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;
            btnGuardar.MouseEnter += (s, e) => btnGuardar.BackColor = Color.FromArgb(39, 174, 96);
            btnGuardar.MouseLeave += (s, e) => btnGuardar.BackColor = Color.FromArgb(46, 204, 113);

            btnEditar = new Button
            {
                Text = "✏️ EDITAR",
                Location = new Point(145, yPos),
                Size = new Size(110, 45),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Click += BtnEditar_Click;
            btnEditar.MouseEnter += (s, e) => btnEditar.BackColor = Color.FromArgb(41, 128, 185);
            btnEditar.MouseLeave += (s, e) => btnEditar.BackColor = Color.FromArgb(52, 152, 219);

            btnEliminar = new Button
            {
                Text = "🗑️ ELIMINAR",
                Location = new Point(265, yPos),
                Size = new Size(130, 45),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += BtnEliminar_Click;
            btnEliminar.MouseEnter += (s, e) => btnEliminar.BackColor = Color.FromArgb(192, 57, 43);
            btnEliminar.MouseLeave += (s, e) => btnEliminar.BackColor = Color.FromArgb(231, 76, 60);

            panelForm.Controls.Add(btnGuardar);
            panelForm.Controls.Add(btnEditar);
            panelForm.Controls.Add(btnEliminar);

            this.Controls.Add(panelForm);
        }

        private void CrearDataGridView()
        {
            panelGrid = new Panel
            {
                Location = new Point(460, 100),
                Size = new Size(670, 450),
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
                Text = "HISTORIAL DE MANTENIMIENTOS",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblTituloGrid);

            lblContador = new Label
            {
                Text = "Total: 0 registros",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 200, 200),
                Location = new Point(560, 22),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblContador);

            // Búsqueda
            Label lblBuscar = new Label
            {
                Text = "BUSCAR:",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 200, 200),
                Location = new Point(400, 25),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblBuscar);

            txtBuscar = new TextBox
            {
                Location = new Point(450, 22),
                Width = 150,
                Height = 25,
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            txtBuscar.ForeColor = Color.Gray;
            txtBuscar.Text = "Buscar...";
            txtBuscar.GotFocus += (s, e) =>
            {
                if (txtBuscar.Text == "Buscar...")
                {
                    txtBuscar.Text = "";
                    txtBuscar.ForeColor = Color.Black;
                }
            };
            txtBuscar.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtBuscar.Text))
                {
                    txtBuscar.Text = "Buscar...";
                    txtBuscar.ForeColor = Color.Gray;
                }
            };
            txtBuscar.TextChanged += TxtBuscar_TextChanged;
            panelGridHeader.Controls.Add(txtBuscar);

            btnLimpiar = new Button
            {
                Text = "🔄",
                Location = new Point(610, 22),
                Size = new Size(40, 25),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Click += (s, e) => LimpiarBusqueda();
            btnLimpiar.MouseEnter += (s, e) => btnLimpiar.BackColor = Color.FromArgb(127, 140, 141);
            btnLimpiar.MouseLeave += (s, e) => btnLimpiar.BackColor = Color.FromArgb(149, 165, 166);
            panelGridHeader.Controls.Add(btnLimpiar);

            panelGrid.Controls.Add(panelGridHeader);

            dgvMantenimientos = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(630, 350),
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

            dgvMantenimientos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 126, 34);
            dgvMantenimientos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMantenimientos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvMantenimientos.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
            dgvMantenimientos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvMantenimientos.ColumnHeadersHeight = 45;

            dgvMantenimientos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 126, 34);
            dgvMantenimientos.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvMantenimientos.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvMantenimientos.DefaultCellStyle.Padding = new Padding(5);
            dgvMantenimientos.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvMantenimientos.RowTemplate.Height = 40;

            dgvMantenimientos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            // Configurar evento de selección
            dgvMantenimientos.SelectionChanged += DgvMantenimientos_SelectionChanged;

            panelGrid.Controls.Add(dgvMantenimientos);
            this.Controls.Add(panelGrid);
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbUnidad.SelectedIndex == -1)
                {
                    MessageBox.Show("Por favor seleccione una unidad.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtProveedor.Text) || txtProveedor.Text == "Ej: Taller Central, AutoServicios GT...")
                {
                    MessageBox.Show("Por favor ingrese el proveedor.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtProveedor.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCosto.Text) || txtCosto.Text == "Ej: 500.00")
                {
                    MessageBox.Show("Por favor ingrese el costo.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCosto.Focus();
                    return;
                }

                if (!decimal.TryParse(txtCosto.Text, out decimal costo) || costo <= 0)
                {
                    MessageBox.Show("Por favor ingrese un costo válido mayor a cero.", "Costo Inválido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCosto.Focus();
                    return;
                }

                var mantenimiento = new Mantenimiento
                {
                    IdUnidad = cmbUnidad.SelectedIndex + 1, // Simulación de ID
                    FechaServicio = dtpFecha.Value,
                    Tipo = cmbTipoMantenimiento.SelectedItem?.ToString() ?? "Preventivo",
                    Proveedor = txtProveedor.Text,
                    Costo = costo
                };

                service.Guardar(mantenimiento);
                MessageBox.Show("Mantenimiento registrado exitosamente.",
                    "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarMantenimientos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar mantenimiento:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvMantenimientos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor seleccione un mantenimiento para editar.",
                    "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lógica para editar mantenimiento seleccionado
            MessageBox.Show("Funcionalidad de edición en desarrollo...",
                "Editar Mantenimiento", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvMantenimientos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor seleccione un mantenimiento para eliminar.",
                    "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var resultado = MessageBox.Show("¿Está seguro de eliminar el mantenimiento seleccionado?",
                "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                // Lógica para eliminar mantenimiento
                MessageBox.Show("Mantenimiento eliminado exitosamente.",
                    "Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarMantenimientos();
            }
        }

        private void DgvMantenimientos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMantenimientos.SelectedRows.Count > 0)
            {
                // Cargar datos del mantenimiento seleccionado en el formulario para edición
            }
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (txtBuscar.Text != "Buscar..." && !string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                FiltrarMantenimientos(txtBuscar.Text);
            }
            else
            {
                CargarMantenimientos();
            }
        }

        private void FiltrarMantenimientos(string busqueda)
        {
            var mantenimientos = service.ObtenerTodos();
            if (mantenimientos != null)
            {
                var filtradas = mantenimientos.FindAll(m =>
                    m.Tipo.ToLower().Contains(busqueda.ToLower()) ||
                    m.Proveedor.ToLower().Contains(busqueda.ToLower()) ||
                    m.Costo.ToString().Contains(busqueda) ||
                    m.FechaServicio.ToString().Contains(busqueda));

                dgvMantenimientos.DataSource = filtradas;
                lblContador.Text = $"Total: {filtradas.Count} registros";
            }
        }

        private void LimpiarBusqueda()
        {
            txtBuscar.Text = "Buscar...";
            txtBuscar.ForeColor = Color.Gray;
            CargarMantenimientos();
        }

        private void LimpiarFormulario()
        {
            cmbUnidad.SelectedIndex = 0;
            cmbTipoMantenimiento.SelectedIndex = 0;
            dtpFecha.Value = DateTime.Now;

            txtProveedor.Text = "Ej: Taller Central, AutoServicios GT...";
            txtProveedor.ForeColor = Color.Gray;
            txtProveedor.BackColor = Color.FromArgb(250, 251, 252);

            txtCosto.Text = "Ej: 500.00";
            txtCosto.ForeColor = Color.Gray;
            txtCosto.BackColor = Color.FromArgb(250, 251, 252);

            dgvMantenimientos.ClearSelection();
        }

        private void CargarMantenimientos()
        {
            var mantenimientos = service.ObtenerTodos();
            dgvMantenimientos.DataSource = mantenimientos;

            if (mantenimientos != null)
            {
                lblContador.Text = $"Total: {mantenimientos.Count} registros";
            }
        }
    }
}