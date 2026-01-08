/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 28/9/2025
 * Descripcion: Formulario para mostrar el top 10 de jugadores con más batallas ganadas
*/


using System;
using System.Drawing;
using System.Windows.Forms;
using ProyectoMITICAX.Entidades;
using ProyectoMITICAX.LogicaNegocio;

namespace ProyectoMITICAX.Presentacion
{
    /// <summary>
    /// Formulario para consultar el top 10 de jugadores ganadores
    /// </summary>
    public partial class FormTop10 : Form
    {
        private JugadoresLogica jugadoresLogica;
        private DataGridView dgvTop10;
        private Button btnActualizar, btnVolver;
        private Label lblTotalJugadores, lblUltimaActualizacion;

        /// <summary>
        /// Constructor del formulario Top 10
        /// </summary>
        public FormTop10()
        {
            jugadoresLogica = new JugadoresLogica();
            InitializeComponent();
            ConfigurarFormulario();
            CrearControles();
            CargarTop10();
        }

        /// <summary>
        /// Configura la apariencia del formulario
        /// </summary>
        private void ConfigurarFormulario()
        {
            this.Text = "MITICAX - Top 10 Jugadores Ganadores";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 248, 255);
        }

        /// <summary>
        /// Inicializa todos los componentes del formulario
        /// </summary>
        private void CrearControles()
        {
            // Titulo principal
            Label lblTitulo = new Label();
            lblTitulo.Text = "TOP 10 JUGADORES GANADORES";
            lblTitulo.Font = new Font("Arial", 18, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(255, 215, 0);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(280, 20);

            // Subtitulo
            Label lblSubtitulo = new Label();
            lblSubtitulo.Text = "Ranking basado en batallas ganadas";
            lblSubtitulo.Font = new Font("Arial", 12, FontStyle.Italic);
            lblSubtitulo.ForeColor = Color.FromArgb(70, 70, 70);
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(370, 55);

            // Panel principal
            GroupBox gbRanking = new GroupBox();
            gbRanking.Text = "Ranking de Campeones";
            gbRanking.Font = new Font("Arial", 12, FontStyle.Bold);
            gbRanking.Size = new Size(950, 450);
            gbRanking.Location = new Point(25, 90);
            gbRanking.ForeColor = Color.FromArgb(70, 70, 70);

            // DataGridView para el ranking
            CrearDataGridViewTop10(gbRanking);

            // Panel de informacion
            Panel panelInfo = new Panel();
            panelInfo.Size = new Size(950, 60);
            panelInfo.Location = new Point(25, 550);
            panelInfo.BackColor = Color.FromArgb(250, 250, 250);
            panelInfo.BorderStyle = BorderStyle.FixedSingle;

            CrearInformacion(panelInfo);

            // Botones
            CrearBotones();

            // Agregar controles al formulario
            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblSubtitulo);
            this.Controls.Add(gbRanking);
            this.Controls.Add(panelInfo);
            this.Controls.Add(btnActualizar);
            this.Controls.Add(btnVolver);
        }

        /// <summary>
        /// Crea y configura el DataGridView para el top 10
        /// </summary>
        private void CrearDataGridViewTop10(GroupBox contenedor)
        {
            dgvTop10 = new DataGridView();
            dgvTop10.Location = new Point(20, 35);
            dgvTop10.Size = new Size(910, 395);
            dgvTop10.BackgroundColor = Color.White;
            dgvTop10.BorderStyle = BorderStyle.Fixed3D;
            dgvTop10.AllowUserToAddRows = false;
            dgvTop10.AllowUserToDeleteRows = false;
            dgvTop10.ReadOnly = true;
            dgvTop10.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTop10.MultiSelect = false;
            dgvTop10.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Configurar columnas
            dgvTop10.ColumnCount = 7;
            dgvTop10.Columns[0].Name = "Posicion";
            dgvTop10.Columns[0].HeaderText = "Pos.";
            dgvTop10.Columns[1].Name = "ID";
            dgvTop10.Columns[1].HeaderText = "ID Jugador";
            dgvTop10.Columns[2].Name = "Nombre";
            dgvTop10.Columns[2].HeaderText = "Nombre";
            dgvTop10.Columns[3].Name = "FechaNacimiento";
            dgvTop10.Columns[3].HeaderText = "Fecha Nacimiento";
            dgvTop10.Columns[4].Name = "Nivel";
            dgvTop10.Columns[4].HeaderText = "Nivel";
            dgvTop10.Columns[5].Name = "Cristales";
            dgvTop10.Columns[5].HeaderText = "Cristales";
            dgvTop10.Columns[6].Name = "BatallasGanadas";
            dgvTop10.Columns[6].HeaderText = "Batallas Ganadas";

            // Configurar estilos del header
            dgvTop10.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(255, 215, 0);
            dgvTop10.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(139, 69, 19);
            dgvTop10.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11, FontStyle.Bold);
            dgvTop10.ColumnHeadersHeight = 40;

            // Configurar ancho de columnas
            dgvTop10.Columns[0].FillWeight = 60;
            dgvTop10.Columns[1].FillWeight = 80;
            dgvTop10.Columns[2].FillWeight = 200;
            dgvTop10.Columns[3].FillWeight = 130;
            dgvTop10.Columns[4].FillWeight = 120;
            dgvTop10.Columns[5].FillWeight = 100;
            dgvTop10.Columns[6].FillWeight = 140;

