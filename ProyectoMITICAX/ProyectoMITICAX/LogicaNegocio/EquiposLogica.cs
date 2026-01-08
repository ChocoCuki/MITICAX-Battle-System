/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 26/9/2025
 * Descripcion: Clase de logica de negocio para gestionar los equipos de las criaturas
 */

using ProyectoMITICAX.Entidades;
using ProyectoMITICAX.AccesoDatos;
using System;

namespace ProyectoMITICAX.LogicaNegocio
{
    /// <summary>
    /// Clase de logica de negocio para gestionar las operaciones y validaciones de equipos
    /// Maneja la creacion, validación y consulta de equipos de criaturas
    /// </summary>
    public class EquiposLogica
    {
        private EquiposDatos equiposDatos;
        private JugadoresLogica jugadoresLogica;
        private InventarioJugadorLogica inventarioLogica;

        /// <summary>
        /// Constructor que inicializa las capas de acceso a datos y logica relacionadas
        /// </summary>
        public EquiposLogica()
        {
            equiposDatos = new EquiposDatos();
            jugadoresLogica = new JugadoresLogica();
            inventarioLogica = new InventarioJugadorLogica();
        }

        /// <summary>
        /// Registra un nuevo equipo aplicando todas las validaciones de negocio
        /// </summary>
        /// <param name="equipo">Equipo a registrar</param>
        /// <returns>Mensaje de resultado de la operacion</returns>
        public string RegistrarEquipo(EquipoEntidad equipo)
        {
            try
            {
                // Validar que todos los campos esten completos
                string validacion = ValidarDatosEquipo(equipo);
                if (validacion != "OK")
                {
                    return validacion;
                }

                // Validar que no exista el ID de equipo
                if (equiposDatos.ExisteEquipo(equipo.IdEquipo))
                {
                    return "Error: Ya existe un equipo con ese ID.";
                }

                // Validar que el jugador existe
                if (!jugadoresLogica.ExisteJugador(equipo.IdJugador))
                {
                    return "Error: El ID de ese jugador no existe.";
                }

                // Validar que el jugador posea todas las criaturas
                string validacionCriaturas = ValidarPosesionCriaturas(equipo);
                if (validacionCriaturas != "OK")
                {
                    return validacionCriaturas;
                }

                // Validar que no haya criaturas repetidas en el equipo
                if (!ValidarCriaturasUnicas(equipo))
                {
                    return "Error: No se pueden repetir criaturas en el mismo equipo.";
                }

                // Verificar si hay espacio en el arreglo
                if (equiposDatos.ArregloLleno())
                {
                    return "No se pueden ingresar mas registros";
                }

                // Agregar el equipo
                if (equiposDatos.AgregarEquipo(equipo, out string mensaje))
                {
                    return "El equipo se ha ingresado correctamente";
                }
                else
                {
                    return "Error: No se pudo agregar el equipo.";
                }
            }
            catch (Exception ex)
            {
                return "Error inesperado: " + ex.Message;
            }
        }

        /// <summary>
        /// Valida todos los datos basicos de un equipo
        /// </summary>
        /// <param name="equipo">Equipo a validar</param>
        /// <returns>"OK" si es valido, mensaje de error si no</returns>
        private string ValidarDatosEquipo(EquipoEntidad equipo)
        {
            if (equipo == null)
                return "Error: Los datos del equipo son requeridos.";

            if (equipo.IdEquipo <= 0)
                return "Error: El ID del equipo debe ser mayor a cero.";

            if (equipo.IdJugador <= 0)
                return "Error: El ID del jugador debe ser mayor a cero.";

            if (equipo.IdCriatura1 <= 0)
                return "Error: El ID de la primera criatura debe ser mayor a cero.";

            if (equipo.IdCriatura2 <= 0)
                return "Error: El ID de la segunda criatura debe ser mayor a cero.";

            if (equipo.IdCriatura3 <= 0)
                return "Error: El ID de la tercera criatura debe ser mayor a cero.";

            return "OK";
        }

        /// <summary>
        /// Valida que el jugador posea todas las criaturas del equipo
        /// </summary>
        /// <param name="equipo">Equipo a validar</param>
        /// <returns>"OK" si posee todas, mensaje de error si no</returns>
        private string ValidarPosesionCriaturas(EquipoEntidad equipo)
        {
            if (!inventarioLogica.JugadorPoseeCriatura(equipo.IdJugador, equipo.IdCriatura1))
            {
                return "Error: El jugador no posee esa criatura.";
            }

            if (!inventarioLogica.JugadorPoseeCriatura(equipo.IdJugador, equipo.IdCriatura2))
            {
                return "Error: El jugador no posee esa criatura.";
            }

            if (!inventarioLogica.JugadorPoseeCriatura(equipo.IdJugador, equipo.IdCriatura3))
            {
                return "Error: El jugador no posee esa criatura.";
            }

            return "OK";
        }

