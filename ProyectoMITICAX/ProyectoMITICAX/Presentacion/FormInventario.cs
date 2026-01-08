/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 28/9/2025
 * Descripcion: Formulario para gestionar el inventario de criaturas de los jugadores
*/


using System;
using System.Drawing;
using System.Windows.Forms;
using ProyectoMITICAX.Entidades;
using ProyectoMITICAX.LogicaNegocio;

namespace ProyectoMITICAX.Presentacion
{
    /// <summary>
    /// Formulario para que los jugadores compren criaturas para su inventario
    /// </summary>
    public partial class FormInventario : Form
    {
        private InventarioJugadorLogica inventarioLogica;
        private JugadoresLogica jugadoresLogica;
        private CriaturasLogica criaturasLogica;

        private ComboBox cmbJugador, cmbCriatura;
        private TextBox txtCristalesTotales, txtCostoCriatura;
        private Button btnComprar, btnActualizar, btnVolver;
        private DataGridView dgvInventario;
        private Label lblInfoJugador, lblInfoCriatura;

        /// <summary>
        /// Constructor del formulario de inventario
        /// </summary>
        public FormInventario()
        {
            inventarioLogica = new InventarioJugadorLogica();
            jugadoresLogica = new JugadoresLogica();
            criaturasLogica = new CriaturasLogica();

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
            this.Text = "MITICAX - Inventario de Criaturas";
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
            // Título del formulario
            Label lblTitulo = new Label();
            lblTitulo.Text = "Tienda de Criaturas Misticas";
            lblTitulo.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(125, 134, 156);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(450, 15);

            // Panel de compra
            GroupBox gbCompra = new GroupBox();
            gbCompra.Text = "Comprar Criatura";
            gbCompra.Font = new Font("Arial", 10, FontStyle.Bold);
            gbCompra.Size = new Size(1150, 220);
            gbCompra.Location = new Point(20, 50);
            gbCompra.ForeColor = Color.FromArgb(70, 70, 70);

            CrearCamposCompra(gbCompra);

            // Panel de inventario
            GroupBox gbInventario = new GroupBox();
            gbInventario.Text = "Inventario de Criaturas";
            gbInventario.Font = new Font("Arial", 10, FontStyle.Bold);
            gbInventario.Size = new Size(1150, 400);
            gbInventario.Location = new Point(20, 290);
            gbInventario.ForeColor = Color.FromArgb(70, 70, 70);

            CrearDataGridView(gbInventario);

            // Boton volver
            btnVolver = new Button();
            btnVolver.Text = "Volver al Menu Principal";
            btnVolver.Location = new Point(this.ClientSize.Width - btnVolver.Width - 120, 10);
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
            this.Controls.Add(gbCompra);
            this.Controls.Add(gbInventario);
            this.Controls.Add(btnVolver);
        }

