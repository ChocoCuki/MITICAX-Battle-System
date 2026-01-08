/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Místicas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 20/9/2025
 * Descripción: Clase de acceso a datos para gestionar el arreglo de criaturas
 */


using System;
using ProyectoMITICAX.Entidades;

namespace ProyectoMITICAX.AccesoDatos
{
    /// <summary>
    /// Clase de acceso a datos para gestionar el arreglo de criaturas.
    /// Maneja almacenamiento, validaciones, busqueda y consultas de criaturas.
    /// </summary>
    public class CriaturasDatos
    {
        // Arreglo estatico de criaturas con 20 posiciones (requisito del proyecto)
        private static CriaturasEntidad[] arregloCriaturas = new CriaturasEntidad[20];
        private static int contadorCriaturas = 0;

        /// <summary>
        /// Agrega una nueva criatura al arreglo validando rangos y requisitos.
        /// </summary>
        /// <param name="criatura">Objeto criatura a agregar.</param>
        /// <param name="mensaje">Mensaje de resultado (exito o error).</param>
        /// <returns>True si se agrego correctamente, False si hubo algun error.</returns>
        public bool AgregarCriatura(CriaturasEntidad criatura, out string mensaje)
        {
            try
            {
                // Validar espacio disponible
                if (contadorCriaturas >= arregloCriaturas.Length)
                {
                    mensaje = "No se pueden ingresar mas datos.";
                    return false;
                }

                // Validar objeto 
                if (criatura == null)
                {
                    mensaje = "Los datos de la criatura no pueden estar vacios.";
                    return false;
                }

                // Validar ID unico
                if (ExisteCriatura(criatura.IdCriatura))
                {
                    mensaje = $"Ya existe una criatura con el ID {criatura.IdCriatura}."; 
                    return false;
                }

                // Validar nombre
                if (string.IsNullOrWhiteSpace(criatura.Nombre))
                {
                    mensaje = "El nombre de la criatura es obligatorio.";
                    return false;
                }

                // Validar tipo
                string[] tiposValidos = { "agua", "tierra", "aire", "fuego" };
                if (Array.IndexOf(tiposValidos, criatura.Tipo?.ToLower()) < 0) // TODO 
                {
                    mensaje = "El tipo de criatura debe ser: agua, tierra, aire o fuego.";
                    return false;
                }

                // Validar nivel (1 a 5)
                if (criatura.Nivel < 1 || criatura.Nivel > 5)
                {
                    mensaje = "El nivel de la criatura debe estar entre 1 y 5.";
                    return false;
                }

                // Validar costo segun nivel
                if (!CostoValidoPorNivel(criatura.Nivel, criatura.Costo))
                {
                    mensaje = $"El costo {criatura.Costo} no corresponde al rango valido del nivel {criatura.NivelDescripcion}.";
                    return false;
                }

                // Si pasa todas las validaciones, se inserta
                arregloCriaturas[contadorCriaturas] = criatura;
                contadorCriaturas++;
                mensaje = "El registro se ha ingresado correctamente.";
                return true;
            }
            catch (Exception ex)
            {
                mensaje = $"Error inesperado al agregar criatura: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Verifica si el costo corresponde al rango del nivel de la criatura.
        /// </summary>
        private bool CostoValidoPorNivel(int nivel, int costo)
        {
            return nivel switch
            {
                1 => costo < 100,
                2 => costo >= 100 && costo < 300,
                3 => costo >= 300 && costo < 600,
                4 => costo >= 600 && costo < 1200,
                5 => costo >= 1200,
                _ => false
            };
        }

        /// <summary>
        /// Devuelve todas las criaturas (incluye posiciones vacias).
        /// </summary>
        public CriaturasEntidad[] ObtenerTodasLasCriaturas()
        {
            return (CriaturasEntidad[])arregloCriaturas.Clone(); // copia para no modificar el original //TODO
        }

        /// <summary>
        /// Devuelve solo las criaturas registradas (sin posiciones vacias).
        /// </summary>
        public CriaturasEntidad[] ObtenerCriaturasRegistradas()
        {
            CriaturasEntidad[] criaturasRegistradas = new CriaturasEntidad[contadorCriaturas];
            for (int i = 0; i < contadorCriaturas; i++)
            {
                criaturasRegistradas[i] = arregloCriaturas[i];
            }
            return criaturasRegistradas;
        }

        /// <summary>
        /// Busca una criatura por su ID.
        /// </summary>
        /// <param name="idCriatura">ID a buscar.</param>
        /// <returns>La criatura si existe, null si no.</returns>
        public CriaturasEntidad BuscarCriaturaPorId(int idCriatura)
        {
            for (int i = 0; i < contadorCriaturas; i++)
            {
                if (arregloCriaturas[i] != null && arregloCriaturas[i].IdCriatura == idCriatura)
                {
                    return arregloCriaturas[i];
                }
            }
            return null;
        }

        /// <summary>
        /// Verifica si existe una criatura con un ID especifico.
        /// </summary>
        public bool ExisteCriatura(int idCriatura)
        {
            return BuscarCriaturaPorId(idCriatura) != null;
        }

        /// <summary>
        /// Devuelve la cantidad de criaturas registradas.
        /// </summary>
        public int ObtenerCantidadCriaturas()
        {
            return contadorCriaturas;
        }

        /// <summary>
        /// Verifica si el arreglo ya esta lleno.
        /// </summary>
        public bool ArregloLleno()
        {
            return contadorCriaturas >= arregloCriaturas.Length;
        }
    }
}

