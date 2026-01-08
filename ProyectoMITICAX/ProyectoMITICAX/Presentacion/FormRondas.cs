/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 28/9/2025
 * Descripcion: Formulario para consultar rondas de batallas y estadisticas
 */

using System;
using System.Drawing;
using System.Windows.Forms;
using ProyectoMITICAX.Entidades;
using ProyectoMITICAX.LogicaNegocio;

namespace ProyectoMITICAX.Presentacion
{
    /// <summary>
    /// Formulario para consultar rondas de batallas y estadisticas
    /// </summary>
    public partial class FormRondas : Form
    {
        private RondasLogica rondasLogica;
        private BatallasLogica batallasLogica;
        private JugadoresLogica jugadoresLogica;

        private ComboBox cmbBatalla, cmbJugador;
        private Button btnBuscarRondas, btnEstadisticasJugador, btnResumenGeneral, btnVolver;
        private DataGridView dgvRondas;
        private RichTextBox rtbDetalles;
        private Label lblTotalRondas, lblEstadisticas;

        /// <summary>
        /// Constructor del formulario de rondas
        /// </summary>
        public FormRondas()
        {
            InitializeComponent();

            rondasLogica = new RondasLogica();
            batallasLogica = new BatallasLogica();
            jugadoresLogica = new JugadoresLogica();

            ConfigurarFormulario();
            CrearControles();
            CargarDatos();
        }

        /// <summary>
        /// Configura la apariencia del formulario
        /// </summary>
        private void ConfigurarFormulario()
        {
            this.Text = "MITICAX - Consulta de Rondas";
            this.Size = new Size(1300, 800);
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
            // Titulo del formulario
            Label lblTitulo = new Label();
            lblTitulo.Text = "Analisis de Rondas y Estadisticas";
            lblTitulo.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(96, 125, 139);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(450, 15);

            // Panel de filtros
            GroupBox gbFiltros = new GroupBox();
            gbFiltros.Text = "Filtros de Consulta";
            gbFiltros.Font = new Font("Arial", 10, FontStyle.Bold);
            gbFiltros.Size = new Size(1250, 100);
            gbFiltros.Location = new Point(20, 55);
            gbFiltros.ForeColor = Color.FromArgb(70, 70, 70);

            // Panel de rondas
            GroupBox gbRondas = new GroupBox();
            gbRondas.Text = "Rondas de Batalla";
            gbRondas.Font = new Font("Arial", 10, FontStyle.Bold);
            gbRondas.Size = new Size(800, 400);
            gbRondas.Location = new Point(20, 170);
            gbRondas.ForeColor = Color.FromArgb(70, 70, 70);

            // Panel de detalles
            GroupBox gbDetalles = new GroupBox();
            gbDetalles.Text = "Detalles y Estadisticas";
            gbDetalles.Font = new Font("Arial", 10, FontStyle.Bold);
            gbDetalles.Size = new Size(430, 400);
            gbDetalles.Location = new Point(840, 170);
            gbDetalles.ForeColor = Color.FromArgb(70, 70, 70);

            // Panel de estadisticas generales
            GroupBox gbEstadisticas = new GroupBox();
            gbEstadisticas.Text = "Estadisticas Generales";
            gbEstadisticas.Font = new Font("Arial", 10, FontStyle.Bold);
            gbEstadisticas.Size = new Size(1250, 120);
            gbEstadisticas.Location = new Point(20, 590);
            gbEstadisticas.ForeColor = Color.FromArgb(70, 70, 70);

            // Crear controles internos
            CrearFiltros(gbFiltros);
            CrearDataGridView(gbRondas);
            CrearPanelDetalles(gbDetalles);
            CrearEstadisticasGenerales(gbEstadisticas);

            // Boton volver
            btnVolver = new Button();
            btnVolver.Text = "Volver al Menu Principal";
            btnVolver.Location = new Point(this.ClientSize.Width - btnVolver.Width - 120, 15);
            btnVolver.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVolver.Size = new Size(180, 40);
            btnVolver.BackColor = Color.FromArgb(158, 158, 158);
            btnVolver.ForeColor = Color.White;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Font = new Font("Arial", 10, FontStyle.Bold);
            btnVolver.Click += BtnVolver_Click;

            // Agregar controles al formulario
            this.Controls.Add(lblTitulo);
            this.Controls.Add(gbFiltros);
            this.Controls.Add(gbRondas);
            this.Controls.Add(gbDetalles);
            this.Controls.Add(gbEstadisticas);
            this.Controls.Add(btnVolver);
        }

