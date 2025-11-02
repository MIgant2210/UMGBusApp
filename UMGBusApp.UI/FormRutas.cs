using System;
using System.Drawing;
using System.Windows.Forms;
using UMGBusApp.Logic;
using UMGBusApp.Models;

namespace UMGBusApp.UI
{
    public class FormRutas : Form
    {
        private TextBox txtOrigen, txtDestino, txtTiempo, txtDistancia, txtTarifa;
        private ComboBox cmbEstado;
        private Button btnGuardar, btnLimpiar, btnVolver;
        private DataGridView dgvRutas;
        private RutaService service = new RutaService();
        private Panel panelForm, panelHeader, panelGrid;
        private Label lblContador;
        public event EventHandler VolverAlInicio;

        public FormRutas()
        {
            ConfigurarFormulario();
            CrearHeader();
            CrearPanelFormulario();
            CrearDataGridView();
            CargarRutas();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Sistema de Gestión de Rutas - UMG Bus";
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

            // Botón volver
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

            // Icono decorativo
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
                    e.Graphics.DrawString("R", iconFont, Brushes.White, new PointF(12, 5));
                }
            };
            panelHeader.Controls.Add(iconPanel);

            Label lblTitulo = new Label
            {
                Text = "GESTIÓN DE RUTAS",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(205, 20),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitulo);

            Label lblSubtitulo = new Label
            {
                Text = "Sistema de Administración de Rutas y Trayectos",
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
                BackColor = Color.FromArgb(241, 196, 15)
            };

            Label lblFormTitulo = new Label
            {
                Text = "NUEVA RUTA",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelFormHeader.Controls.Add(lblFormTitulo);
            panelForm.Controls.Add(panelFormHeader);

            int yPos = 85;
            int spacing = 68;

            // Origen
            txtOrigen = CrearCampoTexto("ORIGEN", yPos, "Ej: Ciudad de Guatemala");
            yPos += spacing;

            // Destino
            txtDestino = CrearCampoTexto("DESTINO", yPos, "Ej: Antigua Guatemala");
            yPos += spacing;

            // Distancia
            txtDistancia = CrearCampoTexto("DISTANCIA (KM)", yPos, "Ej: 45");
            yPos += spacing;

            // Tiempo Estimado
            txtTiempo = CrearCampoTexto("TIEMPO ESTIMADO", yPos, "Ej: 1:30 horas");
            yPos += spacing;

            // Tarifa
            txtTarifa = CrearCampoTexto("TARIFA (Q)", yPos, "Ej: 25.00");
            yPos += spacing;

            // Estado
            Label lblEstado = new Label
            {
                Text = "ESTADO DE LA RUTA",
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
            cmbEstado.Items.AddRange(new[] { "Activa", "Suspendida", "En Mantenimiento" });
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

        private TextBox CrearCampoTexto(string etiqueta, int yPos, string placeholder)
        {
            Label lbl = new Label
            {
                Text = etiqueta,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lbl);

            TextBox textBox = new TextBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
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

            panelForm.Controls.Add(textBox);
            return textBox;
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
                Text = "REGISTRO DE RUTAS",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblTituloGrid);

            lblContador = new Label
            {
                Text = "Total: 0 rutas",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 200, 200),
                Location = new Point(570, 22),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblContador);

            panelGrid.Controls.Add(panelGridHeader);

            dgvRutas = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(630, 500),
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

            dgvRutas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 196, 15);
            dgvRutas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRutas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvRutas.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
            dgvRutas.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvRutas.ColumnHeadersHeight = 45;

            dgvRutas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 196, 15);
            dgvRutas.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvRutas.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvRutas.DefaultCellStyle.Padding = new Padding(5);
            dgvRutas.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvRutas.RowTemplate.Height = 40;

            dgvRutas.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            panelGrid.Controls.Add(dgvRutas);
            this.Controls.Add(panelGrid);
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtOrigen.Text) || txtOrigen.ForeColor == Color.Gray)
                {
                    MessageBox.Show("Por favor ingrese el origen de la ruta.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtOrigen.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDestino.Text) || txtDestino.ForeColor == Color.Gray)
                {
                    MessageBox.Show("Por favor ingrese el destino de la ruta.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDestino.Focus();
                    return;
                }

                var ruta = new Ruta
                {
                    Origen = txtOrigen.Text,
                    Destino = txtDestino.Text,
                    TiempoEstimado = txtTiempo.ForeColor == Color.Gray ? "" : txtTiempo.Text
                };

                // Intentar agregar campos adicionales si existen en el modelo
                try
                {
                    var distanciaProperty = typeof(Ruta).GetProperty("Distancia");
                    if (distanciaProperty != null && txtDistancia.ForeColor != Color.Gray)
                    {
                        if (double.TryParse(txtDistancia.Text, out double distancia))
                        {
                            distanciaProperty.SetValue(ruta, distancia);
                        }
                    }

                    var tarifaProperty = typeof(Ruta).GetProperty("Tarifa");
                    if (tarifaProperty != null && txtTarifa.ForeColor != Color.Gray)
                    {
                        if (decimal.TryParse(txtTarifa.Text, out decimal tarifa))
                        {
                            tarifaProperty.SetValue(ruta, tarifa);
                        }
                    }

                    var estadoProperty = typeof(Ruta).GetProperty("Estado");
                    if (estadoProperty != null)
                    {
                        estadoProperty.SetValue(ruta, cmbEstado.SelectedItem?.ToString() ?? "Activa");
                    }
                }
                catch
                {
                    // Si no existen las propiedades, continuar sin ellas
                }

                service.Guardar(ruta);
                MessageBox.Show("La ruta ha sido registrada exitosamente en el sistema.",
                    "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarRutas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ha ocurrido un error al guardar la ruta:\n{ex.Message}",
                    "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            txtOrigen.Text = txtOrigen.Tag.ToString();
            txtOrigen.ForeColor = Color.Gray;
            txtOrigen.BackColor = Color.FromArgb(250, 251, 252);

            txtDestino.Text = txtDestino.Tag.ToString();
            txtDestino.ForeColor = Color.Gray;
            txtDestino.BackColor = Color.FromArgb(250, 251, 252);

            txtDistancia.Text = txtDistancia.Tag.ToString();
            txtDistancia.ForeColor = Color.Gray;
            txtDistancia.BackColor = Color.FromArgb(250, 251, 252);

            txtTiempo.Text = txtTiempo.Tag.ToString();
            txtTiempo.ForeColor = Color.Gray;
            txtTiempo.BackColor = Color.FromArgb(250, 251, 252);

            txtTarifa.Text = txtTarifa.Tag.ToString();
            txtTarifa.ForeColor = Color.Gray;
            txtTarifa.BackColor = Color.FromArgb(250, 251, 252);

            cmbEstado.SelectedIndex = 0;
        }

        private void CargarRutas()
        {
            var rutas = service.ObtenerTodas();
            dgvRutas.DataSource = rutas;

            if (rutas != null)
            {
                lblContador.Text = $"Total: {rutas.Count} rutas";
            }
        }
    }
}