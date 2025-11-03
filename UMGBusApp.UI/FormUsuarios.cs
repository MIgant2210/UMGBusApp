using System;
using System.Drawing;
using System.Windows.Forms;
using UMGBusApp.Logic;
using UMGBusApp.Models;

namespace UMGBusApp.UI
{
    public class FormUsuarios : Form
    {
        private TextBox txtUsuario, txtClave, txtConfirmarClave, txtNombreCompleto, txtEmail;
        private ComboBox cmbRol, cmbEstado;
        private CheckBox chkMostrarClave;
        private Button btnGuardar, btnEditar, btnEliminar, btnLimpiar, btnVolver;
        private DataGridView dgvUsuarios;
        private UsuarioService service = new UsuarioService();
        private Panel panelForm, panelHeader, panelGrid;
        private Label lblContador;
        private int? idUsuarioSeleccionado = null;
        public event EventHandler VolverAlInicio;

        public FormUsuarios()
        {
            ConfigurarFormulario();
            CrearHeader();
            CrearPanelFormulario();
            CrearDataGridView();
            CargarUsuarios();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Sistema de Gestión de Usuarios - UMG Bus";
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
                    e.Graphics.DrawString("👤", iconFont, Brushes.White, new PointF(8, 5));
                }
            };
            panelHeader.Controls.Add(iconPanel);

            Label lblTitulo = new Label
            {
                Text = "GESTIÓN DE USUARIOS",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(205, 20),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitulo);

            Label lblSubtitulo = new Label
            {
                Text = "Sistema de Administración de Usuarios y Control de Accesos",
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
                BackColor = Color.FromArgb(142, 68, 173)
            };

