/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 28/9/2025
 * Descripcion: Formulario para gestionar jugadores del sistema
*/

using System;
using System.Drawing;
using System.Windows.Forms;
using ProyectoMITICAX.Entidades;
using ProyectoMITICAX.LogicaNegocio;

namespace ProyectoMITICAX.Presentacion
{
    /// <summary>
    /// Formulario para registrar y consultar jugadores del sistema
    /// </summary>
    public partial class FormJugadores : Form
    {
        private JugadoresLogica jugadoresLogica;
        private TextBox txtIdJugador, txtNombre;
        private DateTimePicker dtpFechaNacimiento;
        private Button btnRegistrar, btnLimpiar, btnVolver;
        private DataGridView dgvJugadores;

        /// <summary>
        /// Constructor del formulario de jugadores
        /// </summary>
        public FormJugadores()
        {
            jugadoresLogica = new JugadoresLogica();
            InitializeComponent();
            ConfigurarFormulario();
            CrearControles();
            CargarDatos();
        }

        /// <summary>
        /// Configura la apariencia del formulario
        /// </summary>
        private void ConfigurarFormulario()
        {
            this.Text = "MITICAX - Gestion de Jugadores";
            this.Size = new Size(1100, 700);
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
            // Título del formulario
            Label lblTitulo = new Label();
            lblTitulo.Text = "Gestion de Jugadores";
            lblTitulo.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(25, 25, 112);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(450, 20);

            // Panel de registro
            GroupBox gbRegistro = new GroupBox();
            gbRegistro.Text = "Registrar Nuevo Jugador";
            gbRegistro.Font = new Font("Arial", 10, FontStyle.Bold);
            gbRegistro.Size = new Size(1050, 180);
            gbRegistro.Location = new Point(20, 60);
            gbRegistro.ForeColor = Color.FromArgb(70, 70, 70);

            // Campos de entrada
            CrearCamposEntrada(gbRegistro);

            // Panel de consulta
            GroupBox gbConsulta = new GroupBox();
            gbConsulta.Text = "Jugadores Registrados";
            gbConsulta.Font = new Font("Arial", 10, FontStyle.Bold);
            gbConsulta.Size = new Size(1050, 400);
            gbConsulta.Location = new Point(20, 260);
            gbConsulta.ForeColor = Color.FromArgb(70, 70, 70);

            // DataGridView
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
        /// Crea los campos de entrada para registrar jugadores
        /// </summary>
        private void CrearCamposEntrada(GroupBox contenedor)
        {
            // ID Jugador
            Label lblId = new Label();
            lblId.Text = "ID Jugador:";
            lblId.Location = new Point(50, 40);
            lblId.AutoSize = true;
            lblId.Font = new Font("Arial", 9);

            txtIdJugador = new TextBox();
            txtIdJugador.Location = new Point(150, 37);
            txtIdJugador.Size = new Size(120, 23);

            // Nombre
            Label lblNombre = new Label();
            lblNombre.Text = "Nombre:";
            lblNombre.Location = new Point(300, 40);
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Arial", 9);

            txtNombre = new TextBox();
            txtNombre.Location = new Point(370, 37);
            txtNombre.Size = new Size(200, 23);

            // Fecha de Nacimiento
            Label lblFecha = new Label();
            lblFecha.Text = "Fecha de Nacimiento:";
            lblFecha.Location = new Point(600, 40);
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Arial", 9);

            dtpFechaNacimiento = new DateTimePicker();
            dtpFechaNacimiento.Location = new Point(730, 37);
            dtpFechaNacimiento.Size = new Size(200, 23);
            dtpFechaNacimiento.Format = DateTimePickerFormat.Short;
            dtpFechaNacimiento.Value = DateTime.Now.AddYears(-15);

            // Información sobre valores iniciales
            Label lblInfo = new Label();
            lblInfo.Text = "Informacion: Todo jugador inicia como Novato (Nivel 1) con 100 cristales y 0 batallas ganadas.";
            lblInfo.Location = new Point(50, 80);
            lblInfo.Size = new Size(800, 20);
            lblInfo.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfo.Font = new Font("Arial", 9, FontStyle.Italic);

            // Información sobre edad
            Label lblInfoEdad = new Label();
            lblInfoEdad.Text = "Nota: El jugador debe tener mas de 10 años para registrarse.";
            lblInfoEdad.Location = new Point(50, 105);
            lblInfoEdad.Size = new Size(400, 20);
            lblInfoEdad.ForeColor = Color.FromArgb(200, 100, 100);
            lblInfoEdad.Font = new Font("Arial", 9, FontStyle.Italic);

            // Botones de accion
            btnRegistrar = new Button();
            btnRegistrar.Text = "Registrar Jugador";
            btnRegistrar.Location = new Point(650, 100);
            btnRegistrar.Size = new Size(140, 40);
            btnRegistrar.BackColor = Color.FromArgb(33, 150, 243);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnRegistrar.Click += BtnRegistrar_Click;

            btnLimpiar = new Button();
            btnLimpiar.Text = "Limpiar Campos";
            btnLimpiar.Location = new Point(810, 100);
            btnLimpiar.Size = new Size(130, 40);
            btnLimpiar.BackColor = Color.FromArgb(158, 158, 158);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnLimpiar.Click += BtnLimpiar_Click;

            // Agregar controles al contenedor
            contenedor.Controls.Add(lblId);
            contenedor.Controls.Add(txtIdJugador);
            contenedor.Controls.Add(lblNombre);
            contenedor.Controls.Add(txtNombre);
            contenedor.Controls.Add(lblFecha);
            contenedor.Controls.Add(dtpFechaNacimiento);
            contenedor.Controls.Add(lblInfo);
            contenedor.Controls.Add(lblInfoEdad);
            contenedor.Controls.Add(btnRegistrar);
            contenedor.Controls.Add(btnLimpiar);
        }

        /// <summary>
        /// Crea y configura el DataGridView para mostrar jugadores
        /// </summary>
        private void CrearDataGridView(GroupBox contenedor)
        {
            dgvJugadores = new DataGridView();
            dgvJugadores.Location = new Point(20, 30);
            dgvJugadores.Size = new Size(1010, 350);
            dgvJugadores.BackgroundColor = Color.White;
            dgvJugadores.BorderStyle = BorderStyle.Fixed3D;
            dgvJugadores.AllowUserToAddRows = false;
            dgvJugadores.AllowUserToDeleteRows = false;
            dgvJugadores.ReadOnly = true;
            dgvJugadores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvJugadores.MultiSelect = false;
            dgvJugadores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Configurar columnas - Todas las propiedades de la entidad Jugador (6 columnas)
            dgvJugadores.ColumnCount = 6;
            dgvJugadores.Columns[0].Name = "ID";
            dgvJugadores.Columns[0].HeaderText = "ID Jugador";
            dgvJugadores.Columns[1].Name = "Nombre";
            dgvJugadores.Columns[1].HeaderText = "Nombre";
            dgvJugadores.Columns[2].Name = "FechaNacimiento";
            dgvJugadores.Columns[2].HeaderText = "Fecha Nacimiento";
            dgvJugadores.Columns[3].Name = "Nivel";
            dgvJugadores.Columns[3].HeaderText = "Nivel";
            dgvJugadores.Columns[4].Name = "Cristales";
            dgvJugadores.Columns[4].HeaderText = "Cristales";
            dgvJugadores.Columns[5].Name = "BatallasGanadas";
            dgvJugadores.Columns[5].HeaderText = "Batallas Ganadas";

            // Estilos del header //TODO
            dgvJugadores.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 150, 243);
            dgvJugadores.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvJugadores.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dgvJugadores.ColumnHeadersHeight = 35;

            contenedor.Controls.Add(dgvJugadores);
        }

