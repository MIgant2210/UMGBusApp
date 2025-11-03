using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using UMGBusApp.Logic;
using UMGBusApp.Models;

// Alias para evitar ambigüedades
using PdfFont = iTextSharp.text.Font;
using PdfRectangle = iTextSharp.text.Rectangle;
using Drawing = System.Drawing;

namespace UMGBusApp.UI
{
    public class FormBoletos : Form
    {
        private ComboBox cmbViaje, cmbEstado, cmbTipoPasajero;
        private TextBox txtPasajero, txtTarifa, txtAsiento, txtDPI;
        private DateTimePicker dtpFechaHora;
        private Button btnGuardar, btnPDF, btnLimpiar, btnVolver;
        private DataGridView dgvBoletos;
        private BoletoService service = new BoletoService();
        private ViajeService viajeService = new ViajeService();
        private TarifaService tarifaService = new TarifaService();
        private Panel panelForm, panelHeader, panelGrid;
        private Label lblContador;
        public event EventHandler VolverAlInicio;

        public FormBoletos()
        {
            ConfigurarFormulario();
            CrearHeader();
            CrearPanelFormulario();
            CrearDataGridView();
            CargarCombos();
            CargarBoletos();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Sistema de Gestión de Boletos - UMG Bus";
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
                Font = new Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold),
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
                using (Drawing.Font iconFont = new Drawing.Font("Segoe UI", 24, Drawing.FontStyle.Bold))
                {
                    e.Graphics.DrawString("T", iconFont, Brushes.White, new PointF(12, 5));
                }
            };
            panelHeader.Controls.Add(iconPanel);

