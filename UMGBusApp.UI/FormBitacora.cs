using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using UMGBusApp.Logic;
using UMGBusApp.Models;

namespace UMGBusApp.UI
{
    public class FormBitacora : Form
    {
        private DataGridView dgvBitacora;
        private DateTimePicker dtpInicio, dtpFin;
        private TextBox txtIdUsuario, txtBuscar;
        private ComboBox cmbTipoAccion;
        private Button btnFiltrar, btnLimpiar, btnExportar, btnVolver;
        private BitacoraService service = new BitacoraService();
        private Panel panelFiltros, panelHeader, panelGrid;
        private Label lblContador;
        public event EventHandler VolverAlInicio;

        public FormBitacora()
        {
            ConfigurarFormulario();
            CrearHeader();
            CrearPanelFiltros();
            CrearDataGridView();
            CargarBitacora();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Sistema de Registro de Bitácora - UMG Bus";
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
                    e.Graphics.DrawString("📋", iconFont, Brushes.White, new PointF(8, 5));
                }
            };
            panelHeader.Controls.Add(iconPanel);

            Label lblTitulo = new Label
            {
                Text = "REGISTRO DE BITÁCORA",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(205, 20),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitulo);

            Label lblSubtitulo = new Label
            {
                Text = "Sistema de Auditoría y Trazabilidad de Operaciones",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 200, 200),
                Location = new Point(205, 47),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblSubtitulo);

            this.Controls.Add(panelHeader);
        }

        private void CrearPanelFiltros()
        {
            panelFiltros = new Panel
            {
                Location = new Point(20, 100),
                Size = new Size(1110, 140),
                BackColor = Color.White
            };

            panelFiltros.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (Pen borderPen = new Pen(Color.FromArgb(220, 225, 230), 2))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, panelFiltros.Width - 1, panelFiltros.Height - 1);
                }
            };

            Panel panelFiltrosHeader = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1110, 50),
                BackColor = Color.FromArgb(52, 152, 219)
            };

            Label lblFiltrosTitulo = new Label
            {
                Text = "FILTROS DE BÚSQUEDA",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 15),
                AutoSize = true
            };
            panelFiltrosHeader.Controls.Add(lblFiltrosTitulo);
            panelFiltros.Controls.Add(panelFiltrosHeader);

            int yPos = 65;
            int xPos = 20;

            // ID Usuario
            Label lblUsuario = new Label
            {
                Text = "ID USUARIO",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(xPos, yPos),
                Size = new Size(120, 15)
            };
            panelFiltros.Controls.Add(lblUsuario);

            txtIdUsuario = new TextBox
            {
                Location = new Point(xPos, yPos + 18),
                Width = 120,
                Height = 35,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            panelFiltros.Controls.Add(txtIdUsuario);
            xPos += 140;

            // Tipo de Acción
            Label lblTipoAccion = new Label
            {
                Text = "TIPO DE ACCIÓN",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(xPos, yPos),
                Size = new Size(150, 15)
            };
            panelFiltros.Controls.Add(lblTipoAccion);

            cmbTipoAccion = new ComboBox
            {
                Location = new Point(xPos, yPos + 18),
                Width = 150,
                Height = 35,
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            cmbTipoAccion.Items.AddRange(new[] { "Todos", "INSERT", "UPDATE", "DELETE", "LOGIN", "LOGOUT" });
            cmbTipoAccion.SelectedIndex = 0;
            panelFiltros.Controls.Add(cmbTipoAccion);
            xPos += 170;

            // Fecha Inicio
            Label lblInicio = new Label
            {
                Text = "FECHA INICIO",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(xPos, yPos),
                Size = new Size(150, 15)
            };
            panelFiltros.Controls.Add(lblInicio);

            dtpInicio = new DateTimePicker
            {
                Location = new Point(xPos, yPos + 18),
                Width = 150,
                Height = 35,
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Short
            };
            dtpInicio.Value = DateTime.Now.AddMonths(-1);
            panelFiltros.Controls.Add(dtpInicio);
            xPos += 170;

            // Fecha Fin
            Label lblFin = new Label
            {
                Text = "FECHA FIN",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(xPos, yPos),
                Size = new Size(150, 15)
            };
            panelFiltros.Controls.Add(lblFin);

            dtpFin = new DateTimePicker
            {
                Location = new Point(xPos, yPos + 18),
                Width = 150,
                Height = 35,
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Short
            };
            panelFiltros.Controls.Add(dtpFin);
            xPos += 170;

            // Búsqueda General
            Label lblBuscar = new Label
            {
                Text = "BÚSQUEDA",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(xPos, yPos),
                Size = new Size(140, 15)
            };
            panelFiltros.Controls.Add(lblBuscar);

            txtBuscar = new TextBox
            {
                Location = new Point(xPos, yPos + 18),
                Width = 140,
                Height = 35,
                Font = new Font("Segoe UI", 10),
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
            panelFiltros.Controls.Add(txtBuscar);
            xPos += 160;

            // Botones
            btnFiltrar = new Button
            {
                Text = "🔍 Filtrar",
                Location = new Point(xPos, yPos + 18),
                Size = new Size(110, 35),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnFiltrar.FlatAppearance.BorderSize = 0;
            btnFiltrar.Click += BtnFiltrar_Click;
            btnFiltrar.MouseEnter += (s, e) => btnFiltrar.BackColor = Color.FromArgb(41, 128, 185);
            btnFiltrar.MouseLeave += (s, e) => btnFiltrar.BackColor = Color.FromArgb(52, 152, 219);
            panelFiltros.Controls.Add(btnFiltrar);
            xPos += 120;

            btnLimpiar = new Button
            {
                Text = "🔄",
                Location = new Point(xPos, yPos + 18),
                Size = new Size(50, 35),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Click += (s, e) => LimpiarFiltros();
            btnLimpiar.MouseEnter += (s, e) => btnLimpiar.BackColor = Color.FromArgb(127, 140, 141);
            btnLimpiar.MouseLeave += (s, e) => btnLimpiar.BackColor = Color.FromArgb(149, 165, 166);
            panelFiltros.Controls.Add(btnLimpiar);

            this.Controls.Add(panelFiltros);
        }

        private void CrearDataGridView()
        {
            panelGrid = new Panel
            {
                Location = new Point(20, 260),
                Size = new Size(1110, 440),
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
                Size = new Size(1110, 60),
                BackColor = Color.FromArgb(52, 73, 94)
            };

            Label lblTituloGrid = new Label
            {
                Text = "HISTORIAL DE ACTIVIDADES",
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
                Location = new Point(880, 22),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblContador);

            btnExportar = new Button
            {
                Text = "📄 Exportar",
                Location = new Point(980, 15),
                Size = new Size(110, 32),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnExportar.FlatAppearance.BorderSize = 0;
            btnExportar.Click += BtnExportar_Click;
            btnExportar.MouseEnter += (s, e) => btnExportar.BackColor = Color.FromArgb(39, 174, 96);
            btnExportar.MouseLeave += (s, e) => btnExportar.BackColor = Color.FromArgb(46, 204, 113);
            panelGridHeader.Controls.Add(btnExportar);

            panelGrid.Controls.Add(panelGridHeader);

            dgvBitacora = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(1070, 340),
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

            dgvBitacora.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219);
            dgvBitacora.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBitacora.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvBitacora.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
            dgvBitacora.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvBitacora.ColumnHeadersHeight = 45;

            dgvBitacora.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgvBitacora.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvBitacora.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvBitacora.DefaultCellStyle.Padding = new Padding(5);
            dgvBitacora.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvBitacora.RowTemplate.Height = 38;

            dgvBitacora.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            panelGrid.Controls.Add(dgvBitacora);
            this.Controls.Add(panelGrid);
        }

        private void BtnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                int.TryParse(txtIdUsuario.Text, out int idUsuario);
                DateTime inicio = dtpInicio.Value.Date;
                DateTime fin = dtpFin.Value.Date.AddDays(1).AddSeconds(-1);

                var registros = service.ObtenerFiltrados(idUsuario, inicio, fin);

                // Filtrar por tipo de acción si no es "Todos"
                if (cmbTipoAccion.SelectedIndex > 0)
                {
                    string tipoAccion = cmbTipoAccion.SelectedItem.ToString();
                    registros = registros.FindAll(r =>
                        r.Accion != null && r.Accion.ToUpper().Contains(tipoAccion));
                }

                // Filtrar por búsqueda general - CORREGIDO: usar solo propiedades existentes
                if (!string.IsNullOrWhiteSpace(txtBuscar.Text) && txtBuscar.Text != "Buscar...")
                {
                    string busqueda = txtBuscar.Text.ToLower();
                    registros = registros.FindAll(r =>
                        (r.Accion != null && r.Accion.ToLower().Contains(busqueda)) ||
                        (r.IdUsuario.ToString().Contains(busqueda)) // Buscar por ID de usuario
                    );
                }

                dgvBitacora.DataSource = registros;
                lblContador.Text = $"Total: {registros.Count} registros";

                if (registros.Count == 0)
                {
                    MessageBox.Show("No se encontraron registros con los filtros aplicados.",
                        "Sin Resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar registros:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFiltros()
        {
            txtIdUsuario.Clear();
            cmbTipoAccion.SelectedIndex = 0;
            dtpInicio.Value = DateTime.Now.AddMonths(-1);
            dtpFin.Value = DateTime.Now;
            txtBuscar.Text = "Buscar...";
            txtBuscar.ForeColor = Color.Gray;
            CargarBitacora();
        }

        private void BtnExportar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBitacora.Rows.Count == 0)
                {
                    MessageBox.Show("No hay registros para exportar.",
                        "Sin Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "Archivo CSV|*.csv|Archivo de Texto|*.txt",
                    Title = "Exportar Bitácora",
                    FileName = $"Bitacora_{DateTime.Now:yyyyMMdd_HHmmss}"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (System.IO.StreamWriter writer = new System.IO.StreamWriter(saveDialog.FileName))
                    {
                        // Escribir encabezados
                        for (int i = 0; i < dgvBitacora.Columns.Count; i++)
                        {
                            writer.Write(dgvBitacora.Columns[i].HeaderText);
                            if (i < dgvBitacora.Columns.Count - 1)
                                writer.Write(",");
                        }
                        writer.WriteLine();

                        // Escribir datos
                        foreach (DataGridViewRow row in dgvBitacora.Rows)
                        {
                            for (int i = 0; i < dgvBitacora.Columns.Count; i++)
                            {
                                writer.Write(row.Cells[i].Value?.ToString() ?? "");
                                if (i < dgvBitacora.Columns.Count - 1)
                                    writer.Write(",");
                            }
                            writer.WriteLine();
                        }
                    }

                    MessageBox.Show("Bitácora exportada exitosamente.",
                        "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al exportar:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarBitacora()
        {
            var registros = service.ObtenerTodos();
            dgvBitacora.DataSource = registros;

            if (registros != null)
            {
                lblContador.Text = $"Total: {registros.Count} registros";
            }
        }
    }
}