using System;
using System.Drawing;
using System.Windows.Forms;

namespace UMGBusApp.UI
{
    public class FormBienvenida : Form
    {
        private Timer timerCerrar;
        private int opacidadActual = 0;
        private Timer timerFadeIn;

        public FormBienvenida(string nombreUsuario, string rol)
        {
            ConfigurarFormulario();
            CrearContenido(nombreUsuario, rol);
            IniciarAnimaciones();
        }

        private void ConfigurarFormulario()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(450, 280);
            this.BackColor = Color.White;
            this.Opacity = 0;
            this.ShowInTaskbar = false;

            // Sombra simulada
            this.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (Pen borderPen = new Pen(Color.FromArgb(220, 225, 230), 2))
                {
                    e.Graphics.DrawRectangle(borderPen, 1, 1, this.Width - 3, this.Height - 3);
                }
            };
        }

        private void CrearContenido(string nombreUsuario, string rol)
        {
            // Barra superior colorida
            Panel panelSuperior = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(450, 80),
                BackColor = Color.FromArgb(46, 204, 113)
            };

            panelSuperior.Paint += (s, e) =>
            {
                System.Drawing.Drawing2D.LinearGradientBrush brush =
                    new System.Drawing.Drawing2D.LinearGradientBrush(
                        panelSuperior.ClientRectangle,
                        Color.FromArgb(46, 204, 113),
                        Color.FromArgb(52, 152, 219),
                        45f);
                e.Graphics.FillRectangle(brush, panelSuperior.ClientRectangle);
            };

            // Icono de éxito
            Label lblIcono = new Label
            {
                Text = "✓",
                Font = new Font("Segoe UI", 36, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(180, 12),
                Size = new Size(90, 60),
                TextAlign = ContentAlignment.MiddleCenter
            };
            panelSuperior.Controls.Add(lblIcono);
            this.Controls.Add(panelSuperior);

            // Título
            Label lblTitulo = new Label
            {
                Text = "¡Acceso Concedido!",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(50, 100),
                Size = new Size(350, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitulo);

            // Mensaje de bienvenida
            Label lblBienvenida = new Label
            {
                Text = $"Bienvenido, {nombreUsuario}",
                Font = new Font("Segoe UI", 14),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(50, 145),
                Size = new Size(350, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblBienvenida);

            // Rol del usuario
            Panel panelRol = new Panel
            {
                Location = new Point(125, 185),
                Size = new Size(200, 40),
                BackColor = Color.FromArgb(52, 152, 219)
            };

            Label lblRol = new Label
            {
                Text = rol,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            panelRol.Controls.Add(lblRol);
            this.Controls.Add(panelRol);

            // Mensaje de carga
            Label lblCargando = new Label
            {
                Text = "Cargando sistema...",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(149, 165, 166),
                Location = new Point(50, 240),
                Size = new Size(350, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblCargando);
        }

        private void IniciarAnimaciones()
        {
            // Fade in
            timerFadeIn = new Timer();
            timerFadeIn.Interval = 20;
            timerFadeIn.Tick += (s, e) =>
            {
                if (opacidadActual < 100)
                {
                    opacidadActual += 5;
                    this.Opacity = opacidadActual / 100.0;
                }
                else
                {
                    timerFadeIn.Stop();
                }
            };
            timerFadeIn.Start();

            // Timer para cerrar automáticamente
            timerCerrar = new Timer();
            timerCerrar.Interval = 2000;
            timerCerrar.Tick += (s, e) =>
            {
                timerCerrar.Stop();
                CerrarConFadeOut();
            };
            timerCerrar.Start();
        }

        private void CerrarConFadeOut()
        {
            Timer timerFadeOut = new Timer();
            timerFadeOut.Interval = 20;
            timerFadeOut.Tick += (s, e) =>
            {
                if (this.Opacity > 0)
                {
                    this.Opacity -= 0.05;
                }
                else
                {
                    timerFadeOut.Stop();
                    this.Close();
                }
            };
            timerFadeOut.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (timerCerrar != null)
            {
                timerCerrar.Stop();
                timerCerrar.Dispose();
            }
            if (timerFadeIn != null)
            {
                timerFadeIn.Stop();
                timerFadeIn.Dispose();
            }
            base.OnFormClosing(e);
        }
    }
}
