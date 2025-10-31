using System;
using System.Drawing;
using System.Windows.Forms;
using UMGBusApp.Logic;
using UMGBusApp.Models;

namespace UMGBusApp.UI
{
    public class FormLogin : Form
    {
        private TextBox txtUsuario, txtClave;
        private Button btnLogin;
        private CheckBox chkMostrarClave;
        private Panel panelIzquierdo, panelDerecho;
        private UsuarioService service = new UsuarioService();

        public FormLogin()
        {
            ConfigurarFormulario();
            CrearPanelIzquierdo();
            CrearPanelDerecho();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "UMG Bus - Inicio de Sesión";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;

            // Botón de cerrar personalizado
            Button btnCerrar = new Button
            {
                Text = "✕",
                Size = new Size(40, 40),
                Location = new Point(960, 0),
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(100, 100, 100),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 16),
                Cursor = Cursors.Hand
            };
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Click += (s, e) => Application.Exit();
            btnCerrar.MouseEnter += (s, e) => {
                btnCerrar.BackColor = Color.FromArgb(231, 76, 60);
                btnCerrar.ForeColor = Color.White;
            };
            btnCerrar.MouseLeave += (s, e) => {
                btnCerrar.BackColor = Color.Transparent;
                btnCerrar.ForeColor = Color.FromArgb(100, 100, 100);
            };
            this.Controls.Add(btnCerrar);
        }

        private void CrearPanelIzquierdo()
        {
            panelIzquierdo = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(500, 600),
                BackColor = Color.FromArgb(30, 39, 46)
            };

            // Degradado
            panelIzquierdo.Paint += (s, e) =>
            {
                System.Drawing.Drawing2D.LinearGradientBrush brush =
                    new System.Drawing.Drawing2D.LinearGradientBrush(
                        panelIzquierdo.ClientRectangle,
                        Color.FromArgb(30, 39, 46),
                        Color.FromArgb(52, 73, 94),
                        45f);
                e.Graphics.FillRectangle(brush, panelIzquierdo.ClientRectangle);
            };

            // Logo circular
            Panel panelLogo = new Panel
            {
                Location = new Point(175, 120),
                Size = new Size(150, 150),
                BackColor = Color.FromArgb(255, 184, 34)
            };
            panelLogo.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillEllipse(new SolidBrush(Color.FromArgb(255, 184, 34)),
                    0, 0, panelLogo.Width, panelLogo.Height);

