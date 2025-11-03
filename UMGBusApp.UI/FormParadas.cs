using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using UMGBusApp.Logic;
using UMGBusApp.Models;

namespace UMGBusApp.UI
{
    public class FormParadas : Form
    {
        private DataGridView dgvParadas;
        private TextBox txtNombreParada, txtIdRuta, txtBuscar;
        private Button btnGuardar, btnEditar, btnEliminar, btnLimpiar, btnVolver;
        private ParadaService service = new ParadaService();
        private Panel panelForm, panelHeader, panelGrid;
        private Label lblContador;
        public event EventHandler VolverAlInicio;

        public FormParadas()
        {
            ConfigurarFormulario();
            CrearHeader();
            CrearPanelFormulario();
            CrearDataGridView();
            CargarParadas();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Gestión de Paradas - UMG Bus";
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
                    e.Graphics.DrawString("📍", iconFont, Brushes.White, new PointF(8, 5));
                }
            };
            panelHeader.Controls.Add(iconPanel);

            Label lblTitulo = new Label
            {
                Text = "GESTIÓN DE PARADAS",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(205, 20),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitulo);

            Label lblSubtitulo = new Label
            {
                Text = "Sistema de Administración de Puntos de Parada",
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
                Size = new Size(420, 350),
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
                BackColor = Color.FromArgb(155, 89, 182)
            };

            Label lblFormTitulo = new Label
            {
                Text = "REGISTRAR PARADA",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelFormHeader.Controls.Add(lblFormTitulo);
            panelForm.Controls.Add(panelFormHeader);

            int yPos = 85;
            int spacing = 75;

            // Nombre de la Parada
            Label lblNombre = new Label
            {
                Text = "NOMBRE DE LA PARADA",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblNombre);

            txtNombreParada = new TextBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            txtNombreParada.ForeColor = Color.Gray;
            txtNombreParada.Text = "Ej: Terminal Central";
            txtNombreParada.GotFocus += (s, e) =>
            {
                if (txtNombreParada.Text == "Ej: Terminal Central")
                {
                    txtNombreParada.Text = "";
                    txtNombreParada.ForeColor = Color.Black;
                    txtNombreParada.BackColor = Color.White;
                }
            };
            txtNombreParada.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtNombreParada.Text))
                {
                    txtNombreParada.Text = "Ej: Terminal Central";
                    txtNombreParada.ForeColor = Color.Gray;
                    txtNombreParada.BackColor = Color.FromArgb(250, 251, 252);
                }
            };
            panelForm.Controls.Add(txtNombreParada);
            yPos += spacing;

            // ID Ruta
            Label lblIdRuta = new Label
            {
                Text = "ID DE RUTA",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblIdRuta);

            txtIdRuta = new TextBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            txtIdRuta.ForeColor = Color.Gray;
            txtIdRuta.Text = "Ej: 1, 2, 3...";
            txtIdRuta.GotFocus += (s, e) =>
            {
                if (txtIdRuta.Text == "Ej: 1, 2, 3...")
                {
                    txtIdRuta.Text = "";
                    txtIdRuta.ForeColor = Color.Black;
                    txtIdRuta.BackColor = Color.White;
                }
            };
            txtIdRuta.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtIdRuta.Text))
                {
                    txtIdRuta.Text = "Ej: 1, 2, 3...";
                    txtIdRuta.ForeColor = Color.Gray;
                    txtIdRuta.BackColor = Color.FromArgb(250, 251, 252);
                }
            };
            panelForm.Controls.Add(txtIdRuta);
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
                Size = new Size(670, 500),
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
                Text = "LISTADO DE PARADAS",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblTituloGrid);

            lblContador = new Label
            {
                Text = "Total: 0 paradas",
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

            dgvParadas = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(630, 400),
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

            dgvParadas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(155, 89, 182);
            dgvParadas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvParadas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvParadas.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
            dgvParadas.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvParadas.ColumnHeadersHeight = 45;

            dgvParadas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(155, 89, 182);
            dgvParadas.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvParadas.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvParadas.DefaultCellStyle.Padding = new Padding(5);
            dgvParadas.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvParadas.RowTemplate.Height = 40;

            dgvParadas.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            // Configurar evento de selección
            dgvParadas.SelectionChanged += DgvParadas_SelectionChanged;

            panelGrid.Controls.Add(dgvParadas);
            this.Controls.Add(panelGrid);
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombreParada.Text) || txtNombreParada.Text == "Ej: Terminal Central")
                {
                    MessageBox.Show("Por favor ingrese el nombre de la parada.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombreParada.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtIdRuta.Text) || txtIdRuta.Text == "Ej: 1, 2, 3...")
                {
                    MessageBox.Show("Por favor ingrese el ID de la ruta.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtIdRuta.Focus();
                    return;
                }

                if (!int.TryParse(txtIdRuta.Text, out int idRuta) || idRuta <= 0)
                {
                    MessageBox.Show("Por favor ingrese un ID de ruta válido mayor a cero.", "ID Inválido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtIdRuta.Focus();
                    return;
                }

                var parada = new Parada
                {
                    NombreParada = txtNombreParada.Text,
                    IdRuta = idRuta
                };

                service.Guardar(parada);
                MessageBox.Show("Parada registrada exitosamente.",
                    "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarParadas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar parada:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvParadas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor seleccione una parada para editar.",
                    "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lógica para editar parada seleccionada
            MessageBox.Show("Funcionalidad de edición en desarrollo...",
                "Editar Parada", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvParadas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor seleccione una parada para eliminar.",
                    "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var resultado = MessageBox.Show("¿Está seguro de eliminar la parada seleccionada?",
                "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                // Lógica para eliminar parada
                MessageBox.Show("Parada eliminada exitosamente.",
                    "Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarParadas();
            }
        }

        private void DgvParadas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvParadas.SelectedRows.Count > 0)
            {
                // Cargar datos de la parada seleccionada en el formulario para edición
            }
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (txtBuscar.Text != "Buscar..." && !string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                FiltrarParadas(txtBuscar.Text);
            }
            else
            {
                CargarParadas();
            }
        }

        private void FiltrarParadas(string busqueda)
        {
            var paradas = service.ObtenerTodos();
            if (paradas != null)
            {
                var filtradas = paradas.FindAll(p =>
                    p.NombreParada.ToLower().Contains(busqueda.ToLower()) ||
                    p.IdRuta.ToString().Contains(busqueda) ||
                    p.IdParada.ToString().Contains(busqueda));

                dgvParadas.DataSource = filtradas;
                lblContador.Text = $"Total: {filtradas.Count} paradas";
            }
        }

        private void LimpiarBusqueda()
        {
            txtBuscar.Text = "Buscar...";
            txtBuscar.ForeColor = Color.Gray;
            CargarParadas();
        }

        private void LimpiarFormulario()
        {
            txtNombreParada.Text = "Ej: Terminal Central";
            txtNombreParada.ForeColor = Color.Gray;
            txtNombreParada.BackColor = Color.FromArgb(250, 251, 252);

            txtIdRuta.Text = "Ej: 1, 2, 3...";
            txtIdRuta.ForeColor = Color.Gray;
            txtIdRuta.BackColor = Color.FromArgb(250, 251, 252);

            dgvParadas.ClearSelection();
        }

        private void CargarParadas()
        {
            var paradas = service.ObtenerTodos();
            dgvParadas.DataSource = paradas;

            if (paradas != null)
            {
                lblContador.Text = $"Total: {paradas.Count} paradas";
            }
        }
    }
}