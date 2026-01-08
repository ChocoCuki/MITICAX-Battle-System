/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 20/9/2025
 * Descripcion: Clase de acceso a datos para gestionar el arreglo de jugadores
 */

using System;
using ProyectoMITICAX.Entidades;

namespace ProyectoMITICAX.AccesoDatos
{
    /// <summary>
    /// Clase de acceso a datos para gestionar las operaciones sobre el arreglo de jugadores
    /// Maneja almacenamiento, busqueda y consultas de jugadores
    /// </summary>
    public class JugadoresDatos
    {
        // Arreglo estático de jugadores con 20 posiciones
        private static JugadorEntidad[] arregloJugadores = new JugadorEntidad[20];
        private static int contadorJugadores = 0;

        /// <summary>
        /// Agrega un nuevo jugador al arreglo aplicando validaciones del proyecto
        /// </summary>
        /// <param name="jugador">Objeto jugador a agregar</param>
        /// <param name="mensaje">Mensaje de resultado de la operacion</param>
        /// <returns>True si se agrego correctamente, False si hubo error</returns>
        public bool AgregarJugador(JugadorEntidad jugador, out string mensaje)
        {
            try
            {
                // Validar espacio disponible
                if (contadorJugadores >= arregloJugadores.Length)
                {
                    mensaje = "No se pueden ingresar mas datos";
                    return false;
                }

                // Validar objeto 
                if (jugador == null)
                {
                    mensaje = "Los datos del jugador no pueden estar vacios.";
                    return false;
                }

                // Validar ID unico
                if (ExisteJugador(jugador.IdJugador))
                {
                    mensaje = $"Ya existe un jugador con el ID {jugador.IdJugador}.";
                    return false;
                }

                // Validar nombre obligatorio
                if (string.IsNullOrWhiteSpace(jugador.Nombre))
                {
                    mensaje = "El nombre del jugador es obligatorio.";
                    return false;
                }

                // Validar edad mayor a 10 años
                int edad = DateTime.Now.Year - jugador.FechaNacimiento.Year; //TODO 
                if (DateTime.Now.DayOfYear < jugador.FechaNacimiento.DayOfYear)
                    edad--;

                if (edad <= 10)
                {
                    mensaje = "El jugador debe tener más de 10 años para poder registrarse.";
                    return false;
                }

                // Establecer valores iniciales 
                jugador.Nivel = 1;           // Inicia como Novato
                jugador.Cristales = 100;     // Inicia con 100 cristales
                jugador.BatallasGanadas = 0; // Inicia sin batallas ganadas

                // Agregar al arreglo
                arregloJugadores[contadorJugadores] = jugador;
                contadorJugadores++;
                mensaje = "El registro se ha ingresado correctamente";
                return true;
            }
            catch (Exception ex)
            {
                mensaje = $"Error inesperado al agregar jugador: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Obtiene todos los jugadores registrados
        /// </summary>
        /// <returns>Arreglo con todos los jugadores (incluye posiciones vacias)</returns>
        public JugadorEntidad[] ObtenerTodosLosJugadores()
        {
            return (JugadorEntidad[])arregloJugadores.Clone();
        }

        /// <summary>
        /// Obtiene solo los jugadores que han sido registrados (sin posiciones vacias)
        /// </summary>
        /// <returns>Arreglo con solo los jugadores registrados</returns>
        public JugadorEntidad[] ObtenerJugadoresRegistrados()
        {
            JugadorEntidad[] jugadoresRegistrados = new JugadorEntidad[contadorJugadores];
            for (int i = 0; i < contadorJugadores; i++)
            {
                jugadoresRegistrados[i] = arregloJugadores[i];
            }
            return jugadoresRegistrados;
        }

        /// <summary>
        /// Busca un jugador por su ID
        /// </summary>
        /// <param name="idJugador">ID del jugador a buscar</param>
        /// <returns>Objeto jugador si se encuentra, null si no existe</returns>
        public JugadorEntidad BuscarJugadorPorId(int idJugador)
        {
            for (int i = 0; i < contadorJugadores; i++)
            {
                if (arregloJugadores[i] != null && arregloJugadores[i].IdJugador == idJugador)
                {
                    return arregloJugadores[i];
                }
            }
            return null;
        }

        /// <summary>
        /// Verifica si existe un jugador con el ID especificado
        /// </summary>
        /// <param name="idJugador">ID a verificar</param>
        /// <returns>True si existe, False si no existe</returns>
        public bool ExisteJugador(int idJugador)
        {
            return BuscarJugadorPorId(idJugador) != null;
        }

        /// <summary>
        /// Actualiza la información de un jugador existente
        /// </summary>
        /// <param name="jugadorActualizado">Jugador con datos actualizados</param>
        /// <returns>True si se actualizo, False si no se encontro</returns>
        public bool ActualizarJugador(JugadorEntidad jugadorActualizado)
        {
            for (int i = 0; i < contadorJugadores; i++)
            {
                if (arregloJugadores[i] != null && arregloJugadores[i].IdJugador == jugadorActualizado.IdJugador)
                {
                    arregloJugadores[i] = jugadorActualizado;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Obtiene la cantidad de jugadores registrados
        /// </summary>
        /// <returns>Numero de jugadores registrados</returns>
        public int ObtenerCantidadJugadores()
        {
            return contadorJugadores;
        }

        /// <summary>
        /// Verifica si el arreglo esta lleno
        /// </summary>
        /// <returns>True si esta lleno, False si aun hay espacio</returns>
        public bool ArregloLleno()
        {
            return contadorJugadores >= arregloJugadores.Length;
        }

        /// <summary>
        /// Obtiene el top 10 de jugadores con más batallas ganadas
        /// </summary>
        /// <returns>Arreglo ordenado con los 10 mejores jugadores</returns>
        public JugadorEntidad[] ObtenerTop10Ganadores()
        {
            // Crear una copia de jugadores registrados para ordenar
            JugadorEntidad[] jugadoresParaOrdenar = ObtenerJugadoresRegistrados();


            // Orden de batallas ganadas 
            for (int i = 0; i < jugadoresParaOrdenar.Length - 1; i++) //TODO
            {
                for (int j = 0; j < jugadoresParaOrdenar.Length - i - 1; j++)
                {
                    if (jugadoresParaOrdenar[j].BatallasGanadas < jugadoresParaOrdenar[j + 1].BatallasGanadas)
                    {
                        // Intercambiar posiciones
                        JugadorEntidad temp = jugadoresParaOrdenar[j];
                        jugadoresParaOrdenar[j] = jugadoresParaOrdenar[j + 1];
                        jugadoresParaOrdenar[j + 1] = temp;
                    }
                }
            }

            // Retorna maximo 10 jugadores
            int cantidadARetornar = jugadoresParaOrdenar.Length > 10 ? 10 : jugadoresParaOrdenar.Length;
            JugadorEntidad[] top10 = new JugadorEntidad[cantidadARetornar];
            for (int i = 0; i < cantidadARetornar; i++)
            {
                top10[i] = jugadoresParaOrdenar[i];
            }

            return top10;
        }
    }
}