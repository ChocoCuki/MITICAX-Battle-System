/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 28/9/2025
 * Descripcion: Formulario principal del sistema con menú de navegación
*/

using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoMITICAX.Presentacion
{
    /// <summary>
    /// Formulario principal del sistema de batallas MITICAX
    /// Contiene el menu principal para acceder a todas las funcionalidades
    /// </summary>
    public partial class FormPrincipal : Form
    {
        /// <summary>
        /// Constructor del formulario principal
        /// </summary>
        public FormPrincipal()
        {
            InitializeComponent();
            ConfigurarFormulario();
            CrearControles();
        }

        /// <summary>
        /// Configura la apariencia y propiedades del formulario principal
        /// </summary>
        private void ConfigurarFormulario()
        {
            try
            {
                // Configuracion del formulario
                this.Text = "MITICAX - Sistema de Batallas con Criaturas Misticas";
                this.Size = new Size(900, 650);
                this.StartPosition = FormStartPosition.CenterScreen;
                this.FormBorderStyle = FormBorderStyle.FixedSingle;
                this.MaximizeBox = false;
                this.BackColor = Color.FromArgb(240, 248, 255); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al configurar formulario: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Crea y configura todos los controles del formulario
        /// </summary>
        private void CrearControles()
        {
            // Titulo principal
            Label lblTitulo = new Label();
            lblTitulo.Text = "MITICAX";
            lblTitulo.Font = new Font("Arial", 24, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(25, 25, 112); 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(350, 30);

            // Subtitulo
            Label lblSubtitulo = new Label();
            lblSubtitulo.Text = "Sistema de Batallas con Criaturas Misticas";
            lblSubtitulo.Font = new Font("Arial", 12, FontStyle.Italic);
            lblSubtitulo.ForeColor = Color.FromArgb(70, 70, 70);
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(280, 70);

            // Panel para los botones del menu
            Panel panelMenu = new Panel();
            panelMenu.Size = new Size(700, 450);
            panelMenu.Location = new Point(100, 120);
            panelMenu.BackColor = Color.White;
            panelMenu.BorderStyle = BorderStyle.FixedSingle;

            // Botones del menu
            Button btnCriaturas = CrearBotonMenu("Gestionar Criaturas", new Point(50, 30), Color.FromArgb(88, 105, 148));
            Button btnJugadores = CrearBotonMenu("Gestionar Jugadores", new Point(350, 30), Color.FromArgb(88, 105, 148));
            Button btnInventario = CrearBotonMenu("Inventario de Criaturas", new Point(50, 120), Color.FromArgb(125, 134, 156));
            Button btnEquipos = CrearBotonMenu("Gestionar Equipos", new Point(350, 120), Color.FromArgb(125, 134, 156));
            Button btnBatallas = CrearBotonMenu("Gestionar Batallas", new Point(50, 210), Color.FromArgb(162, 171, 171));
            Button btnRondas = CrearBotonMenu("Consultar Rondas", new Point(350, 210), Color.FromArgb(162, 171, 171));
            Button btnTop10 = CrearBotonMenu("Top 10 Ganadores", new Point(200, 300), Color.FromArgb(144, 157, 139));
            Button btnSalir = CrearBotonMenu("Salir", new Point(200, 370), Color.FromArgb(206, 209, 164));

            // Agregar eventos a los botones
            btnCriaturas.Click += BtnCriaturas_Click;
            btnJugadores.Click += BtnJugadores_Click;
            btnInventario.Click += BtnInventario_Click;
            btnEquipos.Click += BtnEquipos_Click;
            btnBatallas.Click += BtnBatallas_Click;
            btnRondas.Click += BtnRondas_Click;
            btnTop10.Click += BtnTop10_Click;
            btnSalir.Click += BtnSalir_Click;

            // Agregar controles al panel
            panelMenu.Controls.Add(btnCriaturas);
            panelMenu.Controls.Add(btnJugadores);
            panelMenu.Controls.Add(btnInventario);
            panelMenu.Controls.Add(btnEquipos);
            panelMenu.Controls.Add(btnBatallas);
            panelMenu.Controls.Add(btnRondas);
            panelMenu.Controls.Add(btnTop10);
            panelMenu.Controls.Add(btnSalir);

            // Info
            Label lblInfo = new Label();
            lblInfo.Text = "Universidad Nacional a Distancia (UNED) - Proyecto 1";
            lblInfo.Font = new Font("Arial", 9);
            lblInfo.ForeColor = Color.Gray;
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(250, 590);

            // Agregar controles al formulario
            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblSubtitulo);
            this.Controls.Add(panelMenu);
            this.Controls.Add(lblInfo);
        }


        /// <summary>
        /// Crea un boton para el menu principal //TODO
        /// </summary>
        /// <param name="texto">Texto del boton</param>
        /// <param name="ubicacion">Ubicacióon del boton</param>
        /// <param name="color">Color de fondo del boton</param>
        /// <returns>Boton configurado</returns>
        private Button CrearBotonMenu(string texto, Point ubicacion, Color color)
        {
            Button boton = new Button();
            boton.Text = texto;
            boton.Size = new Size(250, 60);
            boton.Location = ubicacion;
            boton.Font = new Font("Arial", 11, FontStyle.Bold);
            boton.ForeColor = Color.White;
            boton.BackColor = color;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.Cursor = Cursors.Hand;

            // Efectos de hover //TODO
            boton.MouseEnter += (s, e) => {
                boton.BackColor = Color.FromArgb(
                    Math.Min(255, color.R + 20),
                    Math.Min(255, color.G + 20),
                    Math.Min(255, color.B + 20)
                );
            };
            boton.MouseLeave += (s, e) => {
                boton.BackColor = color;
            };

            return boton;
        }

        #region Eventos de los Botones del Menu

        /// <summary>
        /// Abre el formulario de gestion de criaturas
        /// </summary>
           private void BtnCriaturas_Click(object sender, EventArgs e)
           {
               try
               {
                   FormCriaturas formCriaturas = new FormCriaturas();
                   formCriaturas.ShowDialog();
               }
               catch (Exception ex)
               {
                   MessageBox.Show("Error al abrir gestion de criaturas: " + ex.Message,
                       "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
               }
           }

           /// <summary>
           /// Abre el formulario de gestion de jugadores
           /// </summary>
           private void BtnJugadores_Click(object sender, EventArgs e)
           {
               try
               {
                   FormJugadores formJugadores = new FormJugadores();
                   formJugadores.ShowDialog();
               }
               catch (Exception ex)
               {
                   MessageBox.Show("Error al abrir gestion de jugadores: " + ex.Message,
                       "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
               }
           }

           /// <summary>
           /// Abre el formulario de inventario de criaturas
           /// </summary>
           private void BtnInventario_Click(object sender, EventArgs e)
           {
               try
               {
                   FormInventario formInventario = new FormInventario();
                   formInventario.ShowDialog();
               }
               catch (Exception ex)
               {
                   MessageBox.Show("Error al abrir inventario: " + ex.Message,
                       "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
               }
           }

           /// <summary>
           /// Abre el formulario de gestion de equipos
           /// </summary>
           private void BtnEquipos_Click(object sender, EventArgs e)
           {
               try
               {
                   FormEquipos formEquipos = new FormEquipos();
                   formEquipos.ShowDialog();
               }
               catch (Exception ex)
               {
                   MessageBox.Show("Error al abrir gestion de equipos: " + ex.Message,
                       "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
               }
           }

           /// <summary>
           /// Abre el formulario de gestion de batallas
           /// </summary>
           private void BtnBatallas_Click(object sender, EventArgs e)
           {
               try
               {
                   FormBatallas formBatallas = new FormBatallas();
                   formBatallas.ShowDialog();
               }
               catch (Exception ex)
               {
                   MessageBox.Show("Error al abrir gestion de batallas: " + ex.Message,
                       "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
               }
           }

           /// <summary>
           /// Abre el formulario de consulta de rondas
           /// </summary>
           private void BtnRondas_Click(object sender, EventArgs e)
           {
               try
               {
                   FormRondas formRondas = new FormRondas();
                   formRondas.ShowDialog();
               }
               catch (Exception ex)
               {
                   MessageBox.Show("Error al abrir consulta de rondas: " + ex.Message,
                       "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
               }
           }

           /// <summary>
           /// Abre el formulario del top 10 de ganadores
           /// </summary>
           private void BtnTop10_Click(object sender, EventArgs e)
           {
               try
               {
                 FormTop10 formTop10 = new FormTop10();
                   formTop10.ShowDialog();
               }
               catch (Exception ex)
               {
                   MessageBox.Show("Error al abrir top 10: " + ex.Message,
                       "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
               }
           }
           
        /// <summary>
        /// Cierra la aplicacion con confirmacion
        /// </summary>
        private void BtnSalir_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult resultado = MessageBox.Show(
                    "¿Está seguro que desea salir del sistema?",
                    "Confirmar Salida",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2
                );

                if (resultado == DialogResult.Yes)
                {
                    Application.Exit();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cerrar aplicacion: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit(); // Forzar cierre en caso de error
            }
        }

        #endregion

        /// <summary>
        /// Maneja el evento de cierre del formulario
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                if (e.CloseReason == CloseReason.UserClosing)
                {
                    DialogResult resultado = MessageBox.Show(
                        "¿Está seguro que desea salir del sistema?",
                        "Confirmar Salida",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question,
                        MessageBoxDefaultButton.Button2
                    );

                    if (resultado == DialogResult.No)
                    {
                        e.Cancel = true;
                        return;
                    }
                }

                base.OnFormClosing(e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cerrar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
               
            }
        }
    }
}