                using (Font logoFont = new Font("Segoe UI", 48, FontStyle.Bold))
                {
                    StringFormat sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    e.Graphics.DrawString("B", logoFont, Brushes.White,
                        new RectangleF(0, 0, panelLogo.Width, panelLogo.Height), sf);
                }
            };
            panelIzquierdo.Controls.Add(panelLogo);

            // Título
            Label lblTitulo = new Label
            {
                Text = "UMG BUS",
                Font = new Font("Segoe UI", 32, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(50, 290),
                Size = new Size(400, 50),
                TextAlign = ContentAlignment.MiddleCenter
            };
            panelIzquierdo.Controls.Add(lblTitulo);

            // Subtítulo
            Label lblSubtitulo = new Label
            {
                Text = "Sistema de Gestión de Transporte",
                Font = new Font("Segoe UI", 13),
                ForeColor = Color.FromArgb(189, 195, 199),
                Location = new Point(50, 345),
                Size = new Size(400, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };
            panelIzquierdo.Controls.Add(lblSubtitulo);

            // Línea decorativa
            Panel lineaDecorativa = new Panel
            {
                Location = new Point(150, 390),
                Size = new Size(200, 3),
                BackColor = Color.FromArgb(255, 184, 34)
            };
            panelIzquierdo.Controls.Add(lineaDecorativa);

            // Texto informativo
            Label lblInfo = new Label
            {
                Text = "Administre su flota de vehículos\nde manera eficiente y segura",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(149, 165, 166),
                Location = new Point(50, 420),
                Size = new Size(400, 60),
                TextAlign = ContentAlignment.MiddleCenter
            };
            panelIzquierdo.Controls.Add(lblInfo);

            this.Controls.Add(panelIzquierdo);
        }

        private void CrearPanelDerecho()
        {
            panelDerecho = new Panel
            {
                Location = new Point(500, 0),
                Size = new Size(500, 600),
                BackColor = Color.White
            };

            // Título del formulario
            Label lblBienvenida = new Label
            {
                Text = "Bienvenido",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(80, 120),
                AutoSize = true
            };
            panelDerecho.Controls.Add(lblBienvenida);

            Label lblInstruccion = new Label
            {
                Text = "Ingrese sus credenciales para continuar",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(149, 165, 166),
                Location = new Point(80, 165),
                AutoSize = true
            };
            panelDerecho.Controls.Add(lblInstruccion);

            // Campo Usuario
            Label lblUsuario = new Label
            {
                Text = "USUARIO",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(80, 230),
                Size = new Size(340, 20)
            };
            panelDerecho.Controls.Add(lblUsuario);

            Panel panelUsuario = new Panel
            {
                Location = new Point(80, 255),
                Size = new Size(340, 50),
                BackColor = Color.FromArgb(245, 247, 250),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label iconoUsuario = new Label
            {
                Text = "👤",
                Font = new Font("Segoe UI", 18),
                Location = new Point(10, 8),
                Size = new Size(35, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };
            panelUsuario.Controls.Add(iconoUsuario);

            txtUsuario = new TextBox
            {
                Location = new Point(50, 10),
                Size = new Size(280, 30),
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(245, 247, 250)
            };
            txtUsuario.GotFocus += (s, e) => panelUsuario.BackColor = Color.White;
            txtUsuario.LostFocus += (s, e) => panelUsuario.BackColor = Color.FromArgb(245, 247, 250);
            panelUsuario.Controls.Add(txtUsuario);
            panelDerecho.Controls.Add(panelUsuario);

            // Campo Contraseña
            Label lblClave = new Label
            {
                Text = "CONTRASEÑA",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(80, 325),
                Size = new Size(340, 20)
            };
            panelDerecho.Controls.Add(lblClave);

            Panel panelClave = new Panel
            {
                Location = new Point(80, 350),
                Size = new Size(340, 50),
                BackColor = Color.FromArgb(245, 247, 250),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label iconoClave = new Label
            {
                Text = "🔒",
                Font = new Font("Segoe UI", 18),
                Location = new Point(10, 8),
                Size = new Size(35, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };
            panelClave.Controls.Add(iconoClave);

            txtClave = new TextBox
            {
                Location = new Point(50, 10),
                Size = new Size(280, 30),
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(245, 247, 250),
                UseSystemPasswordChar = true
            };
            txtClave.GotFocus += (s, e) => panelClave.BackColor = Color.White;
            txtClave.LostFocus += (s, e) => panelClave.BackColor = Color.FromArgb(245, 247, 250);
            txtClave.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    BtnLogin_Click(btnLogin, EventArgs.Empty);
                }
            };
            panelClave.Controls.Add(txtClave);
            panelDerecho.Controls.Add(panelClave);

            // Checkbox mostrar contraseña
            chkMostrarClave = new CheckBox
            {
                Text = "Mostrar contraseña",
                Location = new Point(80, 410),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(100, 100, 100),
                Cursor = Cursors.Hand
            };
            chkMostrarClave.CheckedChanged += (s, e) =>
            {
                txtClave.UseSystemPasswordChar = !chkMostrarClave.Checked;
            };
            panelDerecho.Controls.Add(chkMostrarClave);

            // Botón de login
            btnLogin = new Button
            {
                Text = "INICIAR SESIÓN",
                Location = new Point(80, 460),
                Size = new Size(340, 55),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(41, 128, 185);
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = Color.FromArgb(52, 152, 219);
            panelDerecho.Controls.Add(btnLogin);

            // Versión
            Label lblVersion = new Label
            {
                Text = "Versión 1.0.0 © 2025",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(189, 195, 199),
                Location = new Point(80, 540),
                AutoSize = true
            };
            panelDerecho.Controls.Add(lblVersion);

            this.Controls.Add(panelDerecho);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Por favor ingrese su nombre de usuario.",
                    "Campo Requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("Por favor ingrese su contraseña.",
                    "Campo Requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtClave.Focus();
                return;
            }

            // Deshabilitar botón durante la autenticación
            btnLogin.Enabled = false;
            btnLogin.Text = "Verificando...";

            try
            {
                var usuario = service.Login(txtUsuario.Text, txtClave.Text);
                if (usuario != null)
                {
                    // Mostrar diálogo de bienvenida personalizado
                    FormBienvenida bienvenida = new FormBienvenida(usuario.UsuarioNombre, usuario.Rol);
                    bienvenida.ShowDialog();

                    this.Hide();
                    FormDashboard dashboard = new FormDashboard(usuario.UsuarioNombre, usuario.Rol);
                    dashboard.FormClosed += (s, args) => this.Close();
                    dashboard.Show();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.\n\nPor favor verifique sus credenciales e intente nuevamente.",
                        "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtClave.Clear();
                    txtUsuario.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ha ocurrido un error al iniciar sesión:\n{ex.Message}",
                    "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "INICIAR SESIÓN";
            }
        }
    }
}