        /// <summary>
        /// Carga los datos existentes en el DataGridView
        /// </summary>
        private void CargarDatos()
        {
            try
            {
                dgvJugadores.Rows.Clear();
                JugadorEntidad[] jugadores = jugadoresLogica.ObtenerJugadores();

                foreach (JugadorEntidad jugador in jugadores)
                {
                    if (jugador != null)
                    {
                        dgvJugadores.Rows.Add(
                            jugador.IdJugador,
                            jugador.Nombre,
                            jugador.FechaNacimiento.ToShortDateString(),
                            jugador.NivelDescripcion,
                            jugador.Cristales,
                            jugador.BatallasGanadas
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento para registrar un nuevo jugador
        /// </summary>
        private void BtnRegistrar_Click(object? sender, EventArgs e)
        {
            try
            {
                // Validar campos vacios
                if (string.IsNullOrWhiteSpace(txtIdJugador.Text) ||
                    string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Todos los campos son obligatorios.", "Validacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validar ID numerico
                if (!int.TryParse(txtIdJugador.Text, out int idJugador))
                {
                    MessageBox.Show("El ID del jugador debe ser un numero entero.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Crear objeto jugador
                JugadorEntidad jugador = new JugadorEntidad
                {
                    IdJugador = idJugador,
                    Nombre = txtNombre.Text.Trim(),
                    FechaNacimiento = dtpFechaNacimiento.Value
                };

                // Registrar jugador
                string resultado = jugadoresLogica.RegistrarJugador(jugador);

                if (resultado == "El registro se ha ingresado correctamente")
                {
                    MessageBox.Show(resultado, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarDatos();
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
            txtIdJugador.Clear();
            txtNombre.Clear();
            dtpFechaNacimiento.Value = DateTime.Now.AddYears(-15);
            txtIdJugador.Focus();
        }

        /// <summary>
        /// Evento que se ejecuta al cargar el formulario
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            txtIdJugador.KeyPress += ValidarSoloNumeros;
            dtpFechaNacimiento.ValueChanged += MostrarEdadActual;
            txtIdJugador.Focus();
        }

        /// <summary>
        /// Validar solo números en el campo ID
        /// </summary>
        private void ValidarSoloNumeros(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Muestra la edad actual basada en la fecha seleccionada
        /// </summary>
        private void MostrarEdadActual(object? sender, EventArgs e)
        {
            try
            {
                // Validar edad (mas de 10 años)
                DateTime fechaSeleccionada = dtpFechaNacimiento.Value;
                int edad = DateTime.Now.Year - fechaSeleccionada.Year;
                if (DateTime.Now.DayOfYear < fechaSeleccionada.DayOfYear)
                    edad--;

                ToolTip tooltip = new ToolTip();
                string mensaje = $"Edad actual: {edad} años";
                if (edad <= 10)
                    mensaje += " (No valido - debe ser mayor a 10 años)";

                tooltip.SetToolTip(dtpFechaNacimiento, mensaje);
            }
            catch
            {
               
            }
        }
    }
}