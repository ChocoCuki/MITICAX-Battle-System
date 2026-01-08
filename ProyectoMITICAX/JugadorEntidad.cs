/*
  * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Místicas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 20/9/2025
 * Descripción: Clase entidad para representar los jugadores del juego
 */

using System;

namespace ProyectoMITICAX.Entidades
{
    /// <summary>
    /// Clase entidad para repesentar un jugador en el sistema de batallas
    /// Contiene informacion personal y estadisticas de juego
    /// </summary>
    public class JugadorEntidad
    {
        /// <summary>
        /// Identificador unico del jugador
        /// </summary>
        public int IdJugador { get; set; }

        /// <summary>
        /// Nombre del jugador
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// Fecha de nacimiento del jugador (debe tener mas de 10 años)
        /// </summary>
        public DateTime FechaNacimiento { get; set; }

        /// <summary>
        /// Nivel de experiencia del jugador (1-4)
        /// 1=Novato, 2=Estudiante(5 batallas), 3=Maestro(10 batallas), 4=Supremo(20 batallas)
        /// </summary>
        public int Nivel { get; set; }

        /// <summary>
        /// Moneda del juego - inicia con 100 cristales
        /// </summary>
        public int Cristales { get; set; }

        /// <summary>
        /// Contador de batallas ganadas - inicia en 0
        /// </summary>
        public int BatallasGanadas { get; set; }

        /// <summary>
        /// Se utiliza en el DataGridView para mostrar la descripcion en lugar del valor numerico
        /// </summary>
        public string NivelDescripcion
        {
            get
            {
                return Nivel switch
                {
                    1 => "Novato",
                    2 => "Estudiante",
                    3 => "Maestro",
                    4 => "Supremo",
                    _ => "Desconocido"
                };
            }
        }

        /// <summary>
        /// Propiedad calculada que devuelve la edad del jugador
        /// </summary>
        public int Edad
        {
            get
            {
                return DateTime.Now.Year - FechaNacimiento.Year;
            }
        }
    }
}