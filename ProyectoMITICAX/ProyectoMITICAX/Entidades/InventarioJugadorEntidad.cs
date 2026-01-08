/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 20/9/2025
 * Descripcion: Clase entidad para representar el inventario de criaturas de cada jugador
 */

namespace ProyectoMITICAX.Entidades
{
    /// <summary>
    /// Clase entidad para representar las criaturas adquiridas por un jugador
    /// Contiene la informacion de criaturas compradas y sus estadisticas actuales
    /// </summary>
    public class InventarioJugadorEntidad
    {
        /// <summary>
        /// Identificador unico del jugador propietario
        /// </summary>
        public int IdJugador { get; set; }

        /// <summary>
        /// Identificador de la criatura adquirida (no se puede repetir por jugador)
        /// </summary>
        public int IdCriatura { get; set; }

        /// <summary>
        /// Nivel de fuerza de la criatura - inicia con valor original, aumenta +5 al ganar rondas
        /// </summary>
        public int Poder { get; set; }

        /// <summary>
        /// Nivel de resistencia ante ataques - inicia con valor original, disminuye al perder batallas
        /// </summary>
        public int Resistencia { get; set; }
    }
}