        /// <summary>
        /// Crea los campos para realizar compras
        /// </summary>
        private void CrearCamposCompra(GroupBox contenedor)
        {
            // Seleccion de jugador
            Label lblJugador = new Label();
            lblJugador.Text = "Seleccionar Jugador:";
            lblJugador.Location = new Point(30, 40);
            lblJugador.AutoSize = true;
            lblJugador.Font = new Font("Arial", 9);

            cmbJugador = new ComboBox();
            cmbJugador.Location = new Point(170, 37);
            cmbJugador.Size = new Size(200, 23);
            cmbJugador.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbJugador.SelectedIndexChanged += CmbJugador_SelectedIndexChanged;

            // Información del jugador
            lblInfoJugador = new Label();
            lblInfoJugador.Text = "Seleccione un jugador para ver sus cristales";
            lblInfoJugador.Location = new Point(390, 40);
            lblInfoJugador.Size = new Size(300, 20);
            lblInfoJugador.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfoJugador.Font = new Font("Arial", 9, FontStyle.Italic);

            // Cristales actuales
            Label lblCristales = new Label();
            lblCristales.Text = "Cristales Disponibles:";
            lblCristales.Location = new Point(30, 80);
            lblCristales.AutoSize = true;
            lblCristales.Font = new Font("Arial", 9);

            txtCristalesTotales = new TextBox();
            txtCristalesTotales.Location = new Point(170, 77);
            txtCristalesTotales.Size = new Size(100, 23);
            txtCristalesTotales.ReadOnly = true;
            txtCristalesTotales.BackColor = Color.FromArgb(240, 240, 240);

            // Selección de criatura
            Label lblCriatura = new Label();
            lblCriatura.Text = "Seleccionar Criatura:";
            lblCriatura.Location = new Point(30, 120);
            lblCriatura.AutoSize = true;
            lblCriatura.Font = new Font("Arial", 9);

            cmbCriatura = new ComboBox();
            cmbCriatura.Location = new Point(170, 117);
            cmbCriatura.Size = new Size(250, 23);
            cmbCriatura.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCriatura.SelectedIndexChanged += CmbCriatura_SelectedIndexChanged;

            // Costo de la criatura
            Label lblCosto = new Label();
            lblCosto.Text = "Costo:";
            lblCosto.Location = new Point(450, 120);
            lblCosto.AutoSize = true;
            lblCosto.Font = new Font("Arial", 9);

            txtCostoCriatura = new TextBox();
            txtCostoCriatura.Location = new Point(500, 117);
            txtCostoCriatura.Size = new Size(80, 23);
            txtCostoCriatura.ReadOnly = true;
            txtCostoCriatura.BackColor = Color.FromArgb(240, 240, 240);

            // Información de la criatura
            lblInfoCriatura = new Label();
            lblInfoCriatura.Text = "Seleccione una criatura para ver detalles";
            lblInfoCriatura.Location = new Point(30, 160);
            lblInfoCriatura.Size = new Size(600, 40);
            lblInfoCriatura.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfoCriatura.Font = new Font("Arial", 9, FontStyle.Italic);

            // Botones
            btnComprar = new Button();
            btnComprar.Text = "Comprar Criatura";
            btnComprar.Location = new Point(700, 115);
            btnComprar.Size = new Size(150, 35);
            btnComprar.BackColor = Color.FromArgb(144, 157, 139);
            btnComprar.ForeColor = Color.White;
            btnComprar.FlatStyle = FlatStyle.Flat;
            btnComprar.FlatAppearance.BorderSize = 0;
            btnComprar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnComprar.Click += BtnComprar_Click;

            btnActualizar = new Button();
            btnActualizar.Text = "Actualizar";
            btnActualizar.Location = new Point(870, 115);
            btnActualizar.Size = new Size(120, 35);
            btnActualizar.BackColor = Color.FromArgb(206, 209, 164);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnActualizar.Click += BtnActualizar_Click;

            // Agregar controles
            contenedor.Controls.Add(lblJugador);
            contenedor.Controls.Add(cmbJugador);
            contenedor.Controls.Add(lblInfoJugador);
            contenedor.Controls.Add(lblCristales);
            contenedor.Controls.Add(txtCristalesTotales);
            contenedor.Controls.Add(lblCriatura);
            contenedor.Controls.Add(cmbCriatura);
            contenedor.Controls.Add(lblCosto);
            contenedor.Controls.Add(txtCostoCriatura);
            contenedor.Controls.Add(lblInfoCriatura);
            contenedor.Controls.Add(btnComprar);
            contenedor.Controls.Add(btnActualizar);
        }

