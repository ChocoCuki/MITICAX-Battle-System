/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 20/9/2025
 * Descripcion: Clase de acceso a datos para gestionar el arreglo de batallas
 */

using System;
using ProyectoMITICAX.Entidades;

namespace ProyectoMITICAX.AccesoDatos
{
    /// <summary>
    /// Clase de acceso a datos para gestionar las operaciones sobre el arreglo de batallas
    /// Maneja almacenamiento, busqueda y consultas de batallas
    /// </summary>
    public class BatallasDatos
    {
        // Arreglo estatico de batallas con 50 posiciones
        private static BatallaEntidad[] arregloBatallas = new BatallaEntidad[50];
        private static int contadorBatallas = 0;

        // Busca en las otras clases datos para las validaciones 
        private JugadoresDatos jugadoresDatos = new JugadoresDatos();
        private EquiposDatos equiposDatos = new EquiposDatos();

        /// <summary>
        /// Agrega una nueva batalla al arreglo aplicando validaciones 
        /// </summary>
        /// <param name="batalla">Objeto batalla a agregar</param>
        /// <param name="mensaje">Mensaje de resultado de la operacion</param>
        /// <returns>True si se agrego correctamente, False si hubo error</returns>
        public bool AgregarBatalla(BatallaEntidad batalla, out string mensaje)
        {
            try
            {
                // Validar espacio disponible
                if (contadorBatallas >= arregloBatallas.Length)
                {
                    mensaje = "No se pueden ingresar mas registros";
                    return false;
                }

                // Validar objeto 
                if (batalla == null)
                {
                    mensaje = "Los datos de la batalla no pueden estar vacios.";
                    return false;
                }

                // Validar ID unico
                if (ExisteBatalla(batalla.IdBatalla))
                {
                    mensaje = $"Ya existe una batalla con el ID {batalla.IdBatalla}.";
                    return false;
                }

                // Validar que todos los campos obligatorios estan presentes
                if (batalla.IdBatalla <= 0 || batalla.IdJugador1 <= 0 || batalla.IdJugador2 <= 0 ||
                    batalla.IdEquipo1 <= 0 || batalla.IdEquipo2 <= 0)
                {
                    mensaje = "Todos los campos son obligatorios y deben ser mayor a cero.";
                    return false;
                }

                // Validar que los jugadores son diferentes 
                if (batalla.IdJugador1 == batalla.IdJugador2)
                {
                    mensaje = "Un jugador no puede hacer una batalla contra si mismo...";
                    return false;
                }

                // Validar que ambos jugadores existen
                if (!jugadoresDatos.ExisteJugador(batalla.IdJugador1))
                {
                    mensaje = "El primer jugador no existe en el sistema.";
                    return false;
                }

                if (!jugadoresDatos.ExisteJugador(batalla.IdJugador2))
                {
                    mensaje = "El segundo jugador no existe en el sistema.";
                    return false;
                }

                // Validar que los equipos existen y pertenecen a los jugadores correctos
                EquipoEntidad equipo1 = equiposDatos.BuscarEquipoDeJugador(batalla.IdJugador1, batalla.IdEquipo1);
                if (equipo1 == null)
                {
                    mensaje = "El primer equipo no existe o no pertenece al primer jugador.";
                    return false;
                }

                EquipoEntidad equipo2 = equiposDatos.BuscarEquipoDeJugador(batalla.IdJugador2, batalla.IdEquipo2);
                if (equipo2 == null)
                {
                    mensaje = "El segundo equipo no existe o no pertenece al segundo jugador.";
                    return false;
                }

                // Establecer fecha automática
                batalla.Fecha = DateTime.Now;

                // Agregar al arreglo
                arregloBatallas[contadorBatallas] = batalla;
                contadorBatallas++;
                mensaje = "El registro se ha ingresado correctamente";
                return true;
            }
            catch (Exception ex)
            {
                mensaje = $"Error inesperado al agregar batalla: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Obtiene todas las batallas registradas
        /// </summary>
        /// <returns>Arreglo con todas las batallas (incluye posiciones vacias)</returns>
        public BatallaEntidad[] ObtenerTodasLasBatallas()
        {
            return (BatallaEntidad[])arregloBatallas.Clone();
        }

        /// <summary>
        /// Obtiene solo las batallas que han sido registradas (sin posiciones vacias)
        /// </summary>
        /// <returns>Arreglo con solo las batallas registradas</returns>
        public BatallaEntidad[] ObtenerBatallasRegistradas()
        {
            BatallaEntidad[] batallasRegistradas = new BatallaEntidad[contadorBatallas];
            for (int i = 0; i < contadorBatallas; i++)
            {
                batallasRegistradas[i] = arregloBatallas[i];
            }
            return batallasRegistradas;
        }

        /// <summary>
        /// Busca una batalla por su ID
        /// </summary>
        /// <param name="idBatalla">ID de la batalla a buscar</param>
        /// <returns>Objeto batalla si se encuentra, null si no existe</returns>
        public BatallaEntidad BuscarBatallaPorId(int idBatalla)
        {
            for (int i = 0; i < contadorBatallas; i++)
            {
                if (arregloBatallas[i] != null && arregloBatallas[i].IdBatalla == idBatalla)
                {
                    return arregloBatallas[i];
                }
            }
            return null;
        }

        /// <summary>
        /// Verifica si existe una batalla con el ID especificado
        /// </summary>
        /// <param name="idBatalla">ID a verificar</param>
        /// <returns>True si existe, False si no existe</returns>
        public bool ExisteBatalla(int idBatalla)
        {
            return BuscarBatallaPorId(idBatalla) != null;
        }

        /// <summary>
        /// Obtiene las batallas en las que participo un jugador en específico
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <returns>Arreglo con las batallas del jugador</returns>
        public BatallaEntidad[] ObtenerBatallasPorJugador(int idJugador)
        {
            // Primero cuenta cuantas batallas tiene el jugador
            int contador = 0;
            for (int i = 0; i < contadorBatallas; i++)
            {
                if (arregloBatallas[i] != null &&
                    (arregloBatallas[i].IdJugador1 == idJugador || arregloBatallas[i].IdJugador2 == idJugador))
                {
                    contador++;
                }
            }

            // Crear arreglo con el tamaño exacto
            BatallaEntidad[] batallasJugador = new BatallaEntidad[contador];
            int indice = 0;
            for (int i = 0; i < contadorBatallas; i++)
            {
                if (arregloBatallas[i] != null &&
                    (arregloBatallas[i].IdJugador1 == idJugador || arregloBatallas[i].IdJugador2 == idJugador))
                {
                    batallasJugador[indice] = arregloBatallas[i];
                    indice++;
                }
            }

            return batallasJugador;
        }

        /// <summary>
        /// Actualiza una batalla existente
        /// </summary>
        /// <param name="batallaActualizada">Batalla con datos actualizados</param>
        /// <returns>True si se actualizo, False si no se encontro</returns>
        public bool ActualizarBatalla(BatallaEntidad batallaActualizada)
        {
            for (int i = 0; i < contadorBatallas; i++)
            {
                if (arregloBatallas[i] != null && arregloBatallas[i].IdBatalla == batallaActualizada.IdBatalla)
                {
                    arregloBatallas[i] = batallaActualizada;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Obtiene la cantidad de batallas registradas
        /// </summary>
        /// <returns>Numero de batallas registradas</returns>
        public int ObtenerCantidadBatallas()
        {
            return contadorBatallas;
        }

        /// <summary>
        /// Verifica si el arreglo esta lleno
        /// </summary>
        /// <returns>True si esta lleno, False si aun hay espacio</returns>
        public bool ArregloLleno()
        {
            return contadorBatallas >= arregloBatallas.Length;
        }
    }
}