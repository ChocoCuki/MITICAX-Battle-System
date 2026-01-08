/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 23/9/2025
 * Descripcion: Clase de logica de negocio para gestionar las reglas y validaciones de las criaturas
*/

using ProyectoMITICAX.Entidades;
using ProyectoMITICAX.AccesoDatos;
using System;

namespace ProyectoMITICAX.LogicaNegocio
{
    /// <summary>
    /// Clase de logica de negocio para gestionar las operaciones y validaciones de las criaturas
    /// Contiene todas las reglas de negocio relacionadas con las criaturas
    /// </summary>
    public class CriaturasLogica
    {
        private CriaturasDatos criaturasDatos;

        /// <summary>
        /// Constructor que inicializa la capa de acceso a datos
        /// </summary>
        public CriaturasLogica()
        {
            criaturasDatos = new CriaturasDatos();
        }

        /// <summary>
        /// Registra una nueva criatura aplicando todas las validaciones de negocio
        /// </summary>
        /// <param name="criatura">Criatura a registrar</param>
        /// <returns>Mensaje de resultado de la operacion</returns>
        public string RegistrarCriatura(CriaturasEntidad criatura)
        {
            try
            {
                // Validar que todos los campos esten completos
                string validacion = ValidarDatosCriatura(criatura);
                if (validacion != "OK")
                {
                    return validacion;
                }

                // Validar que no exista el ID
                if (criaturasDatos.ExisteCriatura(criatura.IdCriatura))
                {
                    return "Error: Ya existe una criatura con ese ID.";
                }

                // Validar rango de costo segun nivel
                if (!ValidarCostoPorNivel(criatura.Nivel, criatura.Costo))
                {
                    return "Error: El costo no corresponde al nivel de la criatura. " + ObtenerRangoCosto(criatura.Nivel);
                }

                // Verificar si hay espacio en el arreglo
                if (criaturasDatos.ArregloLleno())
                {
                    return "No se pueden ingresar mas registros";
                }

                // Agregar la criatura
                if (criaturasDatos.AgregarCriatura(criatura, out string mensaje))
                {
                    return "El registro se ha ingresado correctamente";
                }
                else
                {
                    return "Error: No se pudo agregar la criatura.";
                }
            }
            catch (Exception ex)
            {
                return "Error inesperado: " + ex.Message;
            }
        }

        /// <summary>
        /// Valida todos los datos basicos de una criatura
        /// </summary>
        /// <param name="criatura">Criatura a validar</param>
        /// <returns>"OK" si es valida, mensaje de error si no</returns>
        private string ValidarDatosCriatura(CriaturasEntidad criatura)
        {
            if (criatura == null)
                return "Error: Los datos de la criatura son requeridos.";

            if (criatura.IdCriatura <= 0)
                return "Error: El ID de la criatura debe ser mayor a cero.";

            if (string.IsNullOrWhiteSpace(criatura.Nombre))
                return "Error: El nombre de la criatura es requerido.";

            if (!ValidarTipoCriatura(criatura.Tipo))
                return "Error: El tipo debe ser agua, tierra, aire o fuego.";

            if (!ValidarNivelCriatura(criatura.Nivel))
                return "Error: El nivel debe estar entre 1 y 5.";

            if (criatura.Poder <= 0)
                return "Error: El poder debe ser mayor a cero.";

            if (criatura.Resistencia <= 0)
                return "Error: La resistencia debe ser mayor a cero.";

            if (criatura.Costo <= 0)
                return "Error: El costo debe ser mayor a cero.";

            return "OK";
        }

        /// <summary>
        /// Valida que el tipo de criatura sea valido
        /// </summary>
        /// <param name="tipo">Tipo a validar</param>
        /// <returns>True si es valido, False si no</returns>
        private bool ValidarTipoCriatura(string tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo)) //TODO
                return false;

            string tipoLower = tipo.ToLower().Trim();
            return tipoLower == "agua" || tipoLower == "tierra" || tipoLower == "aire" || tipoLower == "fuego";
        }

        /// <summary>
        /// Valida que el nivel de criatura sea valido
        /// </summary>
        /// <param name="nivel">Nivel a validar</param>
        /// <returns>True si es valido (1-5), False si no</returns>
        private bool ValidarNivelCriatura(int nivel)
        {
            return nivel >= 1 && nivel <= 5;
        }

        /// <summary>
        /// Valida que el costo este dentro del rango correcto segun el nivel
        /// </summary>
        /// <param name="nivel">Nivel de la criatura</param>
        /// <param name="costo">Costo propuesto</param>
        /// <returns>True si esta en el rango correcto, False si no</returns>
        private bool ValidarCostoPorNivel(int nivel, int costo)
        {
            return nivel switch
            {
                1 => costo < 100,                    // Iniciado < 100
                2 => costo >= 100 && costo < 300,    // Aprendiz >= 100 y < 300
                3 => costo >= 300 && costo < 600,    // Estudiante >= 300 y < 600
                4 => costo >= 600 && costo < 1200,   // Avanzado >= 600 y < 1200
                5 => costo >= 1200,                  // Maestro >= 1200
                _ => false
            };
        }

        /// <summary>
        /// Obtiene el rango de costo permitido para un nivel
        /// </summary>
        /// <param name="nivel">Nivel de la criatura</param>
        /// <returns>Descripcion del rango de costo</returns>
        private string ObtenerRangoCosto(int nivel)
        {
            return nivel switch
            {
                1 => "Nivel Iniciado: debe ser menor a 100 cristales.",
                2 => "Nivel Aprendiz: debe estar entre 100 y 299 cristales.",
                3 => "Nivel Estudiante: debe estar entre 300 y 599 cristales.",
                4 => "Nivel Avanzado: debe estar entre 600 y 1199 cristales.",
                5 => "Nivel Maestro: debe ser 1200 cristales o más.",
                _ => "Nivel no valido."
            };
        }

        /// <summary>
        /// Obtiene todas las criaturas registradas
        /// </summary>
        /// <returns>Arreglo de criaturas registradas</returns>
        public CriaturasEntidad[] ObtenerCriaturas()
        {
            return criaturasDatos.ObtenerCriaturasRegistradas();
        }

        /// <summary>
        /// Busca una criatura por ID
        /// </summary>
        /// <param name="idCriatura">ID de la criatura</param>
        /// <returns>Criatura encontrada o null</returns>
        public CriaturasEntidad BuscarCriatura(int idCriatura)
        {
            return criaturasDatos.BuscarCriaturaPorId(idCriatura);
        }

        /// <summary>
        /// Obtiene la cantidad de criaturas registradas
        /// </summary>
        /// <returns>Numero de criaturas</returns>
        public int ObtenerCantidadCriaturas()
        {
            return criaturasDatos.ObtenerCantidadCriaturas();
        }

        /// <summary>
        /// Verifica si una criatura existe
        /// </summary>
        /// <param name="idCriatura">ID a verificar</param>
        /// <returns>True si existe, False si no</returns>
        public bool ExisteCriatura(int idCriatura)
        {
            return criaturasDatos.ExisteCriatura(idCriatura);
        }
    }
}