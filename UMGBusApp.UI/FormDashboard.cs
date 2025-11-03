using System;
using System.Drawing;
using System.Windows.Forms;
using UMGBusApp.UI;

namespace UMGBusApp.UI
{
    public class FormDashboard : Form
    {
        private Panel panelHeader, panelSidebar, panelContenido;
        private Button btnUnidades, btnConductores, btnRutas, btnViajes, btnBoletos, btnUsuarios,
                      btnMantenimientos, btnBitacora, btnHorarios, btnParadas, btnTarifas,
                      btnReportes, btnConfiguracion, btnCerrarSesion, btnInicio;
        private Label lblBienvenida, lblFechaHora;
        private Timer timerReloj;
        private string nombreUsuario;
        private string rolUsuario;
        private Button botonActivo;

        public FormDashboard(string nombre, string rol)
        {
            nombreUsuario = nombre;
            rolUsuario = rol;
            ConfigurarFormulario();
            CrearHeader();
            CrearSidebar();
            CrearPanelContenido();
            IniciarReloj();
            MostrarInicio();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "UMG Bus - Panel de Control";
            this.Size = new Size(1400, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(236, 240, 245);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MinimumSize = new Size(1200, 700);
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
                        0f);
                e.Graphics.FillRectangle(brush, panelHeader.ClientRectangle);
            };

            // Logo
            Panel panelLogo = new Panel
            {
                Location = new Point(20, 15),
                Size = new Size(50, 50),
                BackColor = Color.FromArgb(255, 184, 34)
            };
            panelLogo.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (Font logoFont = new Font("Segoe UI", 24, FontStyle.Bold))
                {
                    StringFormat sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    e.Graphics.DrawString("B", logoFont, Brushes.White,
                        new RectangleF(0, 0, 50, 50), sf);
                }
            };
            panelHeader.Controls.Add(panelLogo);

            // Título
            Label lblTitulo = new Label
            {
                Text = "UMG BUS",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(85, 15),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitulo);

            Label lblSubtitulo = new Label
            {
                Text = "Sistema de Gestión de Transporte",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(189, 195, 199),
                Location = new Point(85, 42),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblSubtitulo);

            // Reloj y fecha
            lblFechaHora = new Label
            {
                Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.White,
                Location = new Point(1150, 25),
                Size = new Size(220, 30),
                TextAlign = ContentAlignment.MiddleRight
            };
            panelHeader.Controls.Add(lblFechaHora);