        /// <summary>
        /// Crea y configura el DataGridView para el inventario
        /// </summary>
        private void CrearDataGridView(GroupBox contenedor)
        {
            dgvInventario = new DataGridView();
            dgvInventario.Location = new Point(20, 30);
            dgvInventario.Size = new Size(1110, 350);
            dgvInventario.BackgroundColor = Color.White;
            dgvInventario.BorderStyle = BorderStyle.Fixed3D;
            dgvInventario.AllowUserToAddRows = false;
            dgvInventario.AllowUserToDeleteRows = false;
            dgvInventario.ReadOnly = true;
            dgvInventario.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventario.MultiSelect = false;
            dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Configurar columnas
            dgvInventario.ColumnCount = 6;
            dgvInventario.Columns[0].Name = "IdJugador";
            dgvInventario.Columns[0].HeaderText = "ID Jugador";
            dgvInventario.Columns[1].Name = "NombreJugador";
            dgvInventario.Columns[1].HeaderText = "Jugador";
            dgvInventario.Columns[2].Name = "IdCriatura";
            dgvInventario.Columns[2].HeaderText = "ID Criatura";
            dgvInventario.Columns[3].Name = "NombreCriatura";
            dgvInventario.Columns[3].HeaderText = "Criatura";
            dgvInventario.Columns[4].Name = "Poder";
            dgvInventario.Columns[4].HeaderText = "Poder Actual";
            dgvInventario.Columns[5].Name = "Resistencia";
            dgvInventario.Columns[5].HeaderText = "Resistencia Actual";

            // Estilos
            dgvInventario.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(156, 39, 176);
            dgvInventario.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvInventario.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dgvInventario.ColumnHeadersHeight = 35;

            contenedor.Controls.Add(dgvInventario);
        }