            Label lblFormTitulo = new Label
            {
                Text = "DATOS DEL USUARIO",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelFormHeader.Controls.Add(lblFormTitulo);
            panelForm.Controls.Add(panelFormHeader);

            int yPos = 85;
            int spacing = 68;

            // Nombre de Usuario
            txtUsuario = CrearCampoTexto("NOMBRE DE USUARIO", yPos, "Ej: juan.perez");
            yPos += spacing;

            // Nombre Completo
            txtNombreCompleto = CrearCampoTexto("NOMBRE COMPLETO", yPos, "Ej: Juan Pérez García");
            yPos += spacing;

            // Email
            txtEmail = CrearCampoTexto("CORREO ELECTRÓNICO", yPos, "Ej: juan@umgbus.com");
            yPos += spacing;

            // Contraseña
            Label lblClave = new Label
            {
                Text = "CONTRASEÑA",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblClave);

            txtClave = new TextBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 251, 252),
                UseSystemPasswordChar = true
            };
            panelForm.Controls.Add(txtClave);
            yPos += spacing;

            // Confirmar Contraseña
            Label lblConfirmarClave = new Label
            {
                Text = "CONFIRMAR CONTRASEÑA",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblConfirmarClave);

            txtConfirmarClave = new TextBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 251, 252),
                UseSystemPasswordChar = true
            };
            panelForm.Controls.Add(txtConfirmarClave);
            yPos += 50;

            // Mostrar contraseña
            chkMostrarClave = new CheckBox
            {
                Text = "Mostrar contraseñas",
                Location = new Point(25, yPos),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(100, 100, 100),
                Cursor = Cursors.Hand
            };
            chkMostrarClave.CheckedChanged += (s, e) =>
            {
                txtClave.UseSystemPasswordChar = !chkMostrarClave.Checked;
                txtConfirmarClave.UseSystemPasswordChar = !chkMostrarClave.Checked;
            };
            panelForm.Controls.Add(chkMostrarClave);
            yPos += 35;

            // Rol
            Label lblRol = new Label
            {
                Text = "ROL DEL USUARIO",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(25, yPos),
                Size = new Size(370, 15)
            };
            panelForm.Controls.Add(lblRol);

            cmbRol = new ComboBox
            {
                Location = new Point(25, yPos + 18),
                Width = 370,
                Height = 35,
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(250, 251, 252)
            };
            cmbRol.Items.AddRange(new[] { "Administrador", "Supervisor", "Operador", "Auditor" });
            cmbRol.SelectedIndex = 2;
            panelForm.Controls.Add(cmbRol);
            yPos += spacing - 10;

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
            cmbEstado.Items.AddRange(new[] { "Activo", "Inactivo", "Bloqueado" });
            cmbEstado.SelectedIndex = 0;
            panelForm.Controls.Add(cmbEstado);
            yPos += 58;

            // Botones
            btnGuardar = new Button
            {
                Text = "GUARDAR",
                Location = new Point(25, yPos),
                Size = new Size(120, 45),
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
                Text = "EDITAR",
                Location = new Point(155, yPos),
                Size = new Size(115, 45),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Click += BtnEditar_Click;
            btnEditar.MouseEnter += (s, e) => { if (btnEditar.Enabled) btnEditar.BackColor = Color.FromArgb(41, 128, 185); };
            btnEditar.MouseLeave += (s, e) => { if (btnEditar.Enabled) btnEditar.BackColor = Color.FromArgb(52, 152, 219); };

            btnLimpiar = new Button
            {
                Text = "LIMPIAR",
                Location = new Point(280, yPos),
                Size = new Size(115, 45),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Click += (s, e) => LimpiarFormulario();
            btnLimpiar.MouseEnter += (s, e) => btnLimpiar.BackColor = Color.FromArgb(127, 140, 141);
            btnLimpiar.MouseLeave += (s, e) => btnLimpiar.BackColor = Color.FromArgb(149, 165, 166);

            panelForm.Controls.Add(btnGuardar);
            panelForm.Controls.Add(btnEditar);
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
                Text = "USUARIOS REGISTRADOS",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblTituloGrid);

            lblContador = new Label
            {
                Text = "Total: 0 usuarios",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 200, 200),
                Location = new Point(540, 22),
                AutoSize = true
            };
            panelGridHeader.Controls.Add(lblContador);

            panelGrid.Controls.Add(panelGridHeader);

            dgvUsuarios = new DataGridView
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

            dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(142, 68, 173);
            dgvUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsuarios.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvUsuarios.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
            dgvUsuarios.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvUsuarios.ColumnHeadersHeight = 45;

            dgvUsuarios.DefaultCellStyle.SelectionBackColor = Color.FromArgb(142, 68, 173);
            dgvUsuarios.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvUsuarios.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvUsuarios.DefaultCellStyle.Padding = new Padding(5);
            dgvUsuarios.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvUsuarios.RowTemplate.Height = 40;

            dgvUsuarios.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            // Evento de selección
            dgvUsuarios.SelectionChanged += DgvUsuarios_SelectionChanged;

            // Botón de eliminar en el grid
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

            panelGrid.Controls.Add(dgvUsuarios);
            this.Controls.Add(panelGrid);
        }

        private void DgvUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count > 0)
            {
                btnEliminar.Enabled = true;
                btnEditar.Enabled = true;

                // Cargar datos para edición
                var row = dgvUsuarios.SelectedRows[0];
                idUsuarioSeleccionado = Convert.ToInt32(row.Cells["IdUsuario"].Value);

                txtUsuario.Text = row.Cells["UsuarioNombre"].Value?.ToString() ?? "";
                txtUsuario.ForeColor = Color.Black;

                // Intentar cargar nombre completo y email si existen
                try
                {
                    if (dgvUsuarios.Columns.Contains("NombreCompleto"))
                        txtNombreCompleto.Text = row.Cells["NombreCompleto"].Value?.ToString() ?? "";
                    if (dgvUsuarios.Columns.Contains("Email"))
                        txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                }
                catch { }

                cmbRol.SelectedItem = row.Cells["Rol"].Value?.ToString() ?? "Operador";

                // Limpiar contraseñas al editar
                txtClave.Clear();
                txtConfirmarClave.Clear();
            }
            else
            {
                btnEliminar.Enabled = false;
                btnEditar.Enabled = false;
                idUsuarioSeleccionado = null;
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(txtUsuario.Text) || txtUsuario.ForeColor == Color.Gray)
                {
                    MessageBox.Show("Por favor ingrese el nombre de usuario.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsuario.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtClave.Text))
                {
                    MessageBox.Show("Por favor ingrese una contraseña.", "Campo Requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtClave.Focus();
                    return;
                }

                if (txtClave.Text != txtConfirmarClave.Text)
                {
                    MessageBox.Show("Las contraseñas no coinciden.", "Error de Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtConfirmarClave.Focus();
                    return;
                }

                if (txtClave.Text.Length < 6)
                {
                    MessageBox.Show("La contraseña debe tener al menos 6 caracteres.", "Contraseña Débil",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtClave.Focus();
                    return;
                }

                var usuario = new Usuario
                {
                    UsuarioNombre = txtUsuario.Text,
                    Clave = txtClave.Text,
                    Rol = cmbRol.SelectedItem?.ToString() ?? "Operador"
                };

                service.Guardar(usuario);
                MessageBox.Show("Usuario registrado exitosamente en el sistema.",
                    "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el usuario:\n{ex.Message}",
                    "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idUsuarioSeleccionado == null)
                {
                    MessageBox.Show("Por favor seleccione un usuario para editar.",
                        "Ningún Usuario Seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Si se ingresó nueva contraseña, validarla
                if (!string.IsNullOrWhiteSpace(txtClave.Text))
                {
                    if (txtClave.Text != txtConfirmarClave.Text)
                    {
                        MessageBox.Show("Las contraseñas no coinciden.", "Error de Validación",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (txtClave.Text.Length < 6)
                    {
                        MessageBox.Show("La contraseña debe tener al menos 6 caracteres.", "Contraseña Débil",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                MessageBox.Show("Funcionalidad de edición pendiente de implementar en el servicio.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al editar el usuario:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsuarios.SelectedRows.Count > 0)
                {
                    var row = dgvUsuarios.SelectedRows[0];
                    string nombreUsuario = row.Cells["UsuarioNombre"].Value?.ToString() ?? "este usuario";

                    var result = MessageBox.Show(
                        $"¿Está seguro de que desea eliminar al usuario '{nombreUsuario}'?\n\n" +
                        "Esta acción no se puede deshacer.",
                        "Confirmar Eliminación",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        int id = Convert.ToInt32(row.Cells["IdUsuario"].Value);
                        service.Eliminar(id);

                        MessageBox.Show("Usuario eliminado exitosamente.",
                            "Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LimpiarFormulario();
                        CargarUsuarios();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar el usuario:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            txtUsuario.Text = txtUsuario.Tag.ToString();
            txtUsuario.ForeColor = Color.Gray;
            txtUsuario.BackColor = Color.FromArgb(250, 251, 252);

            txtNombreCompleto.Text = txtNombreCompleto.Tag.ToString();
            txtNombreCompleto.ForeColor = Color.Gray;
            txtNombreCompleto.BackColor = Color.FromArgb(250, 251, 252);

            txtEmail.Text = txtEmail.Tag.ToString();
            txtEmail.ForeColor = Color.Gray;
            txtEmail.BackColor = Color.FromArgb(250, 251, 252);

            txtClave.Clear();
            txtConfirmarClave.Clear();
            chkMostrarClave.Checked = false;
            cmbRol.SelectedIndex = 2;
            cmbEstado.SelectedIndex = 0;

            idUsuarioSeleccionado = null;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;

            dgvUsuarios.ClearSelection();
        }

        private void CargarUsuarios()
        {
            var usuarios = service.ObtenerTodos();
            dgvUsuarios.DataSource = usuarios;

            if (usuarios != null)
            {
                lblContador.Text = $"Total: {usuarios.Count} usuarios";
            }

            // Ocultar columna de clave si existe
            if (dgvUsuarios.Columns.Contains("Clave"))
            {
                dgvUsuarios.Columns["Clave"].Visible = false;
            }
        }
    }
}