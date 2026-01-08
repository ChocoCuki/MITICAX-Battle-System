/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Místicas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 20/9/2025
 * Descripción: Clase entidad para representar las batallas entre jugadores
 */

using System;

namespace ProyectoMITICAX.Entidades
{
    /// <summary>
    /// Clase entidad para representar una batalla entre dos jugadores
    /// Contiene informacion de los participantes y el resultado
    /// </summary>
    public class BatallaEntidad
    {
        /// <summary>
        /// Identificador único de la batalla
        /// </summary>
        public int IdBatalla { get; set; }

        /// <summary>
        /// Identificador del primer jugador participante
        /// </summary>
        public int IdJugador1 { get; set; }

        /// <summary>
        /// Identificador del equipo del primer jugador
        /// </summary>
        public int IdEquipo1 { get; set; }

        /// <summary>
        /// Identificador del segundo jugador participante
        /// </summary>
        public int IdJugador2 { get; set; }

        /// <summary>
        /// Identificador del equipo del segundo jugador
        /// </summary>
        public int IdEquipo2 { get; set; }

        /// <summary>
        /// Identificador del jugador ganador de la batalla
        /// </summary>
        public int Ganador { get; set; }

        /// <summary>
        /// Fecha en que se realizó la batalla
        /// </summary>
        public DateTime Fecha { get; set; }
    }
}