        /// <summary>
        /// Carga los datos iniciales en los ComboBox
        /// </summary>
        private void CargarDatos()
        {
            try
            {
                // Cargar jugadores
                cmbJugador.Items.Clear();
                JugadorEntidad[] jugadores = jugadoresLogica.ObtenerJugadores();
                foreach (JugadorEntidad jugador in jugadores)
                {
                    if (jugador != null)
                    {
                        cmbJugador.Items.Add($"{jugador.IdJugador} - {jugador.Nombre}");
                    }
                }

                // Cargar criaturas
                cmbCriatura.Items.Clear();
                CriaturasEntidad[] criaturas = criaturasLogica.ObtenerCriaturas();
                foreach (CriaturasEntidad criatura in criaturas)
                {
                    if (criatura != null)
                    {
                        cmbCriatura.Items.Add($"{criatura.IdCriatura} - {criatura.Nombre}");
                    }
                }

                // Cargar inventario
                CargarInventario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Carga el inventario en el DataGridView
        /// </summary>
        private void CargarInventario()
        {
            try
            {
                dgvInventario.Rows.Clear();
                InventarioJugadorEntidad[] inventario = inventarioLogica.ObtenerTodoElInventario();

                foreach (InventarioJugadorEntidad item in inventario)
                {
                    if (item != null)
                    {
                        // Obtener nombres para mostrar
                        JugadorEntidad jugador = jugadoresLogica.BuscarJugador(item.IdJugador);
                        CriaturasEntidad criatura = criaturasLogica.BuscarCriatura(item.IdCriatura);

                        string nombreJugador = jugador?.Nombre ?? "Desconocido";
                        string nombreCriatura = criatura?.Nombre ?? "Desconocida";

                        dgvInventario.Rows.Add(
                            item.IdJugador,
                            nombreJugador,
                            item.IdCriatura,
                            nombreCriatura,
                            item.Poder,
                            item.Resistencia
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar inventario: " + ex.Message, "Error",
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
                        txtCristalesTotales.Text = jugador.Cristales.ToString();
                        lblInfoJugador.Text = $"Nivel: {jugador.NivelDescripcion} | Batallas: {jugador.BatallasGanadas}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al seleccionar jugador: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento cuando se selecciona una criatura
        /// </summary>
        private void CmbCriatura_SelectedIndexChanged(object? sender, EventArgs e)
        {
            try
            {
                if (cmbCriatura.SelectedIndex >= 0)
                {
                    string seleccion = cmbCriatura.SelectedItem.ToString();
                    int idCriatura = int.Parse(seleccion.Split('-')[0].Trim());

                    CriaturasEntidad criatura = criaturasLogica.BuscarCriatura(idCriatura);
                    if (criatura != null)
                    {
                        txtCostoCriatura.Text = criatura.Costo.ToString();
                        lblInfoCriatura.Text = $"Tipo: {criatura.Tipo} | Nivel: {criatura.NivelDescripcion} | " +
                                             $"Poder: {criatura.Poder} | Resistencia: {criatura.Resistencia}";

                        // Verificar si el jugador puede comprarla
                        if (cmbJugador.SelectedIndex >= 0)
                        {
                            ValidarCompra();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al seleccionar criatura: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Valida si el jugador puede comprar la criatura seleccionada
        /// </summary>
        private void ValidarCompra()
        {
            try
            {
                if (cmbJugador.SelectedIndex >= 0 && cmbCriatura.SelectedIndex >= 0)
                {
                    string seleccionJugador = cmbJugador.SelectedItem.ToString();
                    string seleccionCriatura = cmbCriatura.SelectedItem.ToString();

                    int idJugador = int.Parse(seleccionJugador.Split('-')[0].Trim());
                    int idCriatura = int.Parse(seleccionCriatura.Split('-')[0].Trim());

                    JugadorEntidad jugador = jugadoresLogica.BuscarJugador(idJugador);
                    CriaturasEntidad criatura = criaturasLogica.BuscarCriatura(idCriatura);

                    if (jugador != null && criatura != null)
                    {
                        bool puedeComprar = jugador.Cristales >= criatura.Costo;
                        bool yaLaTiene = inventarioLogica.JugadorPoseeCriatura(idJugador, idCriatura);

                        if (yaLaTiene)
                        {
                            btnComprar.Enabled = false;
                            btnComprar.Text = "Ya la posee";
                            btnComprar.BackColor = Color.FromArgb(158, 158, 158);
                        }
                        else if (!puedeComprar)
                        {
                            btnComprar.Enabled = false;
                            btnComprar.Text = "Sin cristales";
                            btnComprar.BackColor = Color.FromArgb(244, 67, 54);
                        }
                        else
                        {
                            btnComprar.Enabled = true;
                            btnComprar.Text = "Comprar Criatura";
                            btnComprar.BackColor = Color.FromArgb(156, 39, 176);
                        }
                    }
                }
            }
            catch
            {
                
            }
        }

        /// <summary>
        /// Evento para comprar una criatura
        /// </summary>
        private void BtnComprar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbJugador.SelectedIndex < 0 || cmbCriatura.SelectedIndex < 0)
                {
                    MessageBox.Show("Debe seleccionar un jugador y una criatura.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string seleccionJugador = cmbJugador.SelectedItem.ToString();
                string seleccionCriatura = cmbCriatura.SelectedItem.ToString();

                int idJugador = int.Parse(seleccionJugador.Split('-')[0].Trim());
                int idCriatura = int.Parse(seleccionCriatura.Split('-')[0].Trim());

                // Realizar compra
                string resultado = inventarioLogica.ComprarCriatura(idJugador, idCriatura);

                if (resultado == "El registro se ha ingresado correctamente")
                {
                    MessageBox.Show("¡Criatura comprada exitosamente!", "Exito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Actualizar datos
                    CargarDatos();

                    // Limpiar selecciones
                    cmbJugador.SelectedIndex = -1;
                    cmbCriatura.SelectedIndex = -1;
                    txtCristalesTotales.Clear();
                    txtCostoCriatura.Clear();
                    lblInfoJugador.Text = "Seleccione un jugador para ver sus cristales";
                    lblInfoCriatura.Text = "Seleccione una criatura para ver detalles";
                }
                else
                {
                    MessageBox.Show(resultado, "Error en Compra",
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
        /// Evento para actualizar los datos
        /// </summary>
        private void BtnActualizar_Click(object? sender, EventArgs e)
        {
            CargarDatos();
            MessageBox.Show("Datos actualizados correctamente.", "Actualizacion",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Evento para volver al menu principal
        /// </summary>
        private void BtnVolver_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            cmbJugador.Focus();
        }
    }
}