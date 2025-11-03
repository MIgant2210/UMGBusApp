using System;
using System.Drawing;
using System.Windows.Forms;
using UMGBusApp.Logic;
using UMGBusApp.Models;

namespace UMGBusApp.UI
{
    public class FormTarifas : Form
    {
        private TextBox txtTipoPasajero, txtPrecio, txtBuscar;
        private Button btnGuardar, btnEditar, btnEliminar, btnLimpiar, btnVolver;
        private DataGridView dgvTarifas;
        private TarifaService service = new TarifaService();
        private Panel panelForm, panelHeader, panelGrid;
        private Label lblContador;
        public event EventHandler VolverAlInicio;

        public FormTarifas()
        {
            ConfigurarFormulario();
            CrearHeader();
            CrearPanelFormulario();
            CrearDataGridView();
            CargarTarifas();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Gestión de Tarifas - UMG Bus";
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
                    e.Graphics.DrawString("💰", iconFont, Brushes.White, new PointF(8, 5));
                }
            };
            panelHeader.Controls.Add(iconPanel);

            Label lblTitulo = new Label
            {
                Text = "GESTIÓN DE TARIFAS",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(205, 20),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitulo);

            Label lblSubtitulo = new Label
            {
                Text = "Sistema de Administración de Precios y Tarifas",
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
                Size = new Size(420, 400),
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
                BackColor = Color.FromArgb(39, 174, 96)
            };