            this.Controls.Add(panelHeader);
        }

        private void CrearSidebar()
        {
            panelSidebar = new Panel
            {
                Location = new Point(0, 80),
                Size = new Size(250, 720),
                BackColor = Color.FromArgb(44, 62, 80)
            };

            // Bienvenida
            lblBienvenida = new Label
            {
                Text = $"Bienvenido, {nombreUsuario}",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 20),
                Size = new Size(220, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelSidebar.Controls.Add(lblBienvenida);

            // Línea separadora
            Panel lineaSeparadora = new Panel
            {
                Location = new Point(15, 60),
                Size = new Size(220, 2),
                BackColor = Color.FromArgb(255, 184, 34)
            };
            panelSidebar.Controls.Add(lineaSeparadora);

            // Título del menú
            Label lblMenu = new Label
            {
                Text = "MENÚ PRINCIPAL",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(149, 165, 166),
                Location = new Point(15, 80),
                AutoSize = true
            };
            panelSidebar.Controls.Add(lblMenu);

            int yPos = 110;

            // Botón Inicio
            btnInicio = CrearBotonMenu("Inicio", "🏠", yPos);
            btnInicio.Click += (s, e) =>
            {
                CambiarBotonActivo(btnInicio);
                MostrarInicio();
            };
            yPos += 60;

            // Botón Unidades
            btnUnidades = CrearBotonMenu("Gestión de Unidades", "🚌", yPos);
            btnUnidades.Click += (s, e) =>
            {
                CambiarBotonActivo(btnUnidades);
                CargarModuloUnidades();
            };
            yPos += 60;

            // Botón Conductores
            btnConductores = CrearBotonMenu("Gestión de Conductores", "👨‍✈️", yPos);
            btnConductores.Click += (s, e) =>
            {
                CambiarBotonActivo(btnConductores);
                CargarModuloConductores();
            };
            yPos += 60;

            // Botón Rutas
            btnRutas = CrearBotonMenu("Gestión de Rutas", "🗺️", yPos);
            btnRutas.Click += (s, e) =>
            {
                CambiarBotonActivo(btnRutas);
                CargarModuloRutas();
            };
            yPos += 60;

            // Botón Viajes
            btnViajes = CrearBotonMenu("Gestión de Viajes", "🚍", yPos);
            btnViajes.Click += (s, e) =>
            {
                CambiarBotonActivo(btnViajes);
                CargarModuloViajes();
            };
            yPos += 60;

            // Botón Boletos
            btnBoletos = CrearBotonMenu("Gestión de Boletos", "🎫", yPos);
            btnBoletos.Click += (s, e) =>
            {
                CambiarBotonActivo(btnBoletos);
                CargarModuloBoletos();
            };
            yPos += 60;

            // Botón Usuarios
            btnUsuarios = CrearBotonMenu("Gestión de Usuarios", "👤", yPos);
            btnUsuarios.Click += (s, e) =>
            {
                CambiarBotonActivo(btnUsuarios);
                CargarModuloUsuarios();
            };
            yPos += 60;

            // Botón Mantenimientos
            btnMantenimientos = CrearBotonMenu("Mantenimientos", "🔧", yPos);
            btnMantenimientos.Click += (s, e) =>
            {
                CambiarBotonActivo(btnMantenimientos);
                CargarModuloMantenimientos();
            };
            yPos += 60;

            // Botón Bitácora
            btnBitacora = CrearBotonMenu("Bitácora", "📋", yPos);
            btnBitacora.Click += (s, e) =>
            {
                CambiarBotonActivo(btnBitacora);
                CargarModuloBitacora();
            };
            yPos += 60;

            // Botón Horarios
            btnHorarios = CrearBotonMenu("Horarios", "⏰", yPos);
            btnHorarios.Click += (s, e) =>
            {
                CambiarBotonActivo(btnHorarios);
                CargarModuloHorarios();
            };
            yPos += 60;

            // Botón Paradas
            btnParadas = CrearBotonMenu("Paradas", "📍", yPos);
            btnParadas.Click += (s, e) =>
            {
                CambiarBotonActivo(btnParadas);
                CargarModuloParadas();
            };
            yPos += 60;

            // Botón Tarifas
            btnTarifas = CrearBotonMenu("Tarifas", "💰", yPos);
            btnTarifas.Click += (s, e) =>
            {
                CambiarBotonActivo(btnTarifas);
                CargarModuloTarifas();
            };
            yPos += 60;

            // Botón Reportes
            btnReportes = CrearBotonMenu("Reportes y Estadísticas", "📊", yPos);
            btnReportes.Click += (s, e) =>
            {
                MessageBox.Show("Módulo de Reportes en desarrollo", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            yPos += 60;

            // Botón Configuración
            btnConfiguracion = CrearBotonMenu("Configuración", "⚙️", yPos);
            btnConfiguracion.Click += (s, e) =>
            {
                MessageBox.Show("Módulo de Configuración en desarrollo", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            // Botón Cerrar Sesión (al final)
            btnCerrarSesion = new Button
            {
                Text = "   Cerrar Sesión",
                Location = new Point(15, 660),
                Size = new Size(220, 50),
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft
            };
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.Click += (s, e) =>
            {
                DialogResult result = MessageBox.Show("¿Está seguro que desea cerrar sesión?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    Application.Restart();
                }
            };
            btnCerrarSesion.MouseEnter += (s, e) => btnCerrarSesion.BackColor = Color.FromArgb(231, 76, 60);
            btnCerrarSesion.MouseLeave += (s, e) => btnCerrarSesion.BackColor = Color.FromArgb(192, 57, 43);
            panelSidebar.Controls.Add(btnCerrarSesion);

            this.Controls.Add(panelSidebar);
        }

        private void CambiarBotonActivo(Button boton)
        {
            if (botonActivo != null)
            {
                botonActivo.BackColor = Color.FromArgb(52, 73, 94);
            }

            botonActivo = boton;
            botonActivo.BackColor = Color.FromArgb(52, 152, 219);
        }

        private Button CrearBotonMenu(string texto, string icono, int yPos)
        {
            Button btn = new Button
            {
                Text = $" {icono}  {texto}",
                Location = new Point(15, yPos),
                Size = new Size(220, 50),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) =>
            {
                if (btn != botonActivo)
                {
                    btn.BackColor = Color.FromArgb(41, 128, 185);
                }
            };
            btn.MouseLeave += (s, e) =>
            {
                if (btn != botonActivo)
                {
                    btn.BackColor = Color.FromArgb(52, 73, 94);
                }
            };
            panelSidebar.Controls.Add(btn);
            return btn;
        }

        private void CrearPanelContenido()
        {
            panelContenido = new Panel
            {
                Location = new Point(250, 80),
                Size = new Size(1150, 720),
                BackColor = Color.FromArgb(236, 240, 245),
                AutoScroll = true
            };

            this.Controls.Add(panelContenido);
        }

        private void MostrarInicio()
        {
            panelContenido.Controls.Clear();

            // Título de bienvenida
            Label lblTituloBienvenida = new Label
            {
                Text = "Panel de Control",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(30, 30),
                AutoSize = true
            };
            panelContenido.Controls.Add(lblTituloBienvenida);

            Label lblDescripcion = new Label
            {
                Text = $"Bienvenido al sistema de gestión de transporte UMG Bus, {nombreUsuario}",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(30, 70),
                AutoSize = true
            };
            panelContenido.Controls.Add(lblDescripcion);

            // Cards de resumen
            int xPos = 30;
            int yPos = 130;

            CrearCardEstadistica("Unidades Activas", "24", "🚌", Color.FromArgb(52, 152, 219), xPos, yPos);
            xPos += 280;

            CrearCardEstadistica("Conductores", "18", "👨‍✈️", Color.FromArgb(46, 204, 113), xPos, yPos);
            xPos += 280;

            CrearCardEstadistica("Rutas Activas", "12", "🗺️", Color.FromArgb(241, 196, 15), xPos, yPos);
            xPos += 280;

            CrearCardEstadistica("En Mantenimiento", "3", "🔧", Color.FromArgb(230, 126, 34), xPos, yPos);

            // Panel de accesos rápidos
            yPos = 280;
            Label lblAccesos = new Label
            {
                Text = "Accesos Rápidos",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(30, yPos),
                AutoSize = true
            };
            panelContenido.Controls.Add(lblAccesos);

            yPos += 50;
            xPos = 30;

            CrearBotonAccesoRapido("Nueva Unidad", "Registrar una nueva unidad de transporte",
                Color.FromArgb(52, 152, 219), xPos, yPos, (s, e) => {
                    CambiarBotonActivo(btnUnidades);
                    CargarModuloUnidades();
                });
            xPos += 360;

            CrearBotonAccesoRapido("Nuevo Conductor", "Registrar un nuevo conductor",
                Color.FromArgb(46, 204, 113), xPos, yPos, (s, e) => {
                    CambiarBotonActivo(btnConductores);
                    CargarModuloConductores();
                });
            xPos += 360;

            CrearBotonAccesoRapido("Ver Reportes", "Consultar estadísticas y reportes",
                Color.FromArgb(155, 89, 182), xPos, yPos, (s, e) =>
                    MessageBox.Show("Módulo en desarrollo", "Información"));

            // Información del sistema
            yPos += 170;
            Panel panelInfo = new Panel
            {
                Location = new Point(30, yPos),
                Size = new Size(1090, 200),
                BackColor = Color.White
            };

            panelInfo.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(Color.FromArgb(220, 225, 230), 1),
                    0, 0, panelInfo.Width - 1, panelInfo.Height - 1);
            };

            Label lblInfoTitulo = new Label
            {
                Text = "Información del Sistema",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(20, 15),
                AutoSize = true
            };
            panelInfo.Controls.Add(lblInfoTitulo);

            Label lblInfoContenido = new Label
            {
                Text = "Sistema de Gestión de Transporte UMG Bus\n\n" +
                       "Versión: 1.0.0\n" +
                       "Última actualización: " + DateTime.Now.ToString("dd/MM/yyyy") + "\n" +
                       "Estado del sistema: Operativo\n" +
                       $"Usuario actual: {nombreUsuario} ({rolUsuario})\n\n" +
                       "Para soporte técnico contacte al administrador del sistema.",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(20, 50),
                Size = new Size(1050, 130)
            };
            panelInfo.Controls.Add(lblInfoContenido);

            panelContenido.Controls.Add(panelInfo);
        }

        private void CrearCardEstadistica(string titulo, string valor, string icono, Color color, int x, int y)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(250, 120),
                BackColor = Color.White
            };

            card.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(Color.FromArgb(220, 225, 230), 1),
                    0, 0, card.Width - 1, card.Height - 1);
            };

            // Barra de color superior
            Panel barraColor = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(250, 5),
                BackColor = color
            };
            card.Controls.Add(barraColor);

            // Icono
            Label lblIcono = new Label
            {
                Text = icono,
                Font = new Font("Segoe UI", 32),
                Location = new Point(20, 25),
                Size = new Size(60, 60),
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(lblIcono);

            // Valor
            Label lblValor = new Label
            {
                Text = valor,
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(90, 20),
                Size = new Size(140, 40),
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.Add(lblValor);

            // Título
            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(90, 65),
                Size = new Size(140, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.Add(lblTitulo);

            panelContenido.Controls.Add(card);
        }

        private void CrearBotonAccesoRapido(string titulo, string descripcion, Color color, int x, int y, EventHandler clickHandler)
        {
            Panel panel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(330, 140),
                BackColor = color,
                Cursor = Cursors.Hand
            };

            panel.Click += clickHandler;
            panel.MouseEnter += (s, e) =>
            {
                panel.BackColor = ControlPaint.Dark(color, 0.1f);
            };
            panel.MouseLeave += (s, e) =>
            {
                panel.BackColor = color;
            };

            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 20),
                Size = new Size(290, 40),
                Cursor = Cursors.Hand
            };
            lblTitulo.Click += clickHandler;
            panel.Controls.Add(lblTitulo);

            Label lblDescripcion = new Label
            {
                Text = descripcion,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(240, 240, 240),
                Location = new Point(20, 65),
                Size = new Size(290, 50),
                Cursor = Cursors.Hand
            };
            lblDescripcion.Click += clickHandler;
            panel.Controls.Add(lblDescripcion);

            panelContenido.Controls.Add(panel);
        }

        private void CargarModuloUnidades()
        {
            panelContenido.Controls.Clear();

            FormUnidades formUnidades = new FormUnidades();
            formUnidades.TopLevel = false;
            formUnidades.FormBorderStyle = FormBorderStyle.None;
            formUnidades.Dock = DockStyle.Fill;
            formUnidades.VolverAlInicio += (s, e) => {
                CambiarBotonActivo(btnInicio);
                MostrarInicio();
            };
            panelContenido.Controls.Add(formUnidades);
            formUnidades.Show();
        }

        private void CargarModuloConductores()
        {
            panelContenido.Controls.Clear();

            FormConductores formConductores = new FormConductores();
            formConductores.TopLevel = false;
            formConductores.FormBorderStyle = FormBorderStyle.None;
            formConductores.Dock = DockStyle.Fill;
            formConductores.VolverAlInicio += (s, e) => {
                CambiarBotonActivo(btnInicio);
                MostrarInicio();
            };
            panelContenido.Controls.Add(formConductores);
            formConductores.Show();
        }

        private void CargarModuloRutas()
        {
            panelContenido.Controls.Clear();

            FormRutas formRutas = new FormRutas();
            formRutas.TopLevel = false;
            formRutas.FormBorderStyle = FormBorderStyle.None;
            formRutas.Dock = DockStyle.Fill;
            formRutas.VolverAlInicio += (s, e) => {
                CambiarBotonActivo(btnInicio);
                MostrarInicio();
            };
            panelContenido.Controls.Add(formRutas);
            formRutas.Show();
        }

        private void CargarModuloViajes()
        {
            panelContenido.Controls.Clear();

            FormViajes formViajes = new FormViajes();
            formViajes.TopLevel = false;
            formViajes.FormBorderStyle = FormBorderStyle.None;
            formViajes.Dock = DockStyle.Fill;
            formViajes.VolverAlInicio += (s, e) => {
                CambiarBotonActivo(btnInicio);
                MostrarInicio();
            };
            panelContenido.Controls.Add(formViajes);
            formViajes.Show();
        }

        private void CargarModuloBoletos()
        {
            panelContenido.Controls.Clear();

            FormBoletos formBoletos = new FormBoletos();
            formBoletos.TopLevel = false;
            formBoletos.FormBorderStyle = FormBorderStyle.None;
            formBoletos.Dock = DockStyle.Fill;
            formBoletos.VolverAlInicio += (s, e) => {
                CambiarBotonActivo(btnInicio);
                MostrarInicio();
            };
            panelContenido.Controls.Add(formBoletos);
            formBoletos.Show();
        }

        private void CargarModuloUsuarios()
        {
            panelContenido.Controls.Clear();

            FormUsuarios formUsuarios = new FormUsuarios();
            formUsuarios.TopLevel = false;
            formUsuarios.FormBorderStyle = FormBorderStyle.None;
            formUsuarios.Dock = DockStyle.Fill;
            formUsuarios.VolverAlInicio += (s, e) => {
                CambiarBotonActivo(btnInicio);
                MostrarInicio();
            };
            panelContenido.Controls.Add(formUsuarios);
            formUsuarios.Show();
        }

        private void CargarModuloMantenimientos()
        {
            panelContenido.Controls.Clear();

            FormMantenimientos formMantenimientos = new FormMantenimientos();
            formMantenimientos.TopLevel = false;
            formMantenimientos.FormBorderStyle = FormBorderStyle.None;
            formMantenimientos.Dock = DockStyle.Fill;
            formMantenimientos.VolverAlInicio += (s, e) => {
                CambiarBotonActivo(btnInicio);
                MostrarInicio();
            };
            panelContenido.Controls.Add(formMantenimientos);
            formMantenimientos.Show();
        }

        private void CargarModuloBitacora()
        {
            panelContenido.Controls.Clear();

            FormBitacora formBitacora = new FormBitacora();
            formBitacora.TopLevel = false;
            formBitacora.FormBorderStyle = FormBorderStyle.None;
            formBitacora.Dock = DockStyle.Fill;
            formBitacora.VolverAlInicio += (s, e) => {
                CambiarBotonActivo(btnInicio);
                MostrarInicio();
            };
            panelContenido.Controls.Add(formBitacora);
            formBitacora.Show();
        }

        private void CargarModuloHorarios()
        {
            panelContenido.Controls.Clear();

            FormHorarios formHorarios = new FormHorarios();
            formHorarios.TopLevel = false;
            formHorarios.FormBorderStyle = FormBorderStyle.None;
            formHorarios.Dock = DockStyle.Fill;
            formHorarios.VolverAlInicio += (s, e) => {
                CambiarBotonActivo(btnInicio);
                MostrarInicio();
            };
            panelContenido.Controls.Add(formHorarios);
            formHorarios.Show();
        }

        private void CargarModuloParadas()
        {
            panelContenido.Controls.Clear();

            FormParadas formParadas = new FormParadas();
            formParadas.TopLevel = false;
            formParadas.FormBorderStyle = FormBorderStyle.None;
            formParadas.Dock = DockStyle.Fill;
            formParadas.VolverAlInicio += (s, e) => {
                CambiarBotonActivo(btnInicio);
                MostrarInicio();
            };
            panelContenido.Controls.Add(formParadas);
            formParadas.Show();
        }

        private void CargarModuloTarifas()
        {
            panelContenido.Controls.Clear();

            FormTarifas formTarifas = new FormTarifas();
            formTarifas.TopLevel = false;
            formTarifas.FormBorderStyle = FormBorderStyle.None;
            formTarifas.Dock = DockStyle.Fill;
            formTarifas.VolverAlInicio += (s, e) => {
                CambiarBotonActivo(btnInicio);
                MostrarInicio();
            };
            panelContenido.Controls.Add(formTarifas);
            formTarifas.Show();
        }

        private void IniciarReloj()
        {
            timerReloj = new Timer();
            timerReloj.Interval = 1000;
            timerReloj.Tick += (s, e) =>
            {
                lblFechaHora.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            };
            timerReloj.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (timerReloj != null)
            {
                timerReloj.Stop();
                timerReloj.Dispose();
            }
            base.OnFormClosing(e);
        }
    }
}