            // Evento para colorear filas segun posicion
            dgvTop10.CellFormatting += DgvTop10_CellFormatting;
            contenedor.Controls.Add(dgvTop10);
        }

        /// <summary>
        /// Aplica colores especiales según la posición en el ranking
        /// </summary>
        private void DgvTop10_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && dgvTop10.Rows[e.RowIndex].Cells["Posicion"].Value != null)
                {
                    string posicionTexto = dgvTop10.Rows[e.RowIndex].Cells["Posicion"].Value.ToString();
                    int posicion = 0;

                    if (int.TryParse(posicionTexto, out posicion))
                    {
                        switch (posicion)
                        {
                            case 1:
                                dgvTop10.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 220);
                                dgvTop10.Rows[e.RowIndex].DefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
                                break;
                            case 2:
                                dgvTop10.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(248, 248, 255);
                                dgvTop10.Rows[e.RowIndex].DefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
                                break;
                            case 3:
                                dgvTop10.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 240);
                                dgvTop10.Rows[e.RowIndex].DefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
                                break;
                        }
                    }
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// Crea el panel de informacion con estadisticas
        /// </summary>
        private void CrearInformacion(Panel panel)
        {
            lblTotalJugadores = new Label();
            lblTotalJugadores.Text = "Total de jugadores registrados: 0";
            lblTotalJugadores.Location = new Point(20, 15);
            lblTotalJugadores.Font = new Font("Arial", 10);
            lblTotalJugadores.ForeColor = Color.FromArgb(70, 70, 70);
            lblTotalJugadores.AutoSize = true;

            lblUltimaActualizacion = new Label();
            lblUltimaActualizacion.Text = "Ultima actualizacion: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            lblUltimaActualizacion.Location = new Point(20, 35);
            lblUltimaActualizacion.Font = new Font("Arial", 9, FontStyle.Italic);
            lblUltimaActualizacion.ForeColor = Color.FromArgb(100, 100, 100);
            lblUltimaActualizacion.AutoSize = true;

            Label lblNota = new Label();
            lblNota.Text = "Nota: Solo se muestran jugadores con al menos una batalla ganada";
            lblNota.Location = new Point(500, 25);
            lblNota.Font = new Font("Arial", 9, FontStyle.Italic);
            lblNota.ForeColor = Color.FromArgb(150, 150, 150);
            lblNota.AutoSize = true;

            panel.Controls.Add(lblTotalJugadores);
            panel.Controls.Add(lblUltimaActualizacion);
            panel.Controls.Add(lblNota);
        }

        /// <summary>
        /// Crea los botones del formulario
        /// </summary>
        private void CrearBotones()
        {
            btnActualizar = new Button();
            btnActualizar.Text = "Actualizar Ranking";
            btnActualizar.Location = new Point(350, 620);
            btnActualizar.Size = new Size(150, 40);
            btnActualizar.BackColor = Color.FromArgb(76, 175, 80);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnActualizar.Click += BtnActualizar_Click;

            // Boton volver
            btnVolver = new Button();
            btnVolver.Text = "Volver al Menu Principal";
            btnVolver.Location = new Point(this.ClientSize.Width - btnVolver.Width - 120, 20);
            btnVolver.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVolver.Size = new Size(180, 40);
            btnVolver.BackColor = Color.FromArgb(158, 158, 158);
            btnVolver.ForeColor = Color.White;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Font = new Font("Arial", 10, FontStyle.Bold);
            btnVolver.Click += BtnVolver_Click;
        }

        /// <summary>
        /// Carga y muestra el top 10 de jugadores
        /// </summary>
        private void CargarTop10()
        {
            try
            {
                dgvTop10.Rows.Clear();
                JugadorEntidad[] top10 = jugadoresLogica.ObtenerTop10Ganadores();
                int totalJugadores = jugadoresLogica.ObtenerCantidadJugadores();

                // Actualizar información
                lblTotalJugadores.Text = $"Total de jugadores registrados: {totalJugadores}";
                lblUltimaActualizacion.Text = "Ultima actualizacion: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

                if (top10.Length == 0)
                {
                    dgvTop10.Rows.Add("--", "--", "No hay jugadores registrados", "--", "--", "--", "--");
                    return;
                }

                int posicion = 1;
                foreach (JugadorEntidad jugador in top10)
                {
                    if (jugador != null)
                    {
                        dgvTop10.Rows.Add(
                            posicion,
                            jugador.IdJugador,
                            jugador.Nombre,
                            jugador.FechaNacimiento.ToShortDateString(),
                            jugador.NivelDescripcion,
                            jugador.Cristales,
                            jugador.BatallasGanadas
                        );

                        posicion++;
                    }
                }

                // Si hay menos de 10 jugadores, mostrar que las posiciones estan vacias
                while (posicion <= 10)
                {
                    dgvTop10.Rows.Add(
                        posicion,
                        "--",
                        "(Posicion disponible)",
                        "--",
                        "--",
                        "--",
                        "0"
                    );
                    posicion++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el top 10: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento para actualizar el ranking
        /// </summary>
        private void BtnActualizar_Click(object? sender, EventArgs e)
        {
            try
            {
                btnActualizar.Text = "Actualizando...";
                btnActualizar.Enabled = false;
                this.Cursor = Cursors.WaitCursor;

                // Actualizar datos
                CargarTop10();

                MessageBox.Show("Ranking actualizado exitosamente.", "Actualizacion",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar ranking: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnActualizar.Text = "Actualizar Ranking";
                btnActualizar.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// Evento para volver al menu principal
        /// </summary>
        private void BtnVolver_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Configuración adicional del formulario
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Tecla F5 para actualizar
            this.KeyPreview = true;
            this.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.F5)
                {
                    BtnActualizar_Click(btnActualizar, EventArgs.Empty);
                }
            };

            ToolTip tooltip = new ToolTip();
            tooltip.SetToolTip(btnActualizar, "Presiona F5 para actualizar rapidamente");
            tooltip.SetToolTip(dgvTop10, "Ranking ordenado por batallas ganadas (mayor a menor)");
        }
    }
}
    