/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 28/9/2025
 * Descripcion: Formulario para gestionar criaturas del sistema
*/

using System;
using System.Drawing;
using System.Windows.Forms;
using ProyectoMITICAX.Entidades;
using ProyectoMITICAX.LogicaNegocio;

namespace ProyectoMITICAX.Presentacion
{
    /// <summary>
    /// Formulario para registrar y consultar criaturas del sistema
    /// </summary>
    public partial class FormCriaturas : Form
    {
        private CriaturasLogica criaturasLogica;
        private TextBox txtIdCriatura, txtNombre, txtPoder, txtResistencia, txtCosto;
        private ComboBox cmbTipo, cmbNivel;
        private Button btnRegistrar, btnLimpiar, btnVolver;
        private DataGridView dgvCriaturas;

        /// <summary>
        /// Constructor del formulario de criaturas
        /// </summary>
        public FormCriaturas()
        {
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
            this.Text = "MITICAX - Gestion de Criaturas";
            this.Size = new Size(1100, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 248, 255);
        }

        /// <summary>
        /// Crea todos los controles del formulario
        /// </summary>
        private void CrearControles()
        {
            // Titulo del formulario
            Label lblTitulo = new Label();
            lblTitulo.Text = "Gestion de Criaturas Misticas";
            lblTitulo.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(25, 25, 112);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(400, 20);

            // Panel de registro
            GroupBox gbRegistro = new GroupBox();
            gbRegistro.Text = "Registrar Nueva Criatura";
            gbRegistro.Font = new Font("Arial", 10, FontStyle.Bold);
            gbRegistro.Size = new Size(1050, 200);
            gbRegistro.Location = new Point(20, 60);
            gbRegistro.ForeColor = Color.FromArgb(70, 70, 70);

            // Campos de entrada
            CrearCamposEntrada(gbRegistro);

            // Panel de consulta
            GroupBox gbConsulta = new GroupBox();
            gbConsulta.Text = "Criaturas Registradas";
            gbConsulta.Font = new Font("Arial", 10, FontStyle.Bold);
            gbConsulta.Size = new Size(1050, 380);
            gbConsulta.Location = new Point(20, 280);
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
        /// Crea los campos de entrada para registrar criaturas
        /// </summary>
        private void CrearCamposEntrada(GroupBox contenedor)
        {
            // ID Criatura
            Label lblId = new Label();
            lblId.Text = "ID Criatura:";
            lblId.Location = new Point(30, 40);
            lblId.AutoSize = true;

            txtIdCriatura = new TextBox();
            txtIdCriatura.Location = new Point(130, 37);
            txtIdCriatura.Size = new Size(100, 23);

            // Nombre
            Label lblNombre = new Label();
            lblNombre.Text = "Nombre:";
            lblNombre.Location = new Point(260, 40);
            lblNombre.AutoSize = true;

            txtNombre = new TextBox();
            txtNombre.Location = new Point(330, 37);
            txtNombre.Size = new Size(150, 23);

            // Tipo
            Label lblTipo = new Label();
            lblTipo.Text = "Tipo:";
            lblTipo.Location = new Point(500, 40);
            lblTipo.AutoSize = true;

            cmbTipo = new ComboBox();
            cmbTipo.Location = new Point(550, 37);
            cmbTipo.Size = new Size(120, 23);
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Items.AddRange(new string[] { "Agua", "Tierra", "Aire", "Fuego" });

            // Nivel
            Label lblNivel = new Label();
            lblNivel.Text = "Nivel:";
            lblNivel.Location = new Point(700, 40);
            lblNivel.AutoSize = true;

            cmbNivel = new ComboBox();
            cmbNivel.Location = new Point(750, 37);
            cmbNivel.Size = new Size(120, 23);
            cmbNivel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNivel.Items.AddRange(new string[] { "1-Iniciado", "2-Aprendiz", "3-Estudiante", "4-Avanzado", "5-Maestro" });
            cmbNivel.SelectedIndexChanged += CmbNivel_SelectedIndexChanged;

            // Poder
            Label lblPoder = new Label();
            lblPoder.Text = "Poder:";
            lblPoder.Location = new Point(30, 90);
            lblPoder.AutoSize = true;

            txtPoder = new TextBox();
            txtPoder.Location = new Point(130, 87);
            txtPoder.Size = new Size(100, 23);

            // Resistencia
            Label lblResistencia = new Label();
            lblResistencia.Text = "Resistencia:";
            lblResistencia.Location = new Point(260, 90);
            lblResistencia.AutoSize = true;

            txtResistencia = new TextBox();
            txtResistencia.Location = new Point(360, 87);
            txtResistencia.Size = new Size(100, 23);

            // Costo
            Label lblCosto = new Label();
            lblCosto.Text = "Costo (Cristales):";
            lblCosto.Location = new Point(470, 90);
            lblCosto.AutoSize = true;

            txtCosto = new TextBox();
            txtCosto.Location = new Point(600, 87);
            txtCosto.Size = new Size(100, 23);

            // Informacion de rangos
            Label lblInfo = new Label();
            lblInfo.Text = "Rangos de Costo: Iniciado: Menor a 100, Aprendiz: Entre 100 y 299, Estudiante: Entre 300 y 599, Avanzado: Entre 600 y 1199, Maestro: Mayor o igual a 1200";
            lblInfo.Location = new Point(30, 130);
            lblInfo.ForeColor = Color.FromArgb(100, 100, 100);
            lblInfo.Font = new Font("Arial", 8);
            lblInfo.AutoSize = true;

            // Botones de accion
            btnRegistrar = new Button();
            btnRegistrar.Text = "Registrar Criatura";
            btnRegistrar.Location = new Point(720, 87);
            btnRegistrar.Size = new Size(130, 35);
            btnRegistrar.BackColor = Color.FromArgb(46, 125, 50);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.Font = new Font("Arial", 9, FontStyle.Bold);
            btnRegistrar.Click += BtnRegistrar_Click;

            btnLimpiar = new Button();
            btnLimpiar.Text = "Limpiar Campos";
            btnLimpiar.Location = new Point(870, 87);
            btnLimpiar.Size = new Size(120, 35);
            btnLimpiar.BackColor = Color.FromArgb(158, 158, 158);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Font = new Font("Arial", 9, FontStyle.Bold);
            btnLimpiar.Click += BtnLimpiar_Click;

            // Agregar controles al contenedor
            contenedor.Controls.Add(lblId);
            contenedor.Controls.Add(txtIdCriatura);
            contenedor.Controls.Add(lblNombre);
            contenedor.Controls.Add(txtNombre);
            contenedor.Controls.Add(lblTipo);
            contenedor.Controls.Add(cmbTipo);
            contenedor.Controls.Add(lblNivel);
            contenedor.Controls.Add(cmbNivel);
            contenedor.Controls.Add(lblPoder);
            contenedor.Controls.Add(txtPoder);
            contenedor.Controls.Add(lblResistencia);
            contenedor.Controls.Add(txtResistencia);
            contenedor.Controls.Add(lblCosto);
            contenedor.Controls.Add(txtCosto);
            contenedor.Controls.Add(lblInfo);
            contenedor.Controls.Add(btnRegistrar);
            contenedor.Controls.Add(btnLimpiar);
        }

        /// <summary>
        /// Crea y configura el DataGridView para mostrar criaturas
        /// </summary>
        private void CrearDataGridView(GroupBox contenedor)
        {
            dgvCriaturas = new DataGridView();
            dgvCriaturas.Location = new Point(20, 30);
            dgvCriaturas.Size = new Size(1010, 330);
            dgvCriaturas.BackgroundColor = Color.White;
            dgvCriaturas.BorderStyle = BorderStyle.Fixed3D;
            dgvCriaturas.AllowUserToAddRows = false;
            dgvCriaturas.AllowUserToDeleteRows = false;
            dgvCriaturas.ReadOnly = true;
            dgvCriaturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCriaturas.MultiSelect = false;
            dgvCriaturas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Configurar columnas
            dgvCriaturas.ColumnCount = 7;
            dgvCriaturas.Columns[0].Name = "ID";
            dgvCriaturas.Columns[0].HeaderText = "ID Criatura";
            dgvCriaturas.Columns[1].Name = "Nombre";
            dgvCriaturas.Columns[1].HeaderText = "Nombre";
            dgvCriaturas.Columns[2].Name = "Tipo";
            dgvCriaturas.Columns[2].HeaderText = "Tipo";
            dgvCriaturas.Columns[3].Name = "Nivel";
            dgvCriaturas.Columns[3].HeaderText = "Nivel";
            dgvCriaturas.Columns[4].Name = "Poder";
            dgvCriaturas.Columns[4].HeaderText = "Poder";
            dgvCriaturas.Columns[5].Name = "Resistencia";
            dgvCriaturas.Columns[5].HeaderText = "Resistencia";
            dgvCriaturas.Columns[6].Name = "Costo";
            dgvCriaturas.Columns[6].HeaderText = "Costo (Cristales)";

            // Estilos del header
            dgvCriaturas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(46, 125, 50);
            dgvCriaturas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCriaturas.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dgvCriaturas.ColumnHeadersHeight = 35;

            contenedor.Controls.Add(dgvCriaturas);
        }

        /// <summary>
        /// Carga los datos existentes en el DataGridView
        /// </summary>
        private void CargarDatos()
        {
            try
            {
                dgvCriaturas.Rows.Clear();
                CriaturasEntidad[] criaturas = criaturasLogica.ObtenerCriaturas();

                foreach (CriaturasEntidad criatura in criaturas)
                {
                    if (criatura != null)
                    {
                        dgvCriaturas.Rows.Add(
                            criatura.IdCriatura,
                            criatura.Nombre,
                            criatura.Tipo,
                            criatura.NivelDescripcion, // Mostrar descripcion en lugar del numero
                            criatura.Poder,
                            criatura.Resistencia,
                            criatura.Costo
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

        #region Eventos

        /// <summary>
        /// Evento para registrar una nueva criatura
        /// </summary>
        private void BtnRegistrar_Click(object? sender, EventArgs e)
        {
            try
            {
                // Validar campos vacios
                if (string.IsNullOrWhiteSpace(txtIdCriatura.Text) ||
                    string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    cmbTipo.SelectedIndex == -1 ||
                    cmbNivel.SelectedIndex == -1 ||
                    string.IsNullOrWhiteSpace(txtPoder.Text) ||
                    string.IsNullOrWhiteSpace(txtResistencia.Text) ||
                    string.IsNullOrWhiteSpace(txtCosto.Text))
                {
                    MessageBox.Show("Todos los campos son obligatorios.", "Validacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validar datos numericos
                if (!int.TryParse(txtIdCriatura.Text, out int idCriatura) ||
                    !int.TryParse(txtPoder.Text, out int poder) ||
                    !int.TryParse(txtResistencia.Text, out int resistencia) ||
                    !int.TryParse(txtCosto.Text, out int costo))
                {
                    MessageBox.Show("Los campos ID, Poder, Resistencia y Costo deben ser numeros enteros.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Crear objeto criatura
                CriaturasEntidad criatura = new CriaturasEntidad
                {
                    IdCriatura = idCriatura,
                    Nombre = txtNombre.Text.Trim(),
                    Tipo = cmbTipo.SelectedItem.ToString(),
                    Nivel = cmbNivel.SelectedIndex + 1, // Convertir indice a nivel (1-5)
                    Poder = poder,
                    Resistencia = resistencia,
                    Costo = costo
                };

                // Registrar criatura usando logica de negocio
                string resultado = criaturasLogica.RegistrarCriatura(criatura);

                if (resultado == "El registro se ha ingresado correctamente")
                {
                    MessageBox.Show(resultado, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarDatos(); // Actualizar DataGridView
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
        /// Evento cuando cambia el nivel seleccionado
        /// </summary>
        private void CmbNivel_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbNivel.SelectedIndex >= 0)
            {
                string rangoSugerido = (cmbNivel.SelectedIndex + 1) switch
                {
                    1 => "Rango sugerido: < 100 cristales",
                    2 => "Rango sugerido: 100-299 cristales",
                    3 => "Rango sugerido: 300-599 cristales",
                    4 => "Rango sugerido: 600-1199 cristales",
                    5 => "Rango sugerido: ≥ 1200 cristales",
                    _ => ""
                };

                ToolTip tooltip = new ToolTip();
                tooltip.SetToolTip(txtCosto, rangoSugerido);
            }
        }

        /// <summary>
        /// Evento para volver al menu principal
        /// </summary>
        private void BtnVolver_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        /// <summary>
        /// Limpia todos los campos del formulario
        /// </summary>
        private void LimpiarCampos()
        {
            txtIdCriatura.Clear();
            txtNombre.Clear();
            cmbTipo.SelectedIndex = -1;
            cmbNivel.SelectedIndex = -1;
            txtPoder.Clear();
            txtResistencia.Clear();
            txtCosto.Clear();
            txtIdCriatura.Focus();
        }

        /// <summary>
        /// Configuracion adicional del formulario despues de la carga
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Validar solo numeros en campos numericos
            txtIdCriatura.KeyPress += ValidarSoloNumeros;
            txtPoder.KeyPress += ValidarSoloNumeros;
            txtResistencia.KeyPress += ValidarSoloNumeros;
            txtCosto.KeyPress += ValidarSoloNumeros;

            txtIdCriatura.Focus();
        }

        /// <summary>
        /// Validar solo numeros en campos numericos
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