        /// <summary>
        /// Crea los campos de filtros para consultas
        /// </summary>
        private void CrearFiltros(GroupBox contenedor)
        {
            // Filtro por batalla
            Label lblBatalla = new Label();
            lblBatalla.Text = "Consultar Batalla:";
            lblBatalla.Location = new Point(30, 35);
            lblBatalla.AutoSize = true;
            lblBatalla.Font = new Font("Arial", 9);

            cmbBatalla = new ComboBox();
            cmbBatalla.Location = new Point(150, 32);
            cmbBatalla.Size = new Size(200, 23);
            cmbBatalla.DropDownStyle = ComboBoxStyle.DropDownList;

            btnBuscarRondas = new Button();
            btnBuscarRondas.Text = "Ver Rondas";
            btnBuscarRondas.Location = new Point(370, 30);
            btnBuscarRondas.Size = new Size(100, 27);
            btnBuscarRondas.BackColor = Color.FromArgb(96, 125, 139);
            btnBuscarRondas.ForeColor = Color.White;
            btnBuscarRondas.FlatStyle = FlatStyle.Flat;
            btnBuscarRondas.FlatAppearance.BorderSize = 0;
            btnBuscarRondas.Font = new Font("Arial", 9, FontStyle.Bold);
            btnBuscarRondas.Click += BtnBuscarRondas_Click;

            // Separador
            Label lblSeparador = new Label();
            lblSeparador.Text = "|";
            lblSeparador.Location = new Point(500, 35);
            lblSeparador.Font = new Font("Arial", 12, FontStyle.Bold);
            lblSeparador.ForeColor = Color.Gray;

            // Estadisticas por jugador
            Label lblJugador = new Label();
            lblJugador.Text = "Estadisticas de:";
            lblJugador.Location = new Point(530, 35);
            lblJugador.AutoSize = true;
            lblJugador.Font = new Font("Arial", 9);

            cmbJugador = new ComboBox();
            cmbJugador.Location = new Point(640, 32);
            cmbJugador.Size = new Size(180, 23);
            cmbJugador.DropDownStyle = ComboBoxStyle.DropDownList;

            btnEstadisticasJugador = new Button();
            btnEstadisticasJugador.Text = "Ver Stats";
            btnEstadisticasJugador.Location = new Point(840, 30);
            btnEstadisticasJugador.Size = new Size(90, 27);
            btnEstadisticasJugador.BackColor = Color.FromArgb(76, 175, 80);
            btnEstadisticasJugador.ForeColor = Color.White;
            btnEstadisticasJugador.FlatStyle = FlatStyle.Flat;
            btnEstadisticasJugador.FlatAppearance.BorderSize = 0;
            btnEstadisticasJugador.Font = new Font("Arial", 9, FontStyle.Bold);
            btnEstadisticasJugador.Click += BtnEstadisticasJugador_Click;

            // Resumen general
            btnResumenGeneral = new Button();
            btnResumenGeneral.Text = "Resumen General";
            btnResumenGeneral.Location = new Point(950, 30);
            btnResumenGeneral.Size = new Size(130, 27);
            btnResumenGeneral.BackColor = Color.FromArgb(255, 152, 0);
            btnResumenGeneral.ForeColor = Color.White;
            btnResumenGeneral.FlatStyle = FlatStyle.Flat;
            btnResumenGeneral.FlatAppearance.BorderSize = 0;
            btnResumenGeneral.Font = new Font("Arial", 9, FontStyle.Bold);
            btnResumenGeneral.Click += BtnResumenGeneral_Click;

            // Agregar controles al contenedor
            contenedor.Controls.Add(lblBatalla);
            contenedor.Controls.Add(cmbBatalla);
            contenedor.Controls.Add(btnBuscarRondas);
            contenedor.Controls.Add(lblSeparador);
            contenedor.Controls.Add(lblJugador);
            contenedor.Controls.Add(cmbJugador);
            contenedor.Controls.Add(btnEstadisticasJugador);
            contenedor.Controls.Add(btnResumenGeneral);
        }

        /// <summary>
        /// Crea y configura el DataGridView para mostrar rondas
        /// </summary>
        private void CrearDataGridView(GroupBox contenedor)
        {
            dgvRondas = new DataGridView();
            dgvRondas.Location = new Point(20, 30);
            dgvRondas.Size = new Size(760, 350);
            dgvRondas.BackgroundColor = Color.White;
            dgvRondas.BorderStyle = BorderStyle.Fixed3D;
            dgvRondas.AllowUserToAddRows = false;
            dgvRondas.AllowUserToDeleteRows = false;
            dgvRondas.ReadOnly = true;
            dgvRondas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRondas.MultiSelect = false;
            dgvRondas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Configurar columnas
            dgvRondas.ColumnCount = 7;
            dgvRondas.Columns[0].Name = "NumeroRonda";
            dgvRondas.Columns[0].HeaderText = "Ronda";
            dgvRondas.Columns[1].Name = "IdBatalla";
            dgvRondas.Columns[1].HeaderText = "ID Batalla";
            dgvRondas.Columns[2].Name = "Jugador1";
            dgvRondas.Columns[2].HeaderText = "Jugador 1";
            dgvRondas.Columns[3].Name = "Criatura1";
            dgvRondas.Columns[3].HeaderText = "Criatura 1";
            dgvRondas.Columns[4].Name = "Jugador2";
            dgvRondas.Columns[4].HeaderText = "Jugador 2";
            dgvRondas.Columns[5].Name = "Criatura2";
            dgvRondas.Columns[5].HeaderText = "Criatura 2";
            dgvRondas.Columns[6].Name = "Ganador";
            dgvRondas.Columns[6].HeaderText = "Ganador Ronda";

            // Estilos del header
            dgvRondas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(96, 125, 139);
            dgvRondas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRondas.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dgvRondas.ColumnHeadersHeight = 35;

            // Ancho de columnas
            dgvRondas.Columns[0].FillWeight = 60;
            dgvRondas.Columns[1].FillWeight = 80;
            dgvRondas.Columns[2].FillWeight = 120;
            dgvRondas.Columns[3].FillWeight = 80;
            dgvRondas.Columns[4].FillWeight = 120;
            dgvRondas.Columns[5].FillWeight = 80;
            dgvRondas.Columns[6].FillWeight = 140;

            contenedor.Controls.Add(dgvRondas);
        }

        /// <summary>
        /// Crea el panel para mostrar detalles y estadisticas
        /// </summary>
        private void CrearPanelDetalles(GroupBox contenedor)
        {
            // RichTextBox para mostrar detalles
            rtbDetalles = new RichTextBox();
            rtbDetalles.Location = new Point(20, 30);
            rtbDetalles.Size = new Size(390, 350);
            rtbDetalles.BackColor = Color.FromArgb(248, 248, 248);
            rtbDetalles.BorderStyle = BorderStyle.Fixed3D;
            rtbDetalles.ReadOnly = true;
            rtbDetalles.Font = new Font("Consolas", 9);
            rtbDetalles.Text = "Seleccione una batalla o jugador para ver detalles y estadisticas.\n\n" +
                             "Funciones disponibles:\n" +
                             "• Ver rondas de batalla especifica\n" +
                             "• Estadisticas detalladas por jugador\n" +
                             "• Resumen general del sistema";

            contenedor.Controls.Add(rtbDetalles);
        }

        /// <summary>
        /// Crea el panel de estadisticas generales del sistema
        /// </summary>
        private void CrearEstadisticasGenerales(GroupBox contenedor)
        {
            lblTotalRondas = new Label();
            lblTotalRondas.Text = "Total de rondas jugadas: 0";
            lblTotalRondas.Location = new Point(30, 30);
            lblTotalRondas.Font = new Font("Arial", 11, FontStyle.Bold);
            lblTotalRondas.ForeColor = Color.FromArgb(70, 70, 70);
            lblTotalRondas.AutoSize = true;

            lblEstadisticas = new Label();
            lblEstadisticas.Text = "Estadisticas del sistema se cargaran automaticamente";
            lblEstadisticas.Location = new Point(30, 60);
            lblEstadisticas.Size = new Size(1200, 40);
            lblEstadisticas.Font = new Font("Arial", 10);
            lblEstadisticas.ForeColor = Color.FromArgb(100, 100, 100);

            contenedor.Controls.Add(lblTotalRondas);
            contenedor.Controls.Add(lblEstadisticas);
        }

        /// <summary>
        /// Carga los datos iniciales del formulario
        /// </summary>
        private void CargarDatos()
        {
            try
            {
                // Cargar batallas en el ComboBox
                cmbBatalla.Items.Clear();
                BatallaEntidad[] batallas = batallasLogica.ObtenerBatallas();
                foreach (BatallaEntidad batalla in batallas)
                {
                    if (batalla != null)
                    {
                        JugadorEntidad j1 = jugadoresLogica.BuscarJugador(batalla.IdJugador1);
                        JugadorEntidad j2 = jugadoresLogica.BuscarJugador(batalla.IdJugador2);
                        string texto = $"Batalla {batalla.IdBatalla}: {j1?.Nombre ?? "J1"} vs {j2?.Nombre ?? "J2"}";
                        cmbBatalla.Items.Add(texto);
                    }
                }

                // Cargar jugadores en el ComboBox
                cmbJugador.Items.Clear();
                JugadorEntidad[] jugadores = jugadoresLogica.ObtenerJugadores();
                foreach (JugadorEntidad jugador in jugadores)
                {
                    if (jugador != null)
                    {
                        cmbJugador.Items.Add($"{jugador.IdJugador} - {jugador.Nombre}");
                    }
                }

                // Cargar todas las rondas y estadisticas inicialmente
                CargarTodasLasRondas();
                ActualizarEstadisticasGenerales();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Carga todas las rondas registradas en el DataGridView
        /// </summary>
        private void CargarTodasLasRondas()
        {
            try
            {
                dgvRondas.Rows.Clear();
                RondasEntidad[] rondas = rondasLogica.ObtenerTodasLasRondas();

                foreach (RondasEntidad ronda in rondas)
                {
                    if (ronda != null)
                    {
                        // Obtener nombres de jugadores
                        JugadorEntidad j1 = jugadoresLogica.BuscarJugador(ronda.IdJugador1);
                        JugadorEntidad j2 = jugadoresLogica.BuscarJugador(ronda.IdJugador2);
                        JugadorEntidad ganador = jugadoresLogica.BuscarJugador(ronda.GanadorRonda);

                        dgvRondas.Rows.Add(
                            ronda.IdRonda,
                            ronda.IdBatalla,
                            j1?.Nombre ?? "Desconocido",
                            $"Criatura {ronda.IdCriatura1}",
                            j2?.Nombre ?? "Desconocido",
                            $"Criatura {ronda.IdCriatura2}",
                            ganador?.Nombre ?? "Desconocido"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar rondas: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Actualiza las estadisticas generales del sistema
        /// </summary>
        private void ActualizarEstadisticasGenerales()
        {
            try
            {
                int totalRondas = rondasLogica.ObtenerCantidadRondas();
                int totalBatallas = batallasLogica.ObtenerCantidadBatallas();
                int totalJugadores = jugadoresLogica.ObtenerCantidadJugadores();

                lblTotalRondas.Text = $"Total de rondas jugadas: {totalRondas}";

                double promedio = totalBatallas > 0 ? (double)totalRondas / totalBatallas : 0;
                lblEstadisticas.Text = $"Batallas completadas: {totalBatallas} | Jugadores registrados: {totalJugadores} | " +
                                     $"Promedio de rondas por batalla: {promedio:F1}";
            }
            catch (Exception ex)
            {
                lblEstadisticas.Text = "Error al cargar estadisticas: " + ex.Message;
            }
        }

        /// <summary>
        /// Evento para buscar rondas de una batalla especifica
        /// </summary>
        private void BtnBuscarRondas_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbBatalla.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione una batalla para consultar sus rondas.", "Validacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string seleccion = cmbBatalla.SelectedItem.ToString();
                int idBatalla = int.Parse(seleccion.Split(':')[0].Replace("Batalla ", ""));

                // Cargar rondas de la batalla
                dgvRondas.Rows.Clear();
                RondasEntidad[] rondas = rondasLogica.ObtenerRondasPorBatalla(idBatalla);

                if (rondas.Length == 0)
                {
                    MessageBox.Show("Esta batalla no tiene rondas registradas.", "Informacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    rtbDetalles.Text = "La batalla seleccionada no tiene rondas registradas.";
                    return;
                }

                foreach (RondasEntidad ronda in rondas)
                {
                    if (ronda != null)
                    {
                        JugadorEntidad j1 = jugadoresLogica.BuscarJugador(ronda.IdJugador1);
                        JugadorEntidad j2 = jugadoresLogica.BuscarJugador(ronda.IdJugador2);
                        JugadorEntidad ganador = jugadoresLogica.BuscarJugador(ronda.GanadorRonda);

                        dgvRondas.Rows.Add(
                            $"Ronda {ronda.IdRonda}",
                            ronda.IdBatalla,
                            j1?.Nombre ?? "Desconocido",
                            $"Criatura {ronda.IdCriatura1}",
                            j2?.Nombre ?? "Desconocido",
                            $"Criatura {ronda.IdCriatura2}",
                            ganador?.Nombre ?? "Desconocido"
                        );
                    }
                }

                // Mostrar detalles en el RichTextBox
                string detalles = rondasLogica.ObtenerDetalleRondasBatalla(idBatalla);
                rtbDetalles.Text = detalles;

                MessageBox.Show($"Se cargaron {rondas.Length} rondas de la batalla {idBatalla}.", "Rondas Cargadas",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar rondas: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento para mostrar estadisticas detalladas de un jugador
        /// </summary>
        private void BtnEstadisticasJugador_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbJugador.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione un jugador para ver sus estadisticas.", "Validacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string seleccion = cmbJugador.SelectedItem.ToString();
                int idJugador = int.Parse(seleccion.Split('-')[0].Trim());

                // Obtener estadisticas del jugador
                string estadisticas = rondasLogica.ObtenerEstadisticasJugador(idJugador);
                rtbDetalles.Text = estadisticas;

                // Filtrar rondas del jugador en el DataGridView
                dgvRondas.Rows.Clear();
                RondasEntidad[] todasRondas = rondasLogica.ObtenerTodasLasRondas();
                int rondasEncontradas = 0;

                foreach (RondasEntidad ronda in todasRondas)
                {
                    if (ronda != null && (ronda.IdJugador1 == idJugador || ronda.IdJugador2 == idJugador))
                    {
                        JugadorEntidad j1 = jugadoresLogica.BuscarJugador(ronda.IdJugador1);
                        JugadorEntidad j2 = jugadoresLogica.BuscarJugador(ronda.IdJugador2);
                        string resultado = ronda.GanadorRonda == idJugador ? "GANO" : "PERDIO";

                        dgvRondas.Rows.Add(
                            $"R{ronda.IdRonda}",
                            ronda.IdBatalla,
                            j1?.Nombre ?? "Desconocido",
                            $"C{ronda.IdCriatura1}",
                            j2?.Nombre ?? "Desconocido",
                            $"C{ronda.IdCriatura2}",
                            resultado
                        );
                        rondasEncontradas++;
                    }
                }

                JugadorEntidad jugador = jugadoresLogica.BuscarJugador(idJugador);
                MessageBox.Show($"Se encontraron {rondasEncontradas} rondas para {jugador?.Nombre ?? "el jugador"}.",
                    "Estadisticas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener estadisticas: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento para mostrar el resumen general del sistema
        /// </summary>
        private void BtnResumenGeneral_Click(object? sender, EventArgs e)
        {
            try
            {
                // Cargar todas las rondas
                CargarTodasLasRondas();

                // Mostrar resumen en el RichTextBox
                string resumen = rondasLogica.ObtenerResumenBatallas();
                rtbDetalles.Text = resumen;

                MessageBox.Show("Se ha cargado el resumen general de todas las batallas.", "Resumen General",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener resumen general: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        /// Evento que se ejecuta al cargar el formulario
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Establecer foco inicial
            if (cmbBatalla.Items.Count > 0)
            {
                cmbBatalla.Focus();
            }
        }

        /// <summary>
        /// Refresca todos los datos del formulario
        /// </summary>
        public void RefrescarDatos()
        {
            CargarDatos();
        }
    }
}