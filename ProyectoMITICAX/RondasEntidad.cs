/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Místicas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 20/9/2025
 * Descripción: Clase entidad para representar las rondas individuales de cada batalla
 */

namespace ProyectoMITICAX.Entidades
{
    /// <summary>
    /// Clase entidad para representar una ronda especifica dentro de una batalla
    /// Contiene el enfrentamiento entre dos criaturas y su resultado
    /// </summary>
    public class RondasEntidad
    {
        /// <summary>
        /// Numero de la ronda (1, 2 o 3)
        /// </summary>
        public int IdRonda { get; set; }

        /// <summary>
        /// Identificador de la batalla a la que pertenece esta ronda
        /// </summary>
        public int IdBatalla { get; set; }

        /// <summary>
        /// Identificador del primer jugador participante
        /// </summary>
        public int IdJugador1 { get; set; }

        /// <summary>
        /// Identificador de la criatura del primer jugador en esta ronda
        /// </summary>
        public int IdCriatura1 { get; set; }

        /// <summary>
        /// Identificador del segundo jugador participante
        /// </summary>
        public int IdJugador2 { get; set; }

        /// <summary>
        /// Identificador de la criatura del segundo jugador en esta ronda
        /// </summary>
        public int IdCriatura2 { get; set; }

        /// <summary>
        /// Identificador del jugador que gana esta ronda especifica
        /// </summary>
        public int GanadorRonda { get; set; }
    }
}