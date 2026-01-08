/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 25/9/2025
 * Descripcion: Clase de logica de negocio para gestionar las reglas y validaciones de los jugadores
 */

using ProyectoMITICAX.Entidades;
using ProyectoMITICAX.AccesoDatos;
using System;

namespace ProyectoMITICAX.LogicaNegocio
{
    /// <summary>
    /// Clase de logica de negocio para gestionar las operaciones y validaciones de los jugadores
    /// Contiene todas las reglas de negocio relacionadas con los jugadores
    /// </summary>
    public class JugadoresLogica
    {
        private JugadoresDatos jugadoresDatos;

        /// <summary>
        /// Constructor que inicializa la capa de acceso a datos
        /// </summary>
        public JugadoresLogica()
        {
            jugadoresDatos = new JugadoresDatos();
        }

        /// <summary>
        /// Registra un nuevo jugador aplicando todas las validaciones de negocio
        /// </summary>
        /// <param name="jugador">Jugador a registrar</param>
        /// <returns>Mensaje de resultado de la operacion</returns>
        public string RegistrarJugador(JugadorEntidad jugador)
        {
            try
            {
                // Validar que todos los campos esten completos
                string validacion = ValidarDatosJugador(jugador);
                if (validacion != "OK")
                {
                    return validacion;
                }

                // Validar que no exista el ID
                if (jugadoresDatos.ExisteJugador(jugador.IdJugador))
                {
                    return "Error: Ya existe un jugador con ese ID.";
                }

                // Establecer valores iniciales según reglas de negocio
                jugador.Nivel = 1;           // Inicia como Novato
                jugador.Cristales = 100;     // Inicia con 100 cristales
                jugador.BatallasGanadas = 0; // Inicia sin batallas ganadas

                // Verificar si hay espacio en el arreglo
                if (jugadoresDatos.ArregloLleno())
                {
                    return "No se pueden ingresar mas registros";
                }

                // Agregar el jugador
                if (jugadoresDatos.AgregarJugador(jugador, out string mensaje))
                {
                    return "El registro se ha ingresado correctamente";
                }
                else
                {
                    return "Error: No se pudo agregar el jugador.";
                }
            }
            catch (Exception ex)
            {
                return "Error inesperado: " + ex.Message;
            }
        }

        /// <summary>
        /// Valida todos los datos basicos de un jugador
        /// </summary>
        /// <param name="jugador">Jugador a validar</param>
        /// <returns>"OK" si es valido, mensaje de error si no</returns>
        private string ValidarDatosJugador(JugadorEntidad jugador)
        {
            if (jugador == null)
                return "Error: Los datos del jugador son requeridos.";

            if (jugador.IdJugador <= 0)
                return "Error: El ID del jugador debe ser mayor a cero.";

            if (string.IsNullOrWhiteSpace(jugador.Nombre))
                return "Error: El nombre del jugador es requerido.";

            if (jugador.FechaNacimiento == DateTime.MinValue)
                return "Error: La fecha de nacimiento es requerida.";

            // Validar que tenga mas de 10 años //TODO
            int edad = DateTime.Now.Year - jugador.FechaNacimiento.Year;
            if (DateTime.Now.DayOfYear < jugador.FechaNacimiento.DayOfYear)
                edad--;

            if (edad <= 10)
                return "Error: El jugador debe tener mas de 10 años para registrarse.";

            return "OK";
        }

        /// <summary>
        /// Actualiza el nivel de un jugador basado en sus batallas ganadas
        /// </summary>
        /// <param name="jugador">Jugador a actualizar</param>
        /// <returns>True si cambio de nivel, False si no</returns>
        public bool ActualizarNivelJugador(JugadorEntidad jugador)
        {
            int nivelAnterior = jugador.Nivel;

            // Determinar nivel segun batallas ganadas
            jugador.Nivel = jugador.BatallasGanadas switch
            {
                >= 20 => 4, // Supremo
                >= 10 => 3, // Maestro
                >= 5 => 2,  // Estudiante
                _ => 1      // Novato
            };

            // Actualizar en la base de datos
            jugadoresDatos.ActualizarJugador(jugador);

            return nivelAnterior != jugador.Nivel;
        }

        /// <summary>
        /// Procesa una batalla ganada por un jugador
        /// </summary>
        /// <param name="idJugadorGanador">ID del jugador ganador</param>
        /// <param name="cristalesPorGanar">Cristales adicionales por ganar</param>
        /// <returns>Mensaje de resultado</returns>
        public string ProcesarBatallaGanada(int idJugadorGanador, int cristalesPorGanar = 30)
        {
            try
            {
                JugadorEntidad jugador = jugadoresDatos.BuscarJugadorPorId(idJugadorGanador);
                if (jugador == null)
                {
                    return "Error: Jugador no encontrado.";
                }

                // Incrementar batallas ganadas
                jugador.BatallasGanadas++;

                // Agregar cristales por ganar batalla
                jugador.Cristales += cristalesPorGanar;

                // Verificar si sube de nivel
                bool subioNivel = ActualizarNivelJugador(jugador);

                string mensaje = $"Batalla ganada! +{cristalesPorGanar} cristales.";
                if (subioNivel)
                {
                    mensaje += $" ¡Felicidades! Has ascendido a {jugador.NivelDescripcion}!";
                }

                return mensaje;
            }
            catch (Exception ex)
            {
                return "Error al procesar batalla ganada: " + ex.Message;
            }
        }

        /// <summary>
        /// Procesa una ronda ganada por un jugador
        /// </summary>
        /// <param name="idJugadorGanador">ID del jugador ganador de la ronda</param>
        /// <param name="cristalesPorRonda">Cristales por ganar ronda (default 10)</param>
        /// <returns>Mensaje de resultado</returns>
        public string ProcesarRondaGanada(int idJugadorGanador, int cristalesPorRonda = 10)
        {
            try
            {
                JugadorEntidad jugador = jugadoresDatos.BuscarJugadorPorId(idJugadorGanador);
                if (jugador == null)
                {
                    return "Error: Jugador no encontrado.";
                }

                // Agregar cristales por ganar ronda
                jugador.Cristales += cristalesPorRonda;

                // Actualizar datos
                jugadoresDatos.ActualizarJugador(jugador);

                return $"Ronda ganada! +{cristalesPorRonda} cristales.";
            }
            catch (Exception ex)
            {
                return "Error al procesar ronda ganada: " + ex.Message;
            }
        }

        /// <summary>
        /// Descuenta cristales de un jugador (para compras)
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <param name="cantidadDescontar">Cantidad de cristales a descontar</param>
        /// <returns>True si se pudo descontar, False si no tiene suficientes</returns>
        public bool DescontarCristales(int idJugador, int cantidadDescontar)
        {
            try
            {
                JugadorEntidad jugador = jugadoresDatos.BuscarJugadorPorId(idJugador);
                if (jugador == null || jugador.Cristales < cantidadDescontar)
                {
                    return false;
                }

                jugador.Cristales -= cantidadDescontar;
                jugadoresDatos.ActualizarJugador(jugador);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Obtiene todos los jugadores registrados
        /// </summary>
        /// <returns>Arreglo de jugadores registrados</returns>
        public JugadorEntidad[] ObtenerJugadores()
        {
            return jugadoresDatos.ObtenerJugadoresRegistrados();
        }

        /// <summary>
        /// Busca un jugador por ID
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <returns>Jugador encontrado o null</returns>
        public JugadorEntidad BuscarJugador(int idJugador)
        {
            return jugadoresDatos.BuscarJugadorPorId(idJugador);
        }

        /// <summary>
        /// Obtiene el top 10 de jugadores con mas batallas ganadas
        /// </summary>
        /// <returns>Arreglo con los 10 mejores jugadores</returns>
        public JugadorEntidad[] ObtenerTop10Ganadores()
        {
            return jugadoresDatos.ObtenerTop10Ganadores();
        }

        /// <summary>
        /// Verifica si un jugador existe
        /// </summary>
        /// <param name="idJugador">ID a verificar</param>
        /// <returns>True si existe, False si no</returns>
        public bool ExisteJugador(int idJugador)
        {
            return jugadoresDatos.ExisteJugador(idJugador);
        }

        /// <summary>
        /// Obtiene la cantidad de jugadores registrados
        /// </summary>
        /// <returns>Numero de jugadores</returns>
        public int ObtenerCantidadJugadores()
        {
            return jugadoresDatos.ObtenerCantidadJugadores();
        }
    }
}