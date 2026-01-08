/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 20/9/2025
 * Descripcion: Clase entidad para representar los equipos de criaturas de los jugadores
 */

namespace ProyectoMITICAX.Entidades
{
    /// <summary>
    /// Clase entidad para representar un equipo de 3 criaturas de un jugador
    /// Utilizado para las batallas entre jugadores
    /// </summary>
    public class EquipoEntidad
    {
        /// <summary>
        /// Identificador unico del equipo
        /// </summary>
        public int IdEquipo { get; set; }

        /// <summary>
        /// Identificador del jugador propietario del equipo
        /// </summary>
        public int IdJugador { get; set; }

        /// <summary>
        /// Identificador de la primera criatura del equipo
        /// </summary>
        public int IdCriatura1 { get; set; }

        /// <summary>
        /// Identificador de la segunda criatura del equipo
        /// </summary>
        public int IdCriatura2 { get; set; }

        /// <summary>
        /// Identificador de la tercera criatura del equipo
        /// </summary>
        public int IdCriatura3 { get; set; }
    }
}