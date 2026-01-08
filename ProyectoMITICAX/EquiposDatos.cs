/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Místicas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 20/9/2025
 * Descripción: Clase de acceso a datos para gestionar el arreglo de equipos
 */

using System;
using ProyectoMITICAX.Entidades;

namespace ProyectoMITICAX.AccesoDatos
{
    /// <summary>
    /// Clase de acceso a datos para gestionar las operaciones sobre el arreglo de equipos
    /// Maneja almacenamiento, busqueda y consultas de equipos de criaturas
    /// </summary>
    public class EquiposDatos
    {
        // Arreglo estatico de equipos con 40 posiciones
        private static EquipoEntidad[] arregloEquipos = new EquipoEntidad[40];
        private static int contadorEquipos = 0;

        // Busca en las otras clases datos para las validaciones 
        private JugadoresDatos jugadoresDatos = new JugadoresDatos();
        private InventarioJugadorDatos inventarioDatos = new InventarioJugadorDatos();

        /// <summary>
        /// Agrega un nuevo equipo al arreglo aplicando validaciones 
        /// </summary>
        /// <param name="equipo">Objeto equipo a agregar</param>
        /// <param name="mensaje">Mensaje de resultado de la operacion</param>
        /// <returns>True si se agrego correctamente, False si hubo error</returns>
        public bool AgregarEquipo(EquipoEntidad equipo, out string mensaje)
        {
            try
            {
                // Validar espacio disponible
                if (contadorEquipos >= arregloEquipos.Length)
                {
                    mensaje = "No se pueden ingresar mas datos";
                    return false;
                }

                // Validar objeto 
                if (equipo == null)
                {
                    mensaje = "Los datos del equipo no pueden estar vacios.";
                    return false;
                }

                // Validar ID unico
                if (ExisteEquipo(equipo.IdEquipo))
                {
                    mensaje = $"Ya existe un equipo con el ID {equipo.IdEquipo}.";
                    return false;
                }

                // Validar que todos los campos son obligatorios
                if (equipo.IdEquipo <= 0 || equipo.IdJugador <= 0 ||
                    equipo.IdCriatura1 <= 0 || equipo.IdCriatura2 <= 0 || equipo.IdCriatura3 <= 0)
                {
                    mensaje = "Todos los campos son obligatorios y deben ser mayor a cero.";
                    return false;
                }

                // Validar que el jugador existe
                if (!jugadoresDatos.ExisteJugador(equipo.IdJugador))
                {
                    mensaje = "El jugador  no existe en el sistema.";
                    return false;
                }

                // Validar que el jugador posee las 3 criaturas
                if (!inventarioDatos.JugadorPoseeCriatura(equipo.IdJugador, equipo.IdCriatura1))
                {
                    mensaje = "El jugador no posee la primera criatura.";
                    return false;
                }

                if (!inventarioDatos.JugadorPoseeCriatura(equipo.IdJugador, equipo.IdCriatura2))
                {
                    mensaje = "El jugador no posee la segunda criatura.";
                    return false;
                }

                if (!inventarioDatos.JugadorPoseeCriatura(equipo.IdJugador, equipo.IdCriatura3))
                {
                    mensaje = "El jugador no posee la tercera criatura.";
                    return false;
                }

                // Validar que no se repitan criaturas en el equipo
                if (equipo.IdCriatura1 == equipo.IdCriatura2 ||
                    equipo.IdCriatura1 == equipo.IdCriatura3 ||
                    equipo.IdCriatura2 == equipo.IdCriatura3)
                {
                    mensaje = "No se pueden repetir criaturas en el mismo equipo.";
                    return false;
                }

                // Agregar al arreglo
                arregloEquipos[contadorEquipos] = equipo;
                contadorEquipos++;
                mensaje = "El registro se ha ingresado correctamente";
                return true;
            }
            catch (Exception ex)
            {
                mensaje = $"Error inesperado al agregar equipo: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Obtiene todos los equipos registrados
        /// </summary>
        /// <returns>Arreglo con todos los equipos (incluye posiciones vacias)</returns>
        public EquipoEntidad[] ObtenerTodosLosEquipos()
        {
            return (EquipoEntidad[])arregloEquipos.Clone();
        }

        /// <summary>
        /// Obtiene solo los equipos que han sido registrados (sin posiciones vacias)
        /// </summary>
        /// <returns>Arreglo con solo los equipos registrados</returns>
        public EquipoEntidad[] ObtenerEquiposRegistrados()
        {
            EquipoEntidad[] equiposRegistrados = new EquipoEntidad[contadorEquipos]; //TODO
            for (int i = 0; i < contadorEquipos; i++)
            {
                equiposRegistrados[i] = arregloEquipos[i];
            }
            return equiposRegistrados;
        }

        /// <summary>
        /// Obtiene los equipos de un jugador en especifico
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <returns>Arreglo con los equipos del jugador</returns>
        public EquipoEntidad[] ObtenerEquiposPorJugador(int idJugador)
        {
            // Primero  se cuentan cuantos equipos tiene el jugador
            int contador = 0;
            for (int i = 0; i < contadorEquipos; i++)
            {
                if (arregloEquipos[i] != null && arregloEquipos[i].IdJugador == idJugador)
                {
                    contador++;
                }
            }

            // Crear arreglo con el tamaño exacto 
            EquipoEntidad[] equiposJugador = new EquipoEntidad[contador];
            int indice = 0;
            for (int i = 0; i < contadorEquipos; i++)
            {
                if (arregloEquipos[i] != null && arregloEquipos[i].IdJugador == idJugador)
                {
                    equiposJugador[indice] = arregloEquipos[i];
                    indice++;
                }
            }

            return equiposJugador;
        }

        /// <summary>
        /// Busca un equipo por su ID
        /// </summary>
        /// <param name="idEquipo">ID del equipo a buscar</param>
        /// <returns>Objeto equipo si se encuentra, null si no existe</returns>
        public EquipoEntidad BuscarEquipoPorId(int idEquipo)
        {
            for (int i = 0; i < contadorEquipos; i++)
            {
                if (arregloEquipos[i] != null && arregloEquipos[i].IdEquipo == idEquipo)
                {
                    return arregloEquipos[i];
                }
            }
            return null;
        }

        /// <summary>
        /// Verifica si existe un equipo con el ID especificado
        /// </summary>
        /// <param name="idEquipo">ID a verificar</param>
        /// <returns>True si existe, False si no existe</returns>
        public bool ExisteEquipo(int idEquipo)
        {
            return BuscarEquipoPorId(idEquipo) != null;
        }

        /// <summary>
        /// Busca un equipo en especifico de un jugador
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <param name="idEquipo">ID del equipo</param>
        /// <returns>Objeto equipo si pertenece al jugador, null si no existe o no le pertenece</returns>
        public EquipoEntidad BuscarEquipoDeJugador(int idJugador, int idEquipo)
        {
            for (int i = 0; i < contadorEquipos; i++)
            {
                if (arregloEquipos[i] != null &&
                    arregloEquipos[i].IdEquipo == idEquipo &&
                    arregloEquipos[i].IdJugador == idJugador)
                {
                    return arregloEquipos[i];
                }
            }
            return null;
        }

        /// <summary>
        /// Obtiene la cantidad de equipos registrados
        /// </summary>
        /// <returns>Numero de equipos registrados</returns>
        public int ObtenerCantidadEquipos()
        {
            return contadorEquipos;
        }

        /// <summary>
        /// Verifica si el arreglo esta lleno
        /// </summary>
        /// <returns>True si está lleno, False si aun hay espacio</returns>
        public bool ArregloLleno()
        {
            return contadorEquipos >= arregloEquipos.Length;
        }
    }
}