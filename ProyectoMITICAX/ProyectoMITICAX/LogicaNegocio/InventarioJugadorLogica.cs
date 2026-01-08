/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 25/9/2025
 * Descripcion: Clase de logica de negocio para gestionar el inventario de las criaturas de los jugadores
 */

using ProyectoMITICAX.Entidades;
using ProyectoMITICAX.AccesoDatos;
using System;

namespace ProyectoMITICAX.LogicaNegocio
{
    /// <summary>
    /// Clase de logica de negocio para gestionar las operaciones del inventario de las criaturas de los jugadores
    /// Maneja la compra, actualizacion y consulta de criaturas de los jugadores
    /// </summary>
    public class InventarioJugadorLogica
    {
        private InventarioJugadorDatos inventarioDatos;
        private JugadoresLogica jugadoresLogica;
        private CriaturasLogica criaturasLogica;

        /// <summary>
        /// Constructor que inicializa las capas de acceso a datos y logica relacionadas
        /// </summary>
        public InventarioJugadorLogica()
        {
            inventarioDatos = new InventarioJugadorDatos();
            jugadoresLogica = new JugadoresLogica();
            criaturasLogica = new CriaturasLogica();
        }

        /// <summary>
        /// Procesa la compra de una criatura por parte de un jugador
        /// </summary>
        /// <param name="idJugador">ID del jugador comprador</param>
        /// <param name="idCriatura">ID de la criatura a comprar</param>
        /// <returns>Mensaje de resultado de la operacion</returns>
        public string ComprarCriatura(int idJugador, int idCriatura)
        {
            try
            {
                // Validar que el jugador existe
                JugadorEntidad jugador = jugadoresLogica.BuscarJugador(idJugador);
                if (jugador == null)
                {
                    return "Error: El ID de ese jugador no existe.";
                }

                // Validar que la criatura existe
                CriaturasEntidad criatura = criaturasLogica.BuscarCriatura(idCriatura);
                if (criatura == null)
                {
                    return "Error: El ID de esa criatura no existe.";
                }

                // Validar que el jugador no tenga ya esta criatura
                if (inventarioDatos.JugadorPoseeCriatura(idJugador, idCriatura))
                {
                    return "Error: El jugador ya posee esa criatura.";
                }

                // Validar que el jugador tenga suficientes cristales
                if (jugador.Cristales < criatura.Costo)
                {
                    return "No cuenta con la suficiente cantidad de cristales para comprar la criatura.";
                }

                // Verificar si hay espacio en el inventario
                if (inventarioDatos.ArregloLleno())
                {
                    return "No se pueden hacer mas registros";
                }

                // Descontar cristales al jugador
                if (!jugadoresLogica.DescontarCristales(idJugador, criatura.Costo))
                {
                    return "Error: No se pudieron descontar los cristales.";
                }

                // Crear entrada en inventario con estadisticas originales
                InventarioJugadorEntidad inventario = new InventarioJugadorEntidad
                {
                    IdJugador = idJugador,
                    IdCriatura = idCriatura,
                    Poder = criatura.Poder,         // Adopta valor original
                    Resistencia = criatura.Resistencia // Adopta valor original
                };

                // Agregar al inventario
                if (inventarioDatos.AgregarInventario(inventario, out string mensaje))
                {
                    return "El registro se ha ingresado correctamente";
                }
                else
                {
                    // Si no se pudo agregar, devolver los cristales
                    JugadorEntidad jugadorReembolso = jugadoresLogica.BuscarJugador(idJugador);
                    jugadorReembolso.Cristales += criatura.Costo;
                    return "Error: No se pudo agregar la criatura al inventario.";
                }
            }
            catch (Exception ex)
            {
                return "Error inesperado: " + ex.Message;
            }
        }

        /// <summary>
        /// Aumenta el poder de una criatura cuando gana una ronda
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <param name="idCriatura">ID de la criatura</param>
        /// <param name="incrementoPoder">Cantidad a incrementar el poder (default 5)</param>
        /// <returns>True si se actualizo correctamente, False si no</returns>
        public bool AumentarPoderCriatura(int idJugador, int idCriatura, int incrementoPoder = 5)
        {
            try
            {
                InventarioJugadorEntidad inventario = inventarioDatos.BuscarCriaturaEnInventario(idJugador, idCriatura);
                if (inventario == null)
                {
                    return false;
                }

                // Aumentar el poder
                inventario.Poder += incrementoPoder;

                // Actualizar en el inventario
                return inventarioDatos.ActualizarInventario(inventario);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Disminuye la resistencia de una criatura cuando pierde una batalla
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <param name="idCriatura">ID de la criatura</param>
        /// <param name="decrementoResistencia">Cantidad a disminuir la resistencia</param>
        /// <returns>True si se actualizo correctamente, False si no</returns>
        public bool DisminuirResistenciaCriatura(int idJugador, int idCriatura, int decrementoResistencia)
        {
            try
            {
                InventarioJugadorEntidad inventario = inventarioDatos.BuscarCriaturaEnInventario(idJugador, idCriatura);
                if (inventario == null)
                {
                    return false;
                }

                // Disminuir la resistencia (no puede ser menor a 1)
                inventario.Resistencia = Math.Max(1, inventario.Resistencia - decrementoResistencia);

                // Actualizar en el inventario
                return inventarioDatos.ActualizarInventario(inventario);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Obtiene el inventario completo de criaturas de un jugador especifico
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <returns>Arreglo con las criaturas del jugador</returns>
        public InventarioJugadorEntidad[] ObtenerInventarioPorJugador(int idJugador)
        {
            return inventarioDatos.ObtenerInventarioPorJugador(idJugador);
        }

        /// <summary>
        /// Obtiene todo el inventario registrado en el sistema
        /// </summary>
        /// <returns>Arreglo con todas las entradas de inventario</returns>
        public InventarioJugadorEntidad[] ObtenerTodoElInventario()
        {
            return inventarioDatos.ObtenerInventarioRegistrado();
        }

        /// <summary>
        /// Busca una criatura especifica en el inventario de un jugador
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <param name="idCriatura">ID de la criatura</param>
        /// <returns>Entrada de inventario encontrada o null</returns>
        public InventarioJugadorEntidad BuscarCriaturaEnInventario(int idJugador, int idCriatura)
        {
            return inventarioDatos.BuscarCriaturaEnInventario(idJugador, idCriatura);
        }

        /// <summary>
        /// Verifica si un jugador posee una criatura especifica
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <param name="idCriatura">ID de la criatura</param>
        /// <returns>True si la posee, False si no</returns>
        public bool JugadorPoseeCriatura(int idJugador, int idCriatura)
        {
            return inventarioDatos.JugadorPoseeCriatura(idJugador, idCriatura);
        }

        /// <summary>
        /// Valida que un jugador tenga suficientes cristales para comprar una criatura
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <param name="idCriatura">ID de la criatura</param>
        /// <returns>True si tiene suficientes cristales, False si no</returns>
        public bool ValidarCristalesSuficientes(int idJugador, int idCriatura)
        {
            try
            {
                JugadorEntidad jugador = jugadoresLogica.BuscarJugador(idJugador);
                CriaturasEntidad criatura = criaturasLogica.BuscarCriatura(idCriatura);

                if (jugador == null || criatura == null)
                {
                    return false;
                }

                return jugador.Cristales >= criatura.Costo;
            }
            catch
            {
                return false;
            }
        }
    }
}