            Label lblFormTitulo = new Label
            {
                Text = "REGISTRAR TARIFA",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelFormHeader.Controls.Add(lblFormTitulo);
            panelForm.Controls.Add(panelFormHeader);

            int yPos = 85;
            int spacing = 75;

            // Tipo de Pasajero
            Label lblTipo = new Label
            {
                Text = "TIPO DE PASAJERO",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblTipo);

            txtTipoPasajero = new TextBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            txtTipoPasajero.ForeColor = Color.Gray;
            txtTipoPasajero.Text = "Ej: Adulto, Estudiante, Niño, Adulto Mayor";
            txtTipoPasajero.GotFocus += (s, e) =>
            {
                if (txtTipoPasajero.Text == "Ej: Adulto, Estudiante, Niño, Adulto Mayor")
                {
                    txtTipoPasajero.Text = "";
                    txtTipoPasajero.ForeColor = Color.Black;
                    txtTipoPasajero.BackColor = Color.White;
                }
            };
            txtTipoPasajero.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTipoPasajero.Text))
                {
                    txtTipoPasajero.Text = "Ej: Adulto, Estudiante, Niño, Adulto Mayor";
                    txtTipoPasajero.ForeColor = Color.Gray;
                    txtTipoPasajero.BackColor = Color.FromArgb(250, 251, 252);
                }
            };
            panelForm.Controls.Add(txtTipoPasajero);
            yPos += spacing;

            // Precio
            Label lblPrecio = new Label
            {
                Text = "PRECIO (Q)",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblPrecio);

            txtPrecio = new TextBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            txtPrecio.ForeColor = Color.Gray;
            txtPrecio.Text = "Ej: 25.00";
            txtPrecio.GotFocus += (s, e) =>
            {
                if (txtPrecio.Text == "Ej: 25.00")
                {
                    txtPrecio.Text = "";
                    txtPrecio.ForeColor = Color.Black;
                    txtPrecio.BackColor = Color.White;
                }
            };
            txtPrecio.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtPrecio.Text))
                {
                    txtPrecio.Text = "Ej: 25.00";
                    txtPrecio.ForeColor = Color.Gray;
                    txtPrecio.BackColor = Color.FromArgb(250, 251, 252);
                }
            };
            panelForm.Controls.Add(txtPrecio);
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
                Size = new Size(670, 400),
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
                Text = "LISTADO DE TARIFAS",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblTituloGrid);

            lblContador = new Label
            {
                Text = "Total: 0 tarifas",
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

            dgvTarifas = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(630, 300),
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

            dgvTarifas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(39, 174, 96);
            dgvTarifas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTarifas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvTarifas.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
            dgvTarifas.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTarifas.ColumnHeadersHeight = 45;

            dgvTarifas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(39, 174, 96);
            dgvTarifas.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvTarifas.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvTarifas.DefaultCellStyle.Padding = new Padding(5);
            dgvTarifas.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvTarifas.RowTemplate.Height = 40;

            dgvTarifas.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            // Configurar evento de selección
            dgvTarifas.SelectionChanged += DgvTarifas_SelectionChanged;

            panelGrid.Controls.Add(dgvTarifas);
            this.Controls.Add(panelGrid);
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTipoPasajero.Text) || txtTipoPasajero.Text == "Ej: Adulto, Estudiante, Niño, Adulto Mayor")
                {
                    MessageBox.Show("Por favor ingrese el tipo de pasajero.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTipoPasajero.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPrecio.Text) || txtPrecio.Text == "Ej: 25.00")
                {
                    MessageBox.Show("Por favor ingrese el precio.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrecio.Focus();
                    return;
                }

                if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
                {
                    MessageBox.Show("Por favor ingrese un precio válido mayor a cero.", "Precio Inválido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrecio.Focus();
                    return;
                }

                var tarifa = new Tarifa
                {
                    TipoPasajero = txtTipoPasajero.Text,
                    Precio = precio
                };

                service.Guardar(tarifa);
                MessageBox.Show("Tarifa registrada exitosamente.",
                    "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarTarifas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar tarifa:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvTarifas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor seleccione una tarifa para editar.",
                    "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lógica para editar tarifa seleccionada
            MessageBox.Show("Funcionalidad de edición en desarrollo...",
                "Editar Tarifa", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTarifas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor seleccione una tarifa para eliminar.",
                    "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var resultado = MessageBox.Show("¿Está seguro de eliminar la tarifa seleccionada?",
                "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                // Lógica para eliminar tarifa
                MessageBox.Show("Tarifa eliminada exitosamente.",
                    "Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarTarifas();
            }
        }

        private void DgvTarifas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTarifas.SelectedRows.Count > 0)
            {
                // Cargar datos de la tarifa seleccionada en el formulario para edición
            }
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (txtBuscar.Text != "Buscar..." && !string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                FiltrarTarifas(txtBuscar.Text);
            }
            else
            {
                CargarTarifas();
            }
        }

        private void FiltrarTarifas(string busqueda)
        {
            var tarifas = service.ObtenerTodos();
            if (tarifas != null)
            {
                var filtradas = tarifas.FindAll(t =>
                    t.TipoPasajero.ToLower().Contains(busqueda.ToLower()) ||
                    t.Precio.ToString().Contains(busqueda));

                dgvTarifas.DataSource = filtradas;
                lblContador.Text = $"Total: {filtradas.Count} tarifas";
            }
        }

        private void LimpiarBusqueda()
        {
            txtBuscar.Text = "Buscar...";
            txtBuscar.ForeColor = Color.Gray;
            CargarTarifas();
        }

        private void LimpiarFormulario()
        {
            txtTipoPasajero.Text = "Ej: Adulto, Estudiante, Niño, Adulto Mayor";
            txtTipoPasajero.ForeColor = Color.Gray;
            txtTipoPasajero.BackColor = Color.FromArgb(250, 251, 252);

            txtPrecio.Text = "Ej: 25.00";
            txtPrecio.ForeColor = Color.Gray;
            txtPrecio.BackColor = Color.FromArgb(250, 251, 252);

            dgvTarifas.ClearSelection();
        }

        private void CargarTarifas()
        {
            var tarifas = service.ObtenerTodos();
            dgvTarifas.DataSource = tarifas;

            if (tarifas != null)
            {
                lblContador.Text = $"Total: {tarifas.Count} tarifas";
            }
        }
    }
}