            Label lblTitulo = new Label
            {
                Text = "GESTIÓN DE BOLETOS",
                Font = new Drawing.Font("Segoe UI", 18, Drawing.FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(205, 20),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitulo);

            Label lblSubtitulo = new Label
            {
                Text = "Sistema de Emisión y Control de Boletos",
                Font = new Drawing.Font("Segoe UI", 9),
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
                BackColor = Color.FromArgb(230, 126, 34)
            };

            Label lblFormTitulo = new Label
            {
                Text = "EMITIR BOLETO",
                Font = new Drawing.Font("Segoe UI", 13, Drawing.FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelFormHeader.Controls.Add(lblFormTitulo);
            panelForm.Controls.Add(panelFormHeader);

            int yPos = 85;
            int spacing = 68;

            // Viaje
            Label lblViaje = new Label
            {
                Text = "VIAJE",
                Font = new Drawing.Font("Segoe UI", 8, Drawing.FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblViaje);

            cmbViaje = new ComboBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Drawing.Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            panelForm.Controls.Add(cmbViaje);
            yPos += spacing + 10;

            // Tipo de Pasajero
            Label lblTipoPasajero = new Label
            {
                Text = "TIPO DE PASAJERO",
                Font = new Drawing.Font("Segoe UI", 8, Drawing.FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblTipoPasajero);

            cmbTipoPasajero = new ComboBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Drawing.Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            panelForm.Controls.Add(cmbTipoPasajero);
            yPos += spacing;

            // Nombre del Pasajero
            txtPasajero = CrearCampoTexto("NOMBRE DEL PASAJERO", yPos, "Ej: Juan Pérez García");
            yPos += spacing;

            // DPI del Pasajero
            txtDPI = CrearCampoTexto("DPI DEL PASAJERO", yPos, "Ej: 1234567890101");
            yPos += spacing;

            // Número de Asiento
            txtAsiento = CrearCampoTexto("NÚMERO DE ASIENTO", yPos, "Ej: A-15");
            yPos += spacing;

            // Fecha y Hora
            Label lblFechaHora = new Label
            {
                Text = "FECHA Y HORA DE EMISIÓN",
                Font = new Drawing.Font("Segoe UI", 8, Drawing.FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblFechaHora);

            dtpFechaHora = new DateTimePicker
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Drawing.Font("Segoe UI", 11),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy hh:mm tt"
            };
            panelForm.Controls.Add(dtpFechaHora);
            yPos += spacing;

            // Tarifa
            txtTarifa = CrearCampoTexto("TARIFA (Q)", yPos, "Ej: 25.00");
            yPos += spacing - 10;

            // Estado
            Label lblEstado = new Label
            {
                Text = "ESTADO DEL BOLETO",
                Font = new Drawing.Font("Segoe UI", 8, Drawing.FontStyle.Bold),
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
                Font = new Drawing.Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            cmbEstado.Items.AddRange(new[] { "Emitido", "Cancelado", "Usado" });
            cmbEstado.SelectedIndex = 0;
            panelForm.Controls.Add(cmbEstado);
            yPos += 58;

            // Botones
            btnGuardar = new Button
            {
                Text = "GUARDAR",
                Location = new Point(25, yPos),
                Size = new Size(110, 45),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                Font = new Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;
            btnGuardar.MouseEnter += (s, e) => btnGuardar.BackColor = Color.FromArgb(39, 174, 96);
            btnGuardar.MouseLeave += (s, e) => btnGuardar.BackColor = Color.FromArgb(46, 204, 113);

            btnPDF = new Button
            {
                Text = "PDF",
                Location = new Point(145, yPos),
                Size = new Size(110, 45),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                Font = new Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnPDF.FlatAppearance.BorderSize = 0;
            btnPDF.Click += BtnPDF_Click;
            btnPDF.MouseEnter += (s, e) => btnPDF.BackColor = Color.FromArgb(192, 57, 43);
            btnPDF.MouseLeave += (s, e) => btnPDF.BackColor = Color.FromArgb(231, 76, 60);

            btnLimpiar = new Button
            {
                Text = "LIMPIAR",
                Location = new Point(265, yPos),
                Size = new Size(130, 45),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                Font = new Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Click += (s, e) => LimpiarFormulario();
            btnLimpiar.MouseEnter += (s, e) => btnLimpiar.BackColor = Color.FromArgb(127, 140, 141);
            btnLimpiar.MouseLeave += (s, e) => btnLimpiar.BackColor = Color.FromArgb(149, 165, 166);

            panelForm.Controls.Add(btnGuardar);
            panelForm.Controls.Add(btnPDF);
            panelForm.Controls.Add(btnLimpiar);

            this.Controls.Add(panelForm);
        }

        private TextBox CrearCampoTexto(string etiqueta, int yPos, string placeholder)
        {
            Label lbl = new Label
            {
                Text = etiqueta,
                Font = new Drawing.Font("Segoe UI", 8, Drawing.FontStyle.Bold),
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
                Font = new Drawing.Font("Segoe UI", 11),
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
                Text = "REGISTRO DE BOLETOS",
                Font = new Drawing.Font("Segoe UI", 13, Drawing.FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblTituloGrid);

            lblContador = new Label
            {
                Text = "Total: 0 boletos",
                Font = new Drawing.Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 200, 200),
                Location = new Point(560, 22),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblContador);

            panelGrid.Controls.Add(panelGridHeader);

            dgvBoletos = new DataGridView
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

            dgvBoletos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 126, 34);
            dgvBoletos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBoletos.ColumnHeadersDefaultCellStyle.Font = new Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold);
            dgvBoletos.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
            dgvBoletos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvBoletos.ColumnHeadersHeight = 45;

            dgvBoletos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 126, 34);
            dgvBoletos.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvBoletos.DefaultCellStyle.Font = new Drawing.Font("Segoe UI", 9);
            dgvBoletos.DefaultCellStyle.Padding = new Padding(5);
            dgvBoletos.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvBoletos.RowTemplate.Height = 40;

            dgvBoletos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            panelGrid.Controls.Add(dgvBoletos);
            this.Controls.Add(panelGrid);
        }

        private void CargarCombos()
        {
            try
            {
                // Cargar viajes
                var viajes = viajeService.ObtenerTodos();
                cmbViaje.DisplayMember = "IdViaje";
                cmbViaje.ValueMember = "IdViaje";
                cmbViaje.DataSource = viajes;

                // Cargar tipos de pasajero
                var tarifas = tarifaService.ObtenerTodos();
                cmbTipoPasajero.DataSource = tarifas;
                cmbTipoPasajero.DisplayMember = "TipoPasajero";
                cmbTipoPasajero.ValueMember = "Precio";

                // Evento para actualizar tarifa
                cmbTipoPasajero.SelectedIndexChanged += (s, e) =>
                {
                    if (cmbTipoPasajero.SelectedValue != null)
                    {
                        txtTarifa.Text = cmbTipoPasajero.SelectedValue.ToString();
                        txtTarifa.ForeColor = Color.Black;
                        txtTarifa.BackColor = Color.White;
                    }
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbViaje.SelectedValue == null)
                {
                    MessageBox.Show("Por favor seleccione un viaje.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPasajero.Text) || txtPasajero.ForeColor == Color.Gray)
                {
                    MessageBox.Show("Por favor ingrese el nombre del pasajero.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPasajero.Focus();
                    return;
                }

                var boleto = new Boleto
                {
                    IdViaje = Convert.ToInt32(cmbViaje.SelectedValue),
                    NombrePasajero = txtPasajero.Text,
                    FechaHora = dtpFechaHora.Value,
                    TarifaAplicada = decimal.TryParse(txtTarifa.Text, out decimal tarifa) ? tarifa : 0,
                    Estado = cmbEstado.SelectedItem?.ToString() ?? "Emitido"
                };

                service.Guardar(boleto);
                MessageBox.Show("El boleto ha sido emitido exitosamente.",
                    "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarBoletos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ha ocurrido un error al guardar el boleto:\n{ex.Message}",
                    "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPDF_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPasajero.Text) || txtPasajero.ForeColor == Color.Gray)
                {
                    MessageBox.Show("Por favor complete los datos del boleto antes de generar el PDF.",
                        "Datos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var boleto = new Boleto
                {
                    IdViaje = cmbViaje.SelectedValue != null ? Convert.ToInt32(cmbViaje.SelectedValue) : 0,
                    NombrePasajero = txtPasajero.Text,
                    FechaHora = dtpFechaHora.Value,
                    TarifaAplicada = decimal.TryParse(txtTarifa.Text, out decimal tarifa) ? tarifa : 0,
                    Estado = cmbEstado.SelectedItem?.ToString() ?? "Emitido"
                };

                string dpi = txtDPI.ForeColor != Color.Gray ? txtDPI.Text : "N/A";
                string asiento = txtAsiento.ForeColor != Color.Gray ? txtAsiento.Text : "N/A";

                GenerarPDF(boleto, dpi, asiento);
                MessageBox.Show("PDF generado exitosamente.\n\nArchivo: boleto_" + boleto.NombrePasajero.Replace(" ", "_") + ".pdf",
                    "PDF Generado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar PDF:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerarPDF(Boleto boleto, string dpi, string asiento)
        {
            string fileName = $"boleto_{boleto.NombrePasajero.Replace(" ", "_")}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            Document doc = new Document(PageSize.A5);

            try
            {
                PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(fileName, FileMode.Create));
                doc.Open();

                // Colores
                BaseColor colorPrimario = new BaseColor(30, 39, 46);
                BaseColor colorAccento = new BaseColor(255, 184, 34);
                BaseColor colorTexto = new BaseColor(52, 73, 94);

                // Fuentes - Usando el alias PdfFont
                PdfFont fuenteTitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 24, colorPrimario);
                PdfFont fuenteSubtitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16, colorAccento);
                PdfFont fuenteLabel = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, colorTexto);
                PdfFont fuenteValor = FontFactory.GetFont(FontFactory.HELVETICA, 11, BaseColor.BLACK);
                PdfFont fuentePequena = FontFactory.GetFont(FontFactory.HELVETICA, 9, BaseColor.GRAY);

                // Header
                Paragraph header = new Paragraph("UMG BUS", fuenteTitulo);
                header.Alignment = Element.ALIGN_CENTER;
                header.SpacingAfter = 5f;
                doc.Add(header);

                Paragraph subtitulo = new Paragraph("BOLETO DE VIAJE", fuenteSubtitulo);
                subtitulo.Alignment = Element.ALIGN_CENTER;
                subtitulo.SpacingAfter = 20f;
                doc.Add(subtitulo);

                // Línea separadora
                PdfPTable lineaTop = new PdfPTable(1);
                lineaTop.WidthPercentage = 100;
                PdfPCell cellLinea = new PdfPCell();
                cellLinea.Border = PdfRectangle.BOTTOM_BORDER;
                cellLinea.BorderColorBottom = colorAccento;
                cellLinea.BorderWidthBottom = 2f;
                cellLinea.FixedHeight = 10f;
                lineaTop.AddCell(cellLinea);
                lineaTop.SpacingAfter = 15f;
                doc.Add(lineaTop);

                // Información del Boleto
                PdfPTable tabla = new PdfPTable(2);
                tabla.WidthPercentage = 100;
                tabla.SetWidths(new float[] { 40f, 60f });
                tabla.SpacingAfter = 15f;

                AgregarFilaTabla(tabla, "PASAJERO:", boleto.NombrePasajero, fuenteLabel, fuenteValor);
                AgregarFilaTabla(tabla, "DPI:", dpi, fuenteLabel, fuenteValor);
                AgregarFilaTabla(tabla, "ASIENTO:", asiento, fuenteLabel, fuenteValor);
                AgregarFilaTabla(tabla, "VIAJE N°:", boleto.IdViaje.ToString(), fuenteLabel, fuenteValor);
                AgregarFilaTabla(tabla, "FECHA:", boleto.FechaHora.ToString("dd/MM/yyyy"), fuenteLabel, fuenteValor);
                AgregarFilaTabla(tabla, "HORA:", boleto.FechaHora.ToString("hh:mm tt"), fuenteLabel, fuenteValor);
                AgregarFilaTabla(tabla, "TARIFA:", $"Q {boleto.TarifaAplicada:F2}", fuenteLabel, fuenteValor);
                AgregarFilaTabla(tabla, "ESTADO:", boleto.Estado, fuenteLabel, fuenteValor);

                doc.Add(tabla);

                // Línea separadora
                PdfPTable lineaBottom = new PdfPTable(1);
                lineaBottom.WidthPercentage = 100;
                PdfPCell cellLineaBottom = new PdfPCell();
                cellLineaBottom.Border = PdfRectangle.TOP_BORDER;
                cellLineaBottom.BorderColorTop = colorAccento;
                cellLineaBottom.BorderWidthTop = 2f;
                cellLineaBottom.FixedHeight = 10f;
                lineaBottom.AddCell(cellLineaBottom);
                lineaBottom.SpacingAfter = 10f;
                doc.Add(lineaBottom);

                // Código de boleto
                Paragraph codigoBoleto = new Paragraph($"Código: BOL-{DateTime.Now:yyyyMMddHHmmss}", fuentePequena);
                codigoBoleto.Alignment = Element.ALIGN_CENTER;
                codigoBoleto.SpacingAfter = 5f;
                doc.Add(codigoBoleto);

                // Footer
                Paragraph footer = new Paragraph("Gracias por viajar con nosotros", fuentePequena);
                footer.Alignment = Element.ALIGN_CENTER;
                footer.SpacingAfter = 3f;
                doc.Add(footer);

                Paragraph contacto = new Paragraph("www.umgbus.com | Tel: 2222-2222", fuentePequena);
                contacto.Alignment = Element.ALIGN_CENTER;
                doc.Add(contacto);

                doc.Close();
            }
            catch (Exception ex)
            {
                if (doc.IsOpen())
                    doc.Close();
                throw new Exception($"Error al crear el PDF: {ex.Message}");
            }
        }

        private void AgregarFilaTabla(PdfPTable tabla, string label, string valor,
            PdfFont fuenteLabel, PdfFont fuenteValor)
        {
            PdfPCell cellLabel = new PdfPCell(new Phrase(label, fuenteLabel));
            cellLabel.Border = PdfRectangle.NO_BORDER;
            cellLabel.PaddingBottom = 8f;
            cellLabel.PaddingTop = 8f;
            tabla.AddCell(cellLabel);

            PdfPCell cellValor = new PdfPCell(new Phrase(valor, fuenteValor));
            cellValor.Border = PdfRectangle.NO_BORDER;
            cellValor.PaddingBottom = 8f;
            cellValor.PaddingTop = 8f;
            tabla.AddCell(cellValor);
        }

        private void LimpiarFormulario()
        {
            if (cmbViaje.Items.Count > 0) cmbViaje.SelectedIndex = 0;
            if (cmbTipoPasajero.Items.Count > 0) cmbTipoPasajero.SelectedIndex = 0;

            txtPasajero.Text = txtPasajero.Tag.ToString();
            txtPasajero.ForeColor = Color.Gray;
            txtPasajero.BackColor = Color.FromArgb(250, 251, 252);

            txtDPI.Text = txtDPI.Tag.ToString();
            txtDPI.ForeColor = Color.Gray;
            txtDPI.BackColor = Color.FromArgb(250, 251, 252);

            txtAsiento.Text = txtAsiento.Tag.ToString();
            txtAsiento.ForeColor = Color.Gray;
            txtAsiento.BackColor = Color.FromArgb(250, 251, 252);

            txtTarifa.Text = txtTarifa.Tag.ToString();
            txtTarifa.ForeColor = Color.Gray;
            txtTarifa.BackColor = Color.FromArgb(250, 251, 252);

            dtpFechaHora.Value = DateTime.Now;
            cmbEstado.SelectedIndex = 0;
        }

        private void CargarBoletos()
        {
            var boletos = service.ObtenerTodos();
            dgvBoletos.DataSource = boletos;

            if (boletos != null)
            {
                lblContador.Text = $"Total: {boletos.Count} boletos";
            }
        }
    }
}