/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Místicas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 20/9/2025
 * Descripción: Clase de acceso a datos para gestionar el inventario de criaturas de los jugadores
 */

using System;
using ProyectoMITICAX.Entidades;

namespace ProyectoMITICAX.AccesoDatos
{
    /// <summary>
    /// Clase de acceso a datos para gestionar las operaciones sobre el inventario de criaturas
    /// Maneja almacenamiento, busqueda y consultas de criaturas por jugador
    /// </summary>
    public class InventarioJugadorDatos
    {
        // Arreglo estatico de inventario con 30 posiciones
        private static InventarioJugadorEntidad[] arregloInventario = new InventarioJugadorEntidad[30];
        private static int contadorInventario = 0;

        // Busca en las otras clases datos para las validaciones 
        private JugadoresDatos jugadoresDatos = new JugadoresDatos();
        private CriaturasDatos criaturasDatos = new CriaturasDatos();

        /// <summary>
        /// Agrega una nueva entrada al inventario aplicando validaciones
        /// </summary>
        /// <param name="inventario">Objeto inventario a agregar</param>
        /// <param name="mensaje">Mensaje de resultado de la operacion</param>
        /// <returns>True si se agrego correctamente, False si hubo error</returns>
        public bool AgregarInventario(InventarioJugadorEntidad inventario, out string mensaje)
        {
            try
            {
                // Validar espacio disponible
                if (contadorInventario >= arregloInventario.Length)
                {
                    mensaje = "No se pueden ingresar mas datos";
                    return false;
                }

                // Validar objeto 
                if (inventario == null)
                {
                    mensaje = "Los datos del inventario no pueden estar vacios.";
                    return false;
                }

                // Validar que el jugador existe
                if (!jugadoresDatos.ExisteJugador(inventario.IdJugador))
                {
                    mensaje = "El jugador no existe en el sistema.";
                    return false;
                }

                // Validar que la criatura existe
                if (!criaturasDatos.ExisteCriatura(inventario.IdCriatura))
                {
                    mensaje = "La criatura no existe en el sistema.";
                    return false;
                }

                // Validar que el jugador no tenga repetido la criatura
                if (JugadorPoseeCriatura(inventario.IdJugador, inventario.IdCriatura))
                {
                    mensaje = "El jugador ya posee esta criatura. No se puede repetir.";
                    return false;
                }

                // Validar poder y resistencia mayores a 0
                if (inventario.Poder <= 0)
                {
                    mensaje = "El poder de la criatura debe ser mayor a cero.";
                    return false;
                }

                if (inventario.Resistencia <= 0)
                {
                    mensaje = "La resistencia de la criatura debe ser mayor a cero.";
                    return false;
                }

                // Agregar al inventario
                arregloInventario[contadorInventario] = inventario;
                contadorInventario++;
                mensaje = "El registro se ha ingresado correctamente";
                return true;
            }
            catch (Exception ex)
            {
                mensaje = $"Error inesperado al agregar al inventario: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Obtiene todo el inventario registrado
        /// </summary>
        /// <returns>Arreglo con todo el inventario (incluye posiciones vacias)</returns>
        public InventarioJugadorEntidad[] ObtenerTodoElInventario()
        {
            return (InventarioJugadorEntidad[])arregloInventario.Clone();
        }

        /// <summary>
        /// Obtiene solo las entradas de inventario registradas (sin posiciones vacias)
        /// </summary>
        /// <returns>Arreglo con solo las entradas registradas</returns>
        public InventarioJugadorEntidad[] ObtenerInventarioRegistrado()
        {
            InventarioJugadorEntidad[] inventarioRegistrado = new InventarioJugadorEntidad[contadorInventario];
            for (int i = 0; i < contadorInventario; i++)
            {
                inventarioRegistrado[i] = arregloInventario[i];
            }
            return inventarioRegistrado;
        }

        /// <summary>
        /// Obtiene el inventario de criaturas de un jugador especifico
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <returns>Arreglo con las criaturas del jugador</returns>
        public InventarioJugadorEntidad[] ObtenerInventarioPorJugador(int idJugador)
        {
            // Primero se cuentan cuantas criaturas tiene el jugador 
            int contador = 0;
            for (int i = 0; i < contadorInventario; i++)
            {
                if (arregloInventario[i] != null && arregloInventario[i].IdJugador == idJugador)
                {
                    contador++;
                }
            }

            // Se crea un arreglo con el tamaño exacto
            InventarioJugadorEntidad[] inventarioJugador = new InventarioJugadorEntidad[contador];
            int indice = 0;
            for (int i = 0; i < contadorInventario; i++)
            {
                if (arregloInventario[i] != null && arregloInventario[i].IdJugador == idJugador)
                {
                    inventarioJugador[indice] = arregloInventario[i];
                    indice++;
                }
            }

            return inventarioJugador;
        }

        /// <summary>
        /// Busca una criatura especifica en el inventario de un jugador
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <param name="idCriatura">ID de la criatura</param>
        /// <returns>Objeto inventario si se encuentra, null si no existe</returns>
        public InventarioJugadorEntidad BuscarCriaturaEnInventario(int idJugador, int idCriatura)
        {
            for (int i = 0; i < contadorInventario; i++)
            {
                if (arregloInventario[i] != null &&
                    arregloInventario[i].IdJugador == idJugador &&
                    arregloInventario[i].IdCriatura == idCriatura)
                {
                    return arregloInventario[i];
                }
            }
            return null;
        }

        /// <summary>
        /// Verifica si un jugador ya posee una criatura en especifico
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <param name="idCriatura">ID de la criatura</param>
        /// <returns>True si ya la posee, False si no la tiene</returns>
        public bool JugadorPoseeCriatura(int idJugador, int idCriatura)
        {
            return BuscarCriaturaEnInventario(idJugador, idCriatura) != null;
        }

        /// <summary>
        /// Actualiza las estadisticas de una criatura en el inventario
        /// </summary>
        /// <param name="inventarioActualizado">Inventario con datos actualizados</param>
        /// <returns>True si se actualizo, False si no se encontro</returns>
        public bool ActualizarInventario(InventarioJugadorEntidad inventarioActualizado)
        {
            for (int i = 0; i < contadorInventario; i++)
            {
                if (arregloInventario[i] != null &&
                    arregloInventario[i].IdJugador == inventarioActualizado.IdJugador &&
                    arregloInventario[i].IdCriatura == inventarioActualizado.IdCriatura)
                {
                    arregloInventario[i] = inventarioActualizado;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Obtiene la cantidad de entradas de inventario registradas
        /// </summary>
        /// <returns>Numero de entradas registradas</returns>
        public int ObtenerCantidadInventario()
        {
            return contadorInventario;
        }

        /// <summary>
        /// Verifica si el arreglo está lleno
        /// </summary>
        /// <returns>True si está lleno, False si aún hay espacio</returns>
        public bool ArregloLleno()
        {
            return contadorInventario >= arregloInventario.Length;
        }
    }
}