        /// <summary>
        /// Valida que no haya criaturas repetidas en el equipo
        /// </summary>
        /// <param name="equipo">Equipo a validar</param>
        /// <returns>True si todas son unicas, False si hay repetidas</returns>
        private bool ValidarCriaturasUnicas(EquipoEntidad equipo)
        {
            return equipo.IdCriatura1 != equipo.IdCriatura2 &&
                   equipo.IdCriatura1 != equipo.IdCriatura3 &&
                   equipo.IdCriatura2 != equipo.IdCriatura3;
        }

        /// <summary>
        /// Obtiene todos los equipos registrados
        /// </summary>
        /// <returns>Arreglo de equipos registrados</returns>
        public EquipoEntidad[] ObtenerEquipos()
        {
            return equiposDatos.ObtenerEquiposRegistrados();
        }

        /// <summary>
        /// Obtiene los equipos de un jugador especifico
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <returns>Arreglo con los equipos del jugador</returns>
        public EquipoEntidad[] ObtenerEquiposPorJugador(int idJugador)
        {
            return equiposDatos.ObtenerEquiposPorJugador(idJugador);
        }

        /// <summary>
        /// Busca un equipo por su ID
        /// </summary>
        /// <param name="idEquipo">ID del equipo</param>
        /// <returns>Equipo encontrado o null</returns>
        public EquipoEntidad BuscarEquipo(int idEquipo)
        {
            return equiposDatos.BuscarEquipoPorId(idEquipo);
        }

        /// <summary>
        /// Valida que un equipo pertenezca a un jugador especifico
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <param name="idEquipo">ID del equipo</param>
        /// <returns>True si pertenece al jugador, False si no</returns>
        public bool ValidarEquipoPertenece(int idJugador, int idEquipo)
        {
            EquipoEntidad equipo = equiposDatos.BuscarEquipoDeJugador(idJugador, idEquipo);
            return equipo != null;
        }

        /// <summary>
        /// Obtiene los IDs de las criaturas de un equipo en un arreglo
        /// </summary>
        /// <param name="idEquipo">ID del equipo</param>
        /// <returns>Arreglo con los IDs de las 3 criaturas</returns>
        public int[] ObtenerCriaturasDeEquipo(int idEquipo)
        {
            EquipoEntidad equipo = equiposDatos.BuscarEquipoPorId(idEquipo);
            if (equipo == null)
            {
                return new int[0]; // Arreglo vacio si no existe
            }

            return new int[] { equipo.IdCriatura1, equipo.IdCriatura2, equipo.IdCriatura3 };
        }

        /// <summary>
        /// Selecciona una criatura aleatoria de un equipo //TODO
        /// </summary>
        /// <param name="idEquipo">ID del equipo</param>
        /// <param name="criaturasUsadas">Arreglo de criaturas ya utilizadas (para no repetir)</param>
        /// <returns>ID de criatura seleccionada, -1 si no hay disponibles</returns>
        public int SeleccionarCriaturaAleatoria(int idEquipo, int[] criaturasUsadas)
        {
            try
            {
                int[] criaturasEquipo = ObtenerCriaturasDeEquipo(idEquipo);
                if (criaturasEquipo.Length == 0)
                {
                    return -1;
                }

                // Filtrar criaturas disponibles (que no esten en criaturasUsadas)
                int[] criaturasDisponibles = new int[3];
                int contador = 0;

                foreach (int criatura in criaturasEquipo)
                {
                    bool yaUsada = false;
                    if (criaturasUsadas != null)
                    {
                        foreach (int usada in criaturasUsadas)
                        {
                            if (criatura == usada)
                            {
                                yaUsada = true;
                                break;
                            }
                        }
                    }

                    if (!yaUsada)
                    {
                        criaturasDisponibles[contador] = criatura;
                        contador++;
                    }
                }

                if (contador == 0)
                {
                    return -1; // No hay criaturas disponibles
                }

                // Seleccionar aleatoriamente entre las disponibles
                Random random = new Random();
                int indiceSeleccionado = random.Next(contador);
                return criaturasDisponibles[indiceSeleccionado];
            }
            catch
            {
                return -1;
            }
        }

        /// <summary>
        /// Verifica si un equipo existe
        /// </summary>
        /// <param name="idEquipo">ID a verificar</param>
        /// <returns>True si existe, False si no</returns>
        public bool ExisteEquipo(int idEquipo)
        {
            return equiposDatos.ExisteEquipo(idEquipo);
        }

        /// <summary>
        /// Obtiene la cantidad de equipos registrados
        /// </summary>
        /// <returns>Numero de equipos</returns>
        public int ObtenerCantidadEquipos()
        {
            return equiposDatos.ObtenerCantidadEquipos();
        }
    }
}