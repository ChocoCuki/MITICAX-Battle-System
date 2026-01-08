/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 28/9/2025
 * Descripcion: Formulario para gestionar batallas entre jugadores
 */

using System;
using System.Drawing;
using System.Windows.Forms;
using ProyectoMITICAX.Entidades;
using ProyectoMITICAX.LogicaNegocio;

namespace ProyectoMITICAX.Presentacion
{
    /// <summary>
    /// Formulario para iniciar batallas entre jugadores con sus equipos
    /// </summary>
    public partial class FormBatallas : Form
    {
        private BatallasLogica batallasLogica;
        private JugadoresLogica jugadoresLogica;
        private EquiposLogica equiposLogica;

        private TextBox txtIdBatalla;
        private ComboBox cmbJugador1, cmbEquipo1, cmbJugador2, cmbEquipo2;
        private Button btnIniciarBatalla, btnLimpiar, btnVolver, btnCargarEquipos1, btnCargarEquipos2;
        private DataGridView dgvBatallas;
        private Label lblInfoJugador1, lblInfoJugador2, lblInfoEquipo1, lblInfoEquipo2;

        /// <summary>
        /// Constructor del formulario de batallas
        /// </summary>
        public FormBatallas()
        {
            InitializeComponent();

            batallasLogica = new BatallasLogica();
            jugadoresLogica = new JugadoresLogica();
            equiposLogica = new EquiposLogica();

            ConfigurarFormulario();
            CrearControles();
            CargarDatos();
        }

        /// <summary>
        /// Configura la apariencia del formulario
        /// </summary>
        private void ConfigurarFormulario()
        {
            this.Text = "MITICAX - Arena de Batallas";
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
            lblTitulo.Text = "Arena de Batallas";
            lblTitulo.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(197, 75, 44);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(500, 20);

            // Panel de configuracion de batalla
            GroupBox gbConfiguracion = new GroupBox();
            gbConfiguracion.Text = "Configurar Nueva Batalla";
            gbConfiguracion.Font = new Font("Arial", 10, FontStyle.Bold);
            gbConfiguracion.Size = new Size(1250, 280);
            gbConfiguracion.Location = new Point(20, 60);
            gbConfiguracion.ForeColor = Color.FromArgb(70, 70, 70);

            // Panel de historial
            GroupBox gbHistorial = new GroupBox();
            gbHistorial.Text = "Historial de Batallas";
            gbHistorial.Font = new Font("Arial", 10, FontStyle.Bold);
            gbHistorial.Size = new Size(1250, 390);
            gbHistorial.Location = new Point(20, 360);
            gbHistorial.ForeColor = Color.FromArgb(70, 70, 70);

            // Crear controles internos
            CrearCamposConfiguracion(gbConfiguracion);
            CrearDataGridView(gbHistorial);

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

            // Agregar controles al formulario
            this.Controls.Add(lblTitulo);
            this.Controls.Add(gbConfiguracion);
            this.Controls.Add(gbHistorial);
            this.Controls.Add(btnVolver);
        }

        /// <summary>
        /// Crea los campos de entrada para configurar la batalla
        /// </summary>
        private void CrearCamposConfiguracion(GroupBox contenedor)
        {
            // ID Batalla
            Label lblIdBatalla = new Label();
            lblIdBatalla.Text = "ID Batalla:";
            lblIdBatalla.Location = new Point(30, 40);
            lblIdBatalla.AutoSize = true;
            lblIdBatalla.Font = new Font("Arial", 9);

            txtIdBatalla = new TextBox();
            txtIdBatalla.Location = new Point(120, 37);
            txtIdBatalla.Size = new Size(100, 23);

            // JUGADOR 1
            Label lblTituloJ1 = new Label();
            lblTituloJ1.Text = "JUGADOR 1";
            lblTituloJ1.Location = new Point(30, 80);
            lblTituloJ1.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTituloJ1.ForeColor = Color.FromArgb(33, 150, 243);
            lblTituloJ1.AutoSize = true;

            Label lblJugador1 = new Label();
            lblJugador1.Text = "Seleccionar:";
            lblJugador1.Location = new Point(30, 110);
            lblJugador1.AutoSize = true;
            lblJugador1.Font = new Font("Arial", 9);

            cmbJugador1 = new ComboBox();
            cmbJugador1.Location = new Point(120, 107);
            cmbJugador1.Size = new Size(200, 23);
            cmbJugador1.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbJugador1.SelectedIndexChanged += CmbJugador1_SelectedIndexChanged;

            btnCargarEquipos1 = new Button();
            btnCargarEquipos1.Text = "Cargar Equipos";
            btnCargarEquipos1.Location = new Point(330, 105);
            btnCargarEquipos1.Size = new Size(120, 27);
            btnCargarEquipos1.BackColor = Color.FromArgb(33, 150, 243);
            btnCargarEquipos1.ForeColor = Color.White;
            btnCargarEquipos1.FlatStyle = FlatStyle.Flat;
            btnCargarEquipos1.FlatAppearance.BorderSize = 0;
            btnCargarEquipos1.Font = new Font("Arial", 9, FontStyle.Bold);
            btnCargarEquipos1.Click += BtnCargarEquipos1_Click;

            Label lblEquipo1 = new Label();
            lblEquipo1.Text = "Equipo:";
            lblEquipo1.Location = new Point(30, 145);
            lblEquipo1.AutoSize = true;
            lblEquipo1.Font = new Font("Arial", 9);

            cmbEquipo1 = new ComboBox();
            cmbEquipo1.Location = new Point(120, 142);
            cmbEquipo1.Size = new Size(330, 23);
            cmbEquipo1.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEquipo1.SelectedIndexChanged += CmbEquipo1_SelectedIndexChanged;

            lblInfoJugador1 = new Label();
            lblInfoJugador1.Text = "Seleccione un jugador";
            lblInfoJugador1.Location = new Point(30, 175);
            lblInfoJugador1.Size = new Size(400, 20);
            lblInfoJugador1.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfoJugador1.Font = new Font("Arial", 9, FontStyle.Italic);

            lblInfoEquipo1 = new Label();
            lblInfoEquipo1.Text = "Seleccione un equipo";
            lblInfoEquipo1.Location = new Point(30, 195);
            lblInfoEquipo1.Size = new Size(400, 20);
            lblInfoEquipo1.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfoEquipo1.Font = new Font("Arial", 9, FontStyle.Italic);

            // VS
            Label lblVS = new Label();
            lblVS.Text = "VS";
            lblVS.Location = new Point(580, 120);
            lblVS.Font = new Font("Arial", 20, FontStyle.Bold);
            lblVS.ForeColor = Color.FromArgb(197, 75, 44);
            lblVS.TextAlign = ContentAlignment.MiddleCenter;
            lblVS.Size = new Size(60, 60);

            // JUGADOR 2
            Label lblTituloJ2 = new Label();
            lblTituloJ2.Text = "JUGADOR 2";
            lblTituloJ2.Location = new Point(700, 80);
            lblTituloJ2.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTituloJ2.ForeColor = Color.FromArgb(244, 67, 54);
            lblTituloJ2.AutoSize = true;

            Label lblJugador2 = new Label();
            lblJugador2.Text = "Seleccionar:";
            lblJugador2.Location = new Point(700, 110);
            lblJugador2.AutoSize = true;
            lblJugador2.Font = new Font("Arial", 9);

            cmbJugador2 = new ComboBox();
            cmbJugador2.Location = new Point(790, 107);
            cmbJugador2.Size = new Size(200, 23);
            cmbJugador2.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbJugador2.SelectedIndexChanged += CmbJugador2_SelectedIndexChanged;

            btnCargarEquipos2 = new Button();
            btnCargarEquipos2.Text = "Cargar Equipos";
            btnCargarEquipos2.Location = new Point(1000, 105);
            btnCargarEquipos2.Size = new Size(120, 27);
            btnCargarEquipos2.BackColor = Color.FromArgb(244, 67, 54);
            btnCargarEquipos2.ForeColor = Color.White;
            btnCargarEquipos2.FlatStyle = FlatStyle.Flat;
            btnCargarEquipos2.FlatAppearance.BorderSize = 0;
            btnCargarEquipos2.Font = new Font("Arial", 9, FontStyle.Bold);
            btnCargarEquipos2.Click += BtnCargarEquipos2_Click;

            Label lblEquipo2 = new Label();
            lblEquipo2.Text = "Equipo:";
            lblEquipo2.Location = new Point(700, 145);
            lblEquipo2.AutoSize = true;
            lblEquipo2.Font = new Font("Arial", 9);

            cmbEquipo2 = new ComboBox();
            cmbEquipo2.Location = new Point(790, 142);
            cmbEquipo2.Size = new Size(330, 23);
            cmbEquipo2.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEquipo2.SelectedIndexChanged += CmbEquipo2_SelectedIndexChanged;

            lblInfoJugador2 = new Label();
            lblInfoJugador2.Text = "Seleccione un jugador";
            lblInfoJugador2.Location = new Point(700, 175);
            lblInfoJugador2.Size = new Size(400, 20);
            lblInfoJugador2.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfoJugador2.Font = new Font("Arial", 9, FontStyle.Italic);

            lblInfoEquipo2 = new Label();
            lblInfoEquipo2.Text = "Seleccione un equipo";
            lblInfoEquipo2.Location = new Point(700, 195);
            lblInfoEquipo2.Size = new Size(400, 20);
            lblInfoEquipo2.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfoEquipo2.Font = new Font("Arial", 9, FontStyle.Italic);

            // Informacion sobre batallas
            Label lblInfoBatalla = new Label();
            lblInfoBatalla.Text = "Informacion: La batalla consiste en 3 rondas automaticas. El ganador sera quien gane 2 o mas rondas.\nEl ganador de cada ronda recibe 10 cristales, el ganador de la batalla recibe 30 cristales adicionales.";
            lblInfoBatalla.Location = new Point(30, 220);
            lblInfoBatalla.Size = new Size(800, 40);
            lblInfoBatalla.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfoBatalla.Font = new Font("Arial", 9, FontStyle.Italic);

            // Botones principales
            btnIniciarBatalla = new Button();
            btnIniciarBatalla.Text = "Iniciar Batalla";
            btnIniciarBatalla.Location = new Point(900, 215);
            btnIniciarBatalla.Size = new Size(160, 45);
            btnIniciarBatalla.BackColor = Color.FromArgb(197, 75, 44);
            btnIniciarBatalla.ForeColor = Color.White;
            btnIniciarBatalla.FlatStyle = FlatStyle.Flat;
            btnIniciarBatalla.FlatAppearance.BorderSize = 0;
            btnIniciarBatalla.Font = new Font("Arial", 10, FontStyle.Bold);
            btnIniciarBatalla.Click += BtnIniciarBatalla_Click;

            btnLimpiar = new Button();
            btnLimpiar.Text = "Limpiar Campos";
            btnLimpiar.Location = new Point(1080, 215);
            btnLimpiar.Size = new Size(140, 45);
            btnLimpiar.BackColor = Color.FromArgb(197, 75, 44);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnLimpiar.Click += BtnLimpiar_Click;

            // Agregar todos los controles al contenedor
            contenedor.Controls.Add(lblIdBatalla);
            contenedor.Controls.Add(txtIdBatalla);
            contenedor.Controls.Add(lblTituloJ1);
            contenedor.Controls.Add(lblJugador1);
            contenedor.Controls.Add(cmbJugador1);
            contenedor.Controls.Add(btnCargarEquipos1);
            contenedor.Controls.Add(lblEquipo1);
            contenedor.Controls.Add(cmbEquipo1);
            contenedor.Controls.Add(lblInfoJugador1);
            contenedor.Controls.Add(lblInfoEquipo1);
            contenedor.Controls.Add(lblVS);
            contenedor.Controls.Add(lblTituloJ2);
            contenedor.Controls.Add(lblJugador2);
            contenedor.Controls.Add(cmbJugador2);
            contenedor.Controls.Add(btnCargarEquipos2);
            contenedor.Controls.Add(lblEquipo2);
            contenedor.Controls.Add(cmbEquipo2);
            contenedor.Controls.Add(lblInfoJugador2);
            contenedor.Controls.Add(lblInfoEquipo2);
            contenedor.Controls.Add(lblInfoBatalla);
            contenedor.Controls.Add(btnIniciarBatalla);
            contenedor.Controls.Add(btnLimpiar);
        }

        /// <summary>
        /// Crea y configura el DataGridView para mostrar batallas
        /// </summary>
        private void CrearDataGridView(GroupBox contenedor)
        {
            dgvBatallas = new DataGridView();
            dgvBatallas.Location = new Point(20, 30);
            dgvBatallas.Size = new Size(1210, 340);
            dgvBatallas.BackgroundColor = Color.White;
            dgvBatallas.BorderStyle = BorderStyle.Fixed3D;
            dgvBatallas.AllowUserToAddRows = false;
            dgvBatallas.AllowUserToDeleteRows = false;
            dgvBatallas.ReadOnly = true;
            dgvBatallas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBatallas.MultiSelect = false;
            dgvBatallas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Configurar columnas
            dgvBatallas.ColumnCount = 8;
            dgvBatallas.Columns[0].Name = "IdBatalla";
            dgvBatallas.Columns[0].HeaderText = "ID Batalla";
            dgvBatallas.Columns[1].Name = "Jugador1";
            dgvBatallas.Columns[1].HeaderText = "Jugador 1";
            dgvBatallas.Columns[2].Name = "Equipo1";
            dgvBatallas.Columns[2].HeaderText = "Equipo 1";
            dgvBatallas.Columns[3].Name = "Jugador2";
            dgvBatallas.Columns[3].HeaderText = "Jugador 2";
            dgvBatallas.Columns[4].Name = "Equipo2";
            dgvBatallas.Columns[4].HeaderText = "Equipo 2";
            dgvBatallas.Columns[5].Name = "Ganador";
            dgvBatallas.Columns[5].HeaderText = "Ganador";
            dgvBatallas.Columns[6].Name = "Fecha";
            dgvBatallas.Columns[6].HeaderText = "Fecha";
            dgvBatallas.Columns[7].Name = "Estado";
            dgvBatallas.Columns[7].HeaderText = "Estado";

            // Estilos del header
            dgvBatallas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(244, 67, 54);
            dgvBatallas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBatallas.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dgvBatallas.ColumnHeadersHeight = 35;

            contenedor.Controls.Add(dgvBatallas);
        }

        /// <summary>
        /// Carga los datos iniciales del formulario
        /// </summary>
        private void CargarDatos()
        {
            try
            {
                // Cargar jugadores en ambos ComboBox
                cmbJugador1.Items.Clear();
                cmbJugador2.Items.Clear();

                JugadorEntidad[] jugadores = jugadoresLogica.ObtenerJugadores();
                foreach (JugadorEntidad jugador in jugadores)
                {
                    if (jugador != null)
                    {
                        string item = $"{jugador.IdJugador} - {jugador.Nombre}";
                        cmbJugador1.Items.Add(item);
                        cmbJugador2.Items.Add(item);
                    }
                }

                // Cargar historial de batallas
                CargarBatallas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Carga las batallas registradas en el DataGridView
        /// </summary>
        private void CargarBatallas()
        {
            try
            {
                dgvBatallas.Rows.Clear();
                BatallaEntidad[] batallas = batallasLogica.ObtenerBatallas();

                foreach (BatallaEntidad batalla in batallas)
                {
                    if (batalla != null)
                    {
                        // Obtener nombres de jugadores
                        JugadorEntidad j1 = jugadoresLogica.BuscarJugador(batalla.IdJugador1);
                        JugadorEntidad j2 = jugadoresLogica.BuscarJugador(batalla.IdJugador2);
                        JugadorEntidad ganador = jugadoresLogica.BuscarJugador(batalla.Ganador);

                        string nombreJ1 = j1?.Nombre ?? "Desconocido";
                        string nombreJ2 = j2?.Nombre ?? "Desconocido";
                        string nombreGanador = ganador?.Nombre ?? "Sin definir";
                        string estado = batalla.Ganador > 0 ? "Completada" : "En proceso";

                        dgvBatallas.Rows.Add(
                            batalla.IdBatalla,
                            nombreJ1,
                            $"Equipo {batalla.IdEquipo1}",
                            nombreJ2,
                            $"Equipo {batalla.IdEquipo2}",
                            nombreGanador,
                            batalla.Fecha.ToString("dd/MM/yyyy HH:mm"),
                            estado
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar batallas: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento cuando se selecciona el jugador 1
        /// </summary>
        private void CmbJugador1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ActualizarInfoJugador(cmbJugador1, lblInfoJugador1);
        }

        /// <summary>
        /// Evento cuando se selecciona el jugador 2
        /// </summary>
        private void CmbJugador2_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ActualizarInfoJugador(cmbJugador2, lblInfoJugador2);
        }

        /// <summary>
        /// Actualiza la informacion mostrada de un jugador seleccionado
        /// </summary>
        private void ActualizarInfoJugador(ComboBox cmbJugador, Label lblInfo)
        {
            try
            {
                if (cmbJugador.SelectedIndex >= 0)
                {
                    string seleccion = cmbJugador.SelectedItem.ToString();
                    int idJugador = int.Parse(seleccion.Split('-')[0].Trim());

                    JugadorEntidad jugador = jugadoresLogica.BuscarJugador(idJugador);
                    if (jugador != null)
                    {
                        lblInfo.Text = $"Nivel: {jugador.NivelDescripcion} | Batallas Ganadas: {jugador.BatallasGanadas} | Cristales: {jugador.Cristales}";
                        lblInfo.ForeColor = Color.FromArgb(33, 150, 243);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar informacion del jugador: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento para cargar los equipos del jugador 1
        /// </summary>
        private void BtnCargarEquipos1_Click(object? sender, EventArgs e)
        {
            CargarEquiposJugador(cmbJugador1, cmbEquipo1, lblInfoEquipo1, 1);
        }

        /// <summary>
        /// Evento para cargar los equipos del jugador 2
        /// </summary>
        private void BtnCargarEquipos2_Click(object? sender, EventArgs e)
        {
            CargarEquiposJugador(cmbJugador2, cmbEquipo2, lblInfoEquipo2, 2);
        }

        /// <summary>
        /// Carga los equipos disponibles de un jugador en su ComboBox correspondiente
        /// </summary>
        private void CargarEquiposJugador(ComboBox cmbJugador, ComboBox cmbEquipo, Label lblInfo, int numeroJugador)
        {
            try
            {
                if (cmbJugador.SelectedIndex < 0)
                {
                    MessageBox.Show($"Primero seleccione el jugador {numeroJugador}.", "Validacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string seleccion = cmbJugador.SelectedItem.ToString();
                int idJugador = int.Parse(seleccion.Split('-')[0].Trim());

                cmbEquipo.Items.Clear();
                EquipoEntidad[] equipos = equiposLogica.ObtenerEquiposPorJugador(idJugador);

                if (equipos.Length == 0)
                {
                    lblInfo.Text = "Este jugador no tiene equipos formados";
                    lblInfo.ForeColor = Color.FromArgb(244, 67, 54);
                    MessageBox.Show($"El jugador {numeroJugador} no tiene equipos registrados.", "Informacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                foreach (EquipoEntidad equipo in equipos)
                {
                    if (equipo != null)
                    {
                        cmbEquipo.Items.Add($"Equipo {equipo.IdEquipo} (Criaturas: {equipo.IdCriatura1}, {equipo.IdCriatura2}, {equipo.IdCriatura3})");
                    }
                }

                lblInfo.Text = $"Equipos disponibles: {equipos.Length}";
                lblInfo.ForeColor = Color.FromArgb(33, 150, 243);
                MessageBox.Show($"Se cargaron {equipos.Length} equipos para el jugador {numeroJugador}.", "Equipos Cargados",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar equipos del jugador {numeroJugador}: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento cuando se selecciona el equipo 1
        /// </summary>
        private void CmbEquipo1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbEquipo1.SelectedIndex >= 0)
            {
                lblInfoEquipo1.Text = "Equipo seleccionado - Listo para batalla";
                lblInfoEquipo1.ForeColor = Color.FromArgb(76, 175, 80);
            }
        }

        /// <summary>
        /// Evento cuando se selecciona el equipo 2
        /// </summary>
        private void CmbEquipo2_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbEquipo2.SelectedIndex >= 0)
            {
                lblInfoEquipo2.Text = "Equipo seleccionado - Listo para batalla";
                lblInfoEquipo2.ForeColor = Color.FromArgb(76, 175, 80);
            }
        }

        /// <summary>
        /// Evento para iniciar una nueva batalla
        /// </summary>
        private void BtnIniciarBatalla_Click(object? sender, EventArgs e)
        {
            try
            {
                // Validar ID de batalla
                if (string.IsNullOrWhiteSpace(txtIdBatalla.Text))
                {
                    MessageBox.Show("El ID de batalla es obligatorio.", "Validacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtIdBatalla.Text, out int idBatalla))
                {
                    MessageBox.Show("El ID de batalla debe ser un numero entero.", "Validacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validar seleccion de jugadores y equipos
                if (cmbJugador1.SelectedIndex < 0 || cmbJugador2.SelectedIndex < 0 ||
                    cmbEquipo1.SelectedIndex < 0 || cmbEquipo2.SelectedIndex < 0)
                {
                    MessageBox.Show("Debe seleccionar ambos jugadores y sus equipos.", "Validacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Extraer IDs de jugadores
                int idJugador1 = int.Parse(cmbJugador1.SelectedItem.ToString().Split('-')[0].Trim());
                int idJugador2 = int.Parse(cmbJugador2.SelectedItem.ToString().Split('-')[0].Trim());

                if (idJugador1 == idJugador2)
                {
                    MessageBox.Show("Un jugador no puede batallar contra si mismo.", "Validacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Extraer IDs de equipos
                string equipoTexto1 = cmbEquipo1.SelectedItem.ToString();
                string equipoTexto2 = cmbEquipo2.SelectedItem.ToString();

                int idEquipo1 = int.Parse(equipoTexto1.Split(' ')[1]);
                int idEquipo2 = int.Parse(equipoTexto2.Split(' ')[1]);

                // Crear objeto batalla
                BatallaEntidad batalla = new BatallaEntidad
                {
                    IdBatalla = idBatalla,
                    IdJugador1 = idJugador1,
                    IdEquipo1 = idEquipo1,
                    IdJugador2 = idJugador2,
                    IdEquipo2 = idEquipo2
                };

                // Iniciar batalla (automaticamente ejecuta las 3 rondas)
                string resultado = batallasLogica.IniciarBatalla(batalla);

                if (resultado == "El registro se ha ingresado correctamente")
                {
                    // Obtener detalles del resultado
                    BatallaEntidad batallaCompleta = batallasLogica.BuscarBatalla(idBatalla);
                    if (batallaCompleta != null)
                    {
                        JugadorEntidad ganador = jugadoresLogica.BuscarJugador(batallaCompleta.Ganador);
                        JugadorEntidad j1 = jugadoresLogica.BuscarJugador(batallaCompleta.IdJugador1);
                        JugadorEntidad j2 = jugadoresLogica.BuscarJugador(batallaCompleta.IdJugador2);

                        string mensaje = $"BATALLA COMPLETADA!\n\n" +
                                       $"Ganador: {ganador?.Nombre ?? "Desconocido"}\n" +
                                       $"Participantes: {j1?.Nombre ?? "J1"} vs {j2?.Nombre ?? "J2"}\n\n" +
                                       $"La batalla consistio en 3 rondas automaticas.\n" +
                                       $"Consulta el historial de rondas para ver los detalles del combate.";

                        MessageBox.Show(mensaje, "Batalla Completada",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(resultado, "Exito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    // Actualizar datos y limpiar
                    CargarBatallas();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show(resultado, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento para limpiar todos los campos
        /// </summary>
        private void BtnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        /// <summary>
        /// Evento para volver al menu principal
        /// </summary>
        private void BtnVolver_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Limpia todos los campos del formulario
        /// </summary>
        private void LimpiarCampos()
        {
            txtIdBatalla.Clear();
            cmbJugador1.SelectedIndex = -1;
            cmbJugador2.SelectedIndex = -1;
            cmbEquipo1.Items.Clear();
            cmbEquipo2.Items.Clear();
            cmbEquipo1.SelectedIndex = -1;
            cmbEquipo2.SelectedIndex = -1;

            lblInfoJugador1.Text = "Seleccione un jugador";
            lblInfoJugador2.Text = "Seleccione un jugador";
            lblInfoEquipo1.Text = "Seleccione un equipo";
            lblInfoEquipo2.Text = "Seleccione un equipo";

            lblInfoJugador1.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfoJugador2.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfoEquipo1.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfoEquipo2.ForeColor = Color.FromArgb(100, 100, 100);

            txtIdBatalla.Focus();
        }

        /// <summary>
        /// Evento que se ejecuta al cargar el formulario
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            txtIdBatalla.KeyPress += ValidarSoloNumeros;
            txtIdBatalla.Focus();
        }

        /// <summary>
        /// Validar solo numeros en el campo ID
        /// </summary>
        private void ValidarSoloNumeros(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}