/*
  * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 20/9/2025
 * Descripcion: Clase entidad para representar las criaturas del juego
 */

namespace ProyectoMITICAX.Entidades
{
    /// <summary>
    /// Clase entidad para representar una criatura en el sistema de batallas 
    /// Contiene todas las propiedades para definir una criatura 
    /// </summary>
    public class CriaturasEntidad
    {
        /// <summary>
        /// Id unico de la criatura 
        /// </summary>
        public int IdCriatura { get; set; }

        /// <summary>
        /// Nombre de la criatura
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// Tipo de criatura: agua, tierra, aire o fuego
        /// </summary>
        public string Tipo { get; set; }

        /// <summary>
        /// Nivel de la criatura (1-5)
        /// 1=Iniciado, 2=Aprendiz, 3=Estudiante, 4=Avanzado, 5=Maestro
        /// </summary>
        public int Nivel { get; set; }

        /// <summary>
        /// Nivel de fuerza de la criatura
        /// </summary>
        public int Poder { get; set; }

        /// <summary>
        /// Nivel de resistencia de los ataques
        /// </summary>
        public int Resistencia { get; set; }

        /// <summary>
        /// Valor de la criatura en cristales
        /// Rango segun nivel: Iniciado<100, Aprendiz>=100y<300, Estudiante>=300y<600, Avanzado>=600y<1200, Maestro>=1200
        /// </summary>
        public int Costo { get; set; }

        /// <summary>
        /// Se utiliza en el DataGridView para mostrar la descripcion en lugar del valor numerico
        /// </summary>
        public string NivelDescripcion
        {
            get
            {
                return Nivel switch
                {
                    1 => "Iniciado",
                    2 => "Aprendiz",
                    3 => "Estudiante",
                    4 => "Avanzado",
                    5 => "Maestro",
                    _ => "Desconocido"
                };
            }
        }
    }
}