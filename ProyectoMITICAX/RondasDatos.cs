/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Místicas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 20/9/2025
 * Descripcion: Clase de acceso a datos para gestionar el arreglo de rondas
*/


using System;
using ProyectoMITICAX.Entidades;

namespace ProyectoMITICAX.AccesoDatos
{
    /// <summary>
    /// Clase de acceso a datos para gestionar las operaciones sobre el arreglo de rondas
    /// Maneja almacenamiento, busqueda y consultas de rondas de batallas
    /// </summary>
    public class RondasDatos
    {
        // Arreglo estatico de rondas con 100 posiciones
        private static RondasEntidad[] arregloRondas = new RondasEntidad[100];
        private static int contadorRondas = 0;

        // Busca en las otras clases datos para las validaciones
        private BatallasDatos batallasDatos = new BatallasDatos();
        private JugadoresDatos jugadoresDatos = new JugadoresDatos();

        /// <summary>
        /// Agrega una nueva ronda al arreglo aplicando validaciones 
        /// </summary>
        /// <param name="ronda">Objeto ronda a agregar</param>
        /// <param name="mensaje">Mensaje de resultado de la operacion</param>
        /// <returns>True si se agrego correctamente, False si hubo error</returns>
        public bool AgregarRonda(RondasEntidad ronda, out string mensaje)
        {
            try
            {
                // Validar espacio disponible
                if (contadorRondas >= arregloRondas.Length)
                {
                    mensaje = "No se pueden ingresar mas datos";
                    return false;
                }

                // Validar objeto 
                if (ronda == null)
                {
                    mensaje = "Los datos de la ronda no pueden estar vacios.";
                    return false;
                }

                // Validar que todos los campos obligatorios estan presentes
                if (ronda.IdBatalla <= 0 || ronda.IdJugador1 <= 0 || ronda.IdJugador2 <= 0 ||
                    ronda.IdCriatura1 <= 0 || ronda.IdCriatura2 <= 0 || ronda.GanadorRonda <= 0)
                {
                    mensaje = "Todos los campos son obligatorios y deben ser mayor a cero.";
                    return false;
                }

                // Validar numero de ronda (solo 1, 2 o 3)
                if (ronda.IdRonda < 1 || ronda.IdRonda > 3)
                {
                    mensaje = "El numero de ronda debe ser 1, 2 o 3.";
                    return false;
                }

                // Validar que la batalla existe
                if (!batallasDatos.ExisteBatalla(ronda.IdBatalla))
                {
                    mensaje = "La batalla especificada no existe en el sistema.";
                    return false;
                }

                // Validar que los jugadores existen
                if (!jugadoresDatos.ExisteJugador(ronda.IdJugador1))
                {
                    mensaje = "El primer jugador no existe en el sistema.";
                    return false;
                }

                if (!jugadoresDatos.ExisteJugador(ronda.IdJugador2))
                {
                    mensaje = "El segundo jugador no existe en el sistema.";
                    return false;
                }

                // Validar que el ganador sea uno de los dos jugadores
                if (ronda.GanadorRonda != ronda.IdJugador1 && ronda.GanadorRonda != ronda.IdJugador2)
                {
                    mensaje = "El ganador de la ronda debe ser uno de los dos jugadores combatiendo.";
                    return false;
                }

                // Validar que no exista ya esta ronda para esta batalla
                if (ExisteRonda(ronda.IdBatalla, ronda.IdRonda))
                {
                    mensaje = $"Ya existe la ronda {ronda.IdRonda} para la batalla {ronda.IdBatalla}.";
                    return false;
                }

                // Agregar al arreglo
                arregloRondas[contadorRondas] = ronda;
                contadorRondas++;
                mensaje = "El registro se ha ingresado correctamente";
                return true;
            }
            catch (Exception ex)
            {
                mensaje = $"Error inesperado al agregar ronda: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Obtiene todas las rondas registradas
        /// </summary>
        /// <returns>Arreglo con todas las rondas (incluye posiciones vacias)</returns>
        public RondasEntidad[] ObtenerTodasLasRondas()
        {
            return (RondasEntidad[])arregloRondas.Clone();
        }

        /// <summary>
        /// Obtiene solo las rondas que han sido registradas (sin posiciones vacias)
        /// </summary>
        /// <returns>Arreglo con solo las rondas registradas</returns>
        public RondasEntidad[] ObtenerRondasRegistradas() //TODO
        {
            RondasEntidad[] rondasRegistradas = new RondasEntidad[contadorRondas];
            for (int i = 0; i < contadorRondas; i++)
            {
                rondasRegistradas[i] = arregloRondas[i];
            }
            return rondasRegistradas;
        }

        /// <summary>
        /// Obtiene las rondas de una batalla en específico
        /// </summary>
        /// <param name="idBatalla">ID de la batalla</param>
        /// <returns>Arreglo con las rondas de la batalla</returns>
        public RondasEntidad[] ObtenerRondasPorBatalla(int idBatalla)
        {
            // Primero cuenta cuantas rondas tiene la batalla
            int contador = 0;
            for (int i = 0; i < contadorRondas; i++)
            {
                if (arregloRondas[i] != null && arregloRondas[i].IdBatalla == idBatalla)
                {
                    contador++;
                }
            }

            // Crear arreglo de un tamaño exacto
            RondasEntidad[] rondasBatalla = new RondasEntidad[contador];
            int indice = 0;
            for (int i = 0; i < contadorRondas; i++)
            {
                if (arregloRondas[i] != null && arregloRondas[i].IdBatalla == idBatalla)
                {
                    rondasBatalla[indice] = arregloRondas[i];
                    indice++;
                }
            }

            return rondasBatalla;
        }

        /// <summary>
        /// Busca una ronda específica por batalla y numero de ronda
        /// </summary>
        /// <param name="idBatalla">ID de la batalla</param>
        /// <param name="numeroRonda">Numero de ronda (1, 2 o 3)</param>
        /// <returns>Objeto ronda si se encuentra, null si no existe</returns>
        public RondasEntidad BuscarRonda(int idBatalla, int numeroRonda)
        {
            for (int i = 0; i < contadorRondas; i++)
            {
                if (arregloRondas[i] != null &&
                    arregloRondas[i].IdBatalla == idBatalla &&
                    arregloRondas[i].IdRonda == numeroRonda)
                {
                    return arregloRondas[i];
                }
            }
            return null;
        }

        /// <summary>
        /// Verifica si existe una ronda en específico
        /// </summary>
        /// <param name="idBatalla">ID de la batalla</param>
        /// <param name="numeroRonda">Numero de ronda</param>
        /// <returns>True si existe, False si no existe</returns>
        public bool ExisteRonda(int idBatalla, int numeroRonda)
        {
            return BuscarRonda(idBatalla, numeroRonda) != null;
        }

        /// <summary>
        /// Obtiene las rondas ganadas por un jugador en una batalla específica
        /// </summary>
        /// <param name="idBatalla">ID de la batalla</param>
        /// <param name="idJugador">ID del jugador</param>
        /// <returns>Cantidad de rondas ganadas por el jugador</returns>
        public int ContarRondasGanadasPorJugador(int idBatalla, int idJugador)
        {
            int rondasGanadas = 0;
            for (int i = 0; i < contadorRondas; i++)
            {
                if (arregloRondas[i] != null &&
                    arregloRondas[i].IdBatalla == idBatalla &&
                    arregloRondas[i].GanadorRonda == idJugador)
                {
                    rondasGanadas++;
                }
            }
            return rondasGanadas;
        }

        /// <summary>
        /// Obtiene la cantidad de rondas de una batalla
        /// </summary>
        /// <param name="idBatalla">ID de la batalla</param>
        /// <returns>Numero de rondas registradas para la batalla</returns>
        public int ObtenerCantidadRondasPorBatalla(int idBatalla)
        {
            int cantidad = 0;
            for (int i = 0; i < contadorRondas; i++)
            {
                if (arregloRondas[i] != null && arregloRondas[i].IdBatalla == idBatalla)
                {
                    cantidad++;
                }
            }
            return cantidad;
        }

        /// <summary>
        /// Obtiene la cantidad total de rondas registradas
        /// </summary>
        /// <returns>Numero de rondas registradas</returns>
        public int ObtenerCantidadRondas()
        {
            return contadorRondas;
        }

        /// <summary>
        /// Verifica si el arreglo ya esta lleno
        /// </summary>
        /// <returns>True si esta lleno, False si aun hay espacio</returns>
        public bool ArregloLleno()
        {
            return contadorRondas >= arregloRondas.Length;
        }
    }
}