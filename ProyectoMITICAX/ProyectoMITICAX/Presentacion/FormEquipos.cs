/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 28/9/2025
 * Descripcion: Formulario para gestionar equipos de criaturas
 */

using System;
using System.Drawing;
using System.Windows.Forms;
using ProyectoMITICAX.Entidades;
using ProyectoMITICAX.LogicaNegocio;

namespace ProyectoMITICAX.Presentacion
{
    /// <summary>
    /// Formulario para registrar y consultar equipos de criaturas
    /// </summary>
    public partial class FormEquipos : Form
    {
        private EquiposLogica equiposLogica;
        private JugadoresLogica jugadoresLogica;
        private InventarioJugadorLogica inventarioLogica;
        
        private TextBox txtIdEquipo;
        private ComboBox cmbJugador;
        private TextBox txtCriatura1, txtCriatura2, txtCriatura3;
        private Button btnRegistrar, btnLimpiar, btnVolver, btnVerInventario;
        private DataGridView dgvEquipos;
        private Label lblInfoJugador, lblInfoCriaturas;

        /// <summary>
        /// Constructor del formulario de equipos
        /// </summary>
        public FormEquipos()
        {
            InitializeComponent();
            
            equiposLogica = new EquiposLogica();
            jugadoresLogica = new JugadoresLogica();
            inventarioLogica = new InventarioJugadorLogica();
            
            ConfigurarFormulario();
            CrearControles();
            CargarDatos();
        }

        /// <summary>
        /// Configura la apariencia del formulario
        /// </summary>
        private void ConfigurarFormulario()
        {
            this.Text = "MITICAX - Gestion de Equipos";
            this.Size = new Size(1200, 750);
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
            lblTitulo.Text = "Gestion de Equipos de Criaturas";
            lblTitulo.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(197, 75, 44);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(420, 20);

            // Panel de registro
            GroupBox gbRegistro = new GroupBox();
            gbRegistro.Text = "Registrar Nuevo Equipo";
            gbRegistro.Font = new Font("Arial", 10, FontStyle.Bold);
            gbRegistro.Size = new Size(1150, 220);
            gbRegistro.Location = new Point(20, 60);
            gbRegistro.ForeColor = Color.FromArgb(70, 70, 70);

            // Panel de consulta
            GroupBox gbConsulta = new GroupBox();
            gbConsulta.Text = "Equipos Registrados";
            gbConsulta.Font = new Font("Arial", 10, FontStyle.Bold);
            gbConsulta.Size = new Size(1150, 410);
            gbConsulta.Location = new Point(20, 300);
            gbConsulta.ForeColor = Color.FromArgb(70, 70, 70);

            // Crear controles internos
            CrearCamposEntrada(gbRegistro);
            CrearDataGridView(gbConsulta);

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
            this.Controls.Add(gbRegistro);
            this.Controls.Add(gbConsulta);
            this.Controls.Add(btnVolver);
        }

        /// <summary>
        /// Crea los campos de entrada para registrar equipos
        /// </summary>
        private void CrearCamposEntrada(GroupBox contenedor)
        {
            // ID Equipo
            Label lblId = new Label();
            lblId.Text = "ID Equipo:";
            lblId.Location = new Point(50, 40);
            lblId.AutoSize = true;
            lblId.Font = new Font("Arial", 9);

            txtIdEquipo = new TextBox();
            txtIdEquipo.Location = new Point(150, 37);
            txtIdEquipo.Size = new Size(120, 23);

            // Jugador
            Label lblJugador = new Label();
            lblJugador.Text = "Jugador:";
            lblJugador.Location = new Point(300, 40);
            lblJugador.AutoSize = true;
            lblJugador.Font = new Font("Arial", 9);

            cmbJugador = new ComboBox();
            cmbJugador.Location = new Point(370, 37);
            cmbJugador.Size = new Size(250, 23);
            cmbJugador.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbJugador.SelectedIndexChanged += CmbJugador_SelectedIndexChanged;

            btnVerInventario = new Button();
            btnVerInventario.Text = "Ver Inventario";
            btnVerInventario.Location = new Point(640, 35);
            btnVerInventario.Size = new Size(120, 27);
            btnVerInventario.BackColor = Color.FromArgb(76, 175, 80);
            btnVerInventario.ForeColor = Color.White;
            btnVerInventario.FlatStyle = FlatStyle.Flat;
            btnVerInventario.FlatAppearance.BorderSize = 0;
            btnVerInventario.Font = new Font("Arial", 9, FontStyle.Bold);
            btnVerInventario.Click += BtnVerInventario_Click;

            // Informacion del jugador
            lblInfoJugador = new Label();
            lblInfoJugador.Text = "Seleccione un jugador para ver su informacion";
            lblInfoJugador.Location = new Point(50, 70);
            lblInfoJugador.Size = new Size(700, 20);
            lblInfoJugador.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfoJugador.Font = new Font("Arial", 9, FontStyle.Italic);

            // Titulo de criaturas
            Label lblTituloCriaturas = new Label();
            lblTituloCriaturas.Text = "Criaturas del Equipo (seleccione 3 criaturas diferentes):";
            lblTituloCriaturas.Location = new Point(50, 100);
            lblTituloCriaturas.AutoSize = true;
            lblTituloCriaturas.Font = new Font("Arial", 9, FontStyle.Bold);
            lblTituloCriaturas.ForeColor = Color.FromArgb(197, 75, 44);

            // Criatura 1
            Label lblCriatura1 = new Label();
            lblCriatura1.Text = "Criatura 1:";
            lblCriatura1.Location = new Point(50, 130);
            lblCriatura1.AutoSize = true;
            lblCriatura1.Font = new Font("Arial", 9);

            txtCriatura1 = new TextBox();
            txtCriatura1.Location = new Point(150, 127);
            txtCriatura1.Size = new Size(120, 23);

            // Criatura 2
            Label lblCriatura2 = new Label();
            lblCriatura2.Text = "Criatura 2:";
            lblCriatura2.Location = new Point(300, 130);
            lblCriatura2.AutoSize = true;
            lblCriatura2.Font = new Font("Arial", 9);

            txtCriatura2 = new TextBox();
            txtCriatura2.Location = new Point(400, 127);
            txtCriatura2.Size = new Size(120, 23);

            // Criatura 3
            Label lblCriatura3 = new Label();
            lblCriatura3.Text = "Criatura 3:";
            lblCriatura3.Location = new Point(550, 130);
            lblCriatura3.AutoSize = true;
            lblCriatura3.Font = new Font("Arial", 9);

            txtCriatura3 = new TextBox();
            txtCriatura3.Location = new Point(650, 127);
            txtCriatura3.Size = new Size(120, 23);

            // Informacion sobre criaturas
            lblInfoCriaturas = new Label();
            lblInfoCriaturas.Text = "Nota: El jugador debe poseer las criaturas en su inventario. No se pueden repetir criaturas en el equipo.";
            lblInfoCriaturas.Location = new Point(50, 160);
            lblInfoCriaturas.Size = new Size(700, 20);
            lblInfoCriaturas.ForeColor = Color.FromArgb(200, 100, 100);
            lblInfoCriaturas.Font = new Font("Arial", 9, FontStyle.Italic);

            // Botones de accion
            btnRegistrar = new Button();
            btnRegistrar.Text = "Registrar Equipo";
            btnRegistrar.Location = new Point(850, 115);
            btnRegistrar.Size = new Size(140, 45);
            btnRegistrar.BackColor = Color.FromArgb(197, 75, 44);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnRegistrar.Click += BtnRegistrar_Click;

            btnLimpiar = new Button();
            btnLimpiar.Text = "Limpiar Campos";
            btnLimpiar.Location = new Point(1010, 115);
            btnLimpiar.Size = new Size(130, 45);
            btnLimpiar.BackColor = Color.FromArgb(158, 158, 158);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnLimpiar.Click += BtnLimpiar_Click;

            // Agregar controles al contenedor
            contenedor.Controls.Add(lblId);
            contenedor.Controls.Add(txtIdEquipo);
            contenedor.Controls.Add(lblJugador);
            contenedor.Controls.Add(cmbJugador);
            contenedor.Controls.Add(btnVerInventario);
            contenedor.Controls.Add(lblInfoJugador);
            contenedor.Controls.Add(lblTituloCriaturas);
            contenedor.Controls.Add(lblCriatura1);
            contenedor.Controls.Add(txtCriatura1);
            contenedor.Controls.Add(lblCriatura2);
            contenedor.Controls.Add(txtCriatura2);
            contenedor.Controls.Add(lblCriatura3);
            contenedor.Controls.Add(txtCriatura3);
            contenedor.Controls.Add(lblInfoCriaturas);
            contenedor.Controls.Add(btnRegistrar);
            contenedor.Controls.Add(btnLimpiar);
        }

        /// <summary>
        /// Crea y configura el DataGridView para mostrar equipos
        /// </summary>
        private void CrearDataGridView(GroupBox contenedor)
        {
            dgvEquipos = new DataGridView();
            dgvEquipos.Location = new Point(20, 30);
            dgvEquipos.Size = new Size(1110, 360);
            dgvEquipos.BackgroundColor = Color.White;
            dgvEquipos.BorderStyle = BorderStyle.Fixed3D;
            dgvEquipos.AllowUserToAddRows = false;
            dgvEquipos.AllowUserToDeleteRows = false;
            dgvEquipos.ReadOnly = true;
            dgvEquipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipos.MultiSelect = false;
            dgvEquipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Configurar columnas
            dgvEquipos.ColumnCount = 6;
            dgvEquipos.Columns[0].Name = "IdEquipo";
            dgvEquipos.Columns[0].HeaderText = "ID Equipo";
            dgvEquipos.Columns[1].Name = "IdJugador";
            dgvEquipos.Columns[1].HeaderText = "ID Jugador";
            dgvEquipos.Columns[2].Name = "NombreJugador";
            dgvEquipos.Columns[2].HeaderText = "Jugador";
            dgvEquipos.Columns[3].Name = "Criatura1";
            dgvEquipos.Columns[3].HeaderText = "Criatura 1";
            dgvEquipos.Columns[4].Name = "Criatura2";
            dgvEquipos.Columns[4].HeaderText = "Criatura 2";
            dgvEquipos.Columns[5].Name = "Criatura3";
            dgvEquipos.Columns[5].HeaderText = "Criatura 3";

            // Estilos del header
            dgvEquipos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(255, 87, 34);
            dgvEquipos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEquipos.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dgvEquipos.ColumnHeadersHeight = 35;

            // Ancho de columnas
            dgvEquipos.Columns[0].FillWeight = 80;
            dgvEquipos.Columns[1].FillWeight = 80;
            dgvEquipos.Columns[2].FillWeight = 150;
            dgvEquipos.Columns[3].FillWeight = 100;
            dgvEquipos.Columns[4].FillWeight = 100;
            dgvEquipos.Columns[5].FillWeight = 100;

            contenedor.Controls.Add(dgvEquipos);
        }

        /// <summary>
        /// Carga los datos iniciales del formulario
        /// </summary>
        private void CargarDatos()
        {
            try
            {
                // Cargar jugadores en el ComboBox
                cmbJugador.Items.Clear();
                JugadorEntidad[] jugadores = jugadoresLogica.ObtenerJugadores();
                foreach (JugadorEntidad jugador in jugadores)
                {
                    if (jugador != null)
                    {
                        string item = $"{jugador.IdJugador} - {jugador.Nombre}";
                        cmbJugador.Items.Add(item);
                    }
                }

                // Cargar equipos en el DataGridView
                CargarEquipos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Carga los equipos registrados en el DataGridView
        /// </summary>
        private void CargarEquipos()
        {
            try
            {
                dgvEquipos.Rows.Clear();
                EquipoEntidad[] equipos = equiposLogica.ObtenerEquipos();

                foreach (EquipoEntidad equipo in equipos)
                {
                    if (equipo != null)
                    {
                        // Obtener nombre del jugador
                        JugadorEntidad jugador = jugadoresLogica.BuscarJugador(equipo.IdJugador);
                        string nombreJugador = jugador?.Nombre ?? "Desconocido";

                        dgvEquipos.Rows.Add(
                            equipo.IdEquipo,
                            equipo.IdJugador,
                            nombreJugador,
                            $"Criatura {equipo.IdCriatura1}",
                            $"Criatura {equipo.IdCriatura2}",
                            $"Criatura {equipo.IdCriatura3}"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar equipos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento cuando se selecciona un jugador
        /// </summary>
        private void CmbJugador_SelectedIndexChanged(object? sender, EventArgs e)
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
                        // Contar cuantas criaturas tiene en inventario
                        InventarioJugadorEntidad[] inventario = inventarioLogica.ObtenerInventarioPorJugador(idJugador);
                        int cantidadCriaturas = 0;
                        foreach (InventarioJugadorEntidad item in inventario)
                        {
                            if (item != null) cantidadCriaturas++;
                        }

                        // Contar cuantos equipos tiene
                        EquipoEntidad[] equipos = equiposLogica.ObtenerEquiposPorJugador(idJugador);
                        int cantidadEquipos = 0;
                        foreach (EquipoEntidad eq in equipos)
                        {
                            if (eq != null) cantidadEquipos++;
                        }

                        lblInfoJugador.Text = $"Nivel: {jugador.NivelDescripcion} | Criaturas en inventario: {cantidadCriaturas} | Equipos formados: {cantidadEquipos}";
                        lblInfoJugador.ForeColor = Color.FromArgb(33, 150, 243);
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
        /// Evento para ver el inventario del jugador seleccionado
        /// </summary>
        private void BtnVerInventario_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbJugador.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione un jugador para ver su inventario.", "Validacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string seleccion = cmbJugador.SelectedItem.ToString();
                int idJugador = int.Parse(seleccion.Split('-')[0].Trim());

                InventarioJugadorEntidad[] inventario = inventarioLogica.ObtenerInventarioPorJugador(idJugador);

                if (inventario.Length == 0)
                {
                    MessageBox.Show("Este jugador no tiene criaturas en su inventario.", "Inventario Vacio",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Construir mensaje con el inventario
                string mensaje = "INVENTARIO DE CRIATURAS:\n\n";
                foreach (InventarioJugadorEntidad item in inventario)
                {
                    if (item != null)
                    {
                        mensaje += $"ID: {item.IdCriatura} | Poder: {item.Poder} | Resistencia: {item.Resistencia}\n";
                    }
                }

                MessageBox.Show(mensaje, "Inventario del Jugador",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar inventario: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento para registrar un nuevo equipo
        /// </summary>
        private void BtnRegistrar_Click(object? sender, EventArgs e)
        {
            try
            {
                // Validar campos vacios
                if (string.IsNullOrWhiteSpace(txtIdEquipo.Text) ||
                    cmbJugador.SelectedIndex < 0 ||
                    string.IsNullOrWhiteSpace(txtCriatura1.Text) ||
                    string.IsNullOrWhiteSpace(txtCriatura2.Text) ||
                    string.IsNullOrWhiteSpace(txtCriatura3.Text))
                {
                    MessageBox.Show("Todos los campos son obligatorios.", "Validacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validar ID equipo
                if (!int.TryParse(txtIdEquipo.Text, out int idEquipo))
                {
                    MessageBox.Show("El ID del equipo debe ser un numero entero.", "Validacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validar IDs de criaturas
                if (!int.TryParse(txtCriatura1.Text, out int idCriatura1) ||
                    !int.TryParse(txtCriatura2.Text, out int idCriatura2) ||
                    !int.TryParse(txtCriatura3.Text, out int idCriatura3))
                {
                    MessageBox.Show("Los IDs de las criaturas deben ser numeros enteros.", "Validacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Extraer ID del jugador
                string seleccion = cmbJugador.SelectedItem.ToString();
                int idJugador = int.Parse(seleccion.Split('-')[0].Trim());

                // Crear objeto equipo
                EquipoEntidad equipo = new EquipoEntidad
                {
                    IdEquipo = idEquipo,
                    IdJugador = idJugador,
                    IdCriatura1 = idCriatura1,
                    IdCriatura2 = idCriatura2,
                    IdCriatura3 = idCriatura3
                };

                // Registrar equipo
                string resultado = equiposLogica.RegistrarEquipo(equipo);

                if (resultado == "El equipo se ha ingresado correctamente")
                {
                    MessageBox.Show(resultado, "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarEquipos();
                    
                    // Actualizar info del jugador
                    CmbJugador_SelectedIndexChanged(null, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            txtIdEquipo.Clear();
            cmbJugador.SelectedIndex = -1;
            txtCriatura1.Clear();
            txtCriatura2.Clear();
            txtCriatura3.Clear();
            
            lblInfoJugador.Text = "Seleccione un jugador para ver su informacion";
            lblInfoJugador.ForeColor = Color.FromArgb(100, 100, 100);
            
            txtIdEquipo.Focus();
        }

        /// <summary>
        /// Evento que se ejecuta al cargar el formulario
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            
            // Validar solo numeros en campos
            txtIdEquipo.KeyPress += ValidarSoloNumeros;
            txtCriatura1.KeyPress += ValidarSoloNumeros;
            txtCriatura2.KeyPress += ValidarSoloNumeros;
            txtCriatura3.KeyPress += ValidarSoloNumeros;
            
            txtIdEquipo.Focus();
        }

        /// <summary>
        /// Validar solo numeros en el campo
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