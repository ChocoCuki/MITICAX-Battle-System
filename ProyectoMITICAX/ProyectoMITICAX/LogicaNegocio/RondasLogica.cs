/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 27/9/2025
 * Descripcion: Clase de logica de negocio para gestionar las rondas de las batallas
*/

using ProyectoMITICAX.Entidades;
using ProyectoMITICAX.AccesoDatos;
using System;

namespace ProyectoMITICAX.LogicaNegocio
{
    /// <summary>
    /// Clase de logica de negocio para gestionar las operaciones y consultas de rondas
    /// Maneja la consulta y analisis de rondas de batallas
    /// </summary>
    public class RondasLogica
    {
        private RondasDatos rondasDatos;
        private BatallasDatos batallasDatos;
        private JugadoresLogica jugadoresLogica;

        /// <summary>
        /// Constructor que inicializa las capas de acceso a datos relacionadas
        /// </summary>
        public RondasLogica()
        {
            rondasDatos = new RondasDatos();
            batallasDatos = new BatallasDatos();
            jugadoresLogica = new JugadoresLogica();
        }

        /// <summary>
        /// Obtiene todas las rondas registradas en el sistema
        /// </summary>
        /// <returns>Arreglo con todas las rondas</returns>
        public RondasEntidad[] ObtenerTodasLasRondas()
        {
            return rondasDatos.ObtenerRondasRegistradas();
        }

        /// <summary>
        /// Obtiene las rondas de una batalla especifica
        /// </summary>
        /// <param name="idBatalla">ID de la batalla</param>
        /// <returns>Arreglo con las rondas de la batalla</returns>
        public RondasEntidad[] ObtenerRondasPorBatalla(int idBatalla)
        {
            return rondasDatos.ObtenerRondasPorBatalla(idBatalla);
        }

        /// <summary>
        /// Busca una ronda especifica por batalla y numero de ronda
        /// </summary>
        /// <param name="idBatalla">ID de la batalla</param>
        /// <param name="numeroRonda">Numero de ronda (1, 2 o 3)</param>
        /// <returns>Ronda encontrada o null</returns>
        public RondasEntidad BuscarRonda(int idBatalla, int numeroRonda)
        {
            // Validar que el numero de ronda sea valido
            if (numeroRonda < 1 || numeroRonda > 3)
            {
                return null;
            }

            return rondasDatos.BuscarRonda(idBatalla, numeroRonda);
        }

        /// <summary>
        /// Obtiene el detalle completo de las rondas de una batalla con informacion adicional //TODO
        /// </summary>
        /// <param name="idBatalla">ID de la batalla</param>
        /// <returns>String con el detalle de las rondas</returns>
        public string ObtenerDetalleRondasBatalla(int idBatalla)
        {
            try
            {
                BatallaEntidad batalla = batallasDatos.BuscarBatallaPorId(idBatalla);
                if (batalla == null)
                {
                    return "Batalla no encontrada.";
                }

                JugadorEntidad jugador1 = jugadoresLogica.BuscarJugador(batalla.IdJugador1);
                JugadorEntidad jugador2 = jugadoresLogica.BuscarJugador(batalla.IdJugador2);

                if (jugador1 == null || jugador2 == null)
                {
                    return "Error: No se pudieron obtener los datos de los jugadores.";
                }

                RondasEntidad[] rondas = ObtenerRondasPorBatalla(idBatalla);
                if (rondas.Length == 0)
                {
                    return "No hay rondas registradas para esta batalla.";
                }

                string detalle = $"=== DETALLE DE BATALLA {idBatalla} ===\n";
                detalle += $"Jugador 1: {jugador1.Nombre} (ID: {jugador1.IdJugador})\n";
                detalle += $"Jugador 2: {jugador2.Nombre} (ID: {jugador2.IdJugador})\n";
                detalle += $"Fecha: {batalla.Fecha:dd/MM/yyyy HH:mm}\n\n";

                int rondasJ1 = 0, rondasJ2 = 0;

                foreach (RondasEntidad ronda in rondas)
                {
                    if (ronda != null)
                    {
                        detalle += $"--- RONDA {ronda.IdRonda} ---\n";
                        detalle += $"Criatura J1: {ronda.IdCriatura1}\n";
                        detalle += $"Criatura J2: {ronda.IdCriatura2}\n";

                        string ganadorNombre = (ronda.GanadorRonda == batalla.IdJugador1) ? jugador1.Nombre : jugador2.Nombre;
                        detalle += $"Ganador: {ganadorNombre} (ID: {ronda.GanadorRonda})\n\n";

                        if (ronda.GanadorRonda == batalla.IdJugador1)
                            rondasJ1++;
                        else
                            rondasJ2++;
                    }
                }

                detalle += "=== RESULTADO FINAL ===\n";
                detalle += $"{jugador1.Nombre}: {rondasJ1} rondas ganadas\n";
                detalle += $"{jugador2.Nombre}: {rondasJ2} rondas ganadas\n";

                string ganadorFinal = (batalla.Ganador == batalla.IdJugador1) ? jugador1.Nombre : jugador2.Nombre;
                detalle += $"GANADOR DE LA BATALLA: {ganadorFinal}\n";

                return detalle;
            }
            catch (Exception ex)
            {
                return "Error obteniendo detalle: " + ex.Message;
            }
        }

        /// <summary>
        /// Obtiene las estadisticas de un jugador en las rondas //TODO
        /// </summary>
        /// <param name="idJugador">ID del jugador</param>
        /// <returns>String con estadisticas del jugador</returns>
        public string ObtenerEstadisticasJugador(int idJugador)
        {
            try
            {
                JugadorEntidad jugador = jugadoresLogica.BuscarJugador(idJugador);
                if (jugador == null)
                {
                    return "Jugador no encontrado.";
                }

                RondasEntidad[] todasLasRondas = rondasDatos.ObtenerRondasRegistradas();
                int rondasParticipadas = 0;
                int rondasGanadas = 0;

                foreach (RondasEntidad ronda in todasLasRondas)
                {
                    if (ronda != null)
                    {
                        if (ronda.IdJugador1 == idJugador || ronda.IdJugador2 == idJugador)
                        {
                            rondasParticipadas++;
                            if (ronda.GanadorRonda == idJugador)
                            {
                                rondasGanadas++;
                            }
                        }
                    }
                }

                double porcentajeVictoria = rondasParticipadas > 0 ? (double)rondasGanadas / rondasParticipadas * 100 : 0;

                string estadisticas = $"=== ESTADISTICAS DE {jugador.Nombre} ===\n";
                estadisticas += $"Rondas participadas: {rondasParticipadas}\n";
                estadisticas += $"Rondas ganadas: {rondasGanadas}\n";
                estadisticas += $"Rondas perdidas: {rondasParticipadas - rondasGanadas}\n";
                estadisticas += $"Porcentaje de victoria en rondas: {porcentajeVictoria:F1}%\n";
                estadisticas += $"Batallas ganadas: {jugador.BatallasGanadas}\n";
                estadisticas += $"Nivel actual: {jugador.NivelDescripcion}\n";
                estadisticas += $"Cristales actuales: {jugador.Cristales}\n";

                return estadisticas;
            }
            catch (Exception ex)
            {
                return "Error obteniendo estadisticas: " + ex.Message;
            }
        }

        /// <summary>
        /// Cuenta las rondas ganadas por un jugador en una batalla especifica
        /// </summary>
        /// <param name="idBatalla">ID de la batalla</param>
        /// <param name="idJugador">ID del jugador</param>
        /// <returns>Numero de rondas ganadas</returns>
        public int ContarRondasGanadasPorJugador(int idBatalla, int idJugador)
        {
            return rondasDatos.ContarRondasGanadasPorJugador(idBatalla, idJugador);
        }

        /// <summary>
        /// Verifica si una ronda especifica existe
        /// </summary>
        /// <param name="idBatalla">ID de la batalla</param>
        /// <param name="numeroRonda">Numero de ronda</param>
        /// <returns>True si existe, False si no</returns>
        public bool ExisteRonda(int idBatalla, int numeroRonda)
        {
            return rondasDatos.ExisteRonda(idBatalla, numeroRonda);
        }

        /// <summary>
        /// Obtiene la cantidad total de rondas registradas
        /// </summary>
        /// <returns>Numero total de rondas</returns>
        public int ObtenerCantidadRondas()
        {
            return rondasDatos.ObtenerCantidadRondas();
        }

        /// <summary>
        /// Obtiene la cantidad de rondas de una batalla especifica
        /// </summary>
        /// <param name="idBatalla">ID de la batalla</param>
        /// <returns>Numero de rondas de la batalla</returns>
        public int ObtenerCantidadRondasPorBatalla(int idBatalla)
        {
            return rondasDatos.ObtenerCantidadRondasPorBatalla(idBatalla);
        }

        /// <summary>
        /// Valida que una batalla tenga las 3 rondas completas
        /// </summary>
        /// <param name="idBatalla">ID de la batalla</param>
        /// <returns>True si tiene 3 rondas, False si no</returns>
        public bool BatallaTieneRondasCompletas(int idBatalla)
        {
            return ObtenerCantidadRondasPorBatalla(idBatalla) == 3;
        }

        /// <summary>
        /// Obtiene un resumen de todas las batallas y sus resultados
        /// </summary>
        /// <returns>String con resumen de batallas</returns>
        public string ObtenerResumenBatallas()
        {
            try
            {
                BatallaEntidad[] batallas = batallasDatos.ObtenerBatallasRegistradas();
                if (batallas.Length == 0)
                {
                    return "No hay batallas registradas.";
                }

                string resumen = "=== RESUMEN DE TODAS LAS BATALLAS ===\n\n";

                foreach (BatallaEntidad batalla in batallas)
                {
                    if (batalla != null)
                    {
                        JugadorEntidad j1 = jugadoresLogica.BuscarJugador(batalla.IdJugador1);
                        JugadorEntidad j2 = jugadoresLogica.BuscarJugador(batalla.IdJugador2);
                        JugadorEntidad ganador = jugadoresLogica.BuscarJugador(batalla.Ganador);

                        if (j1 != null && j2 != null && ganador != null)
                        {
                            int rondasJ1 = ContarRondasGanadasPorJugador(batalla.IdBatalla, batalla.IdJugador1);
                            int rondasJ2 = ContarRondasGanadasPorJugador(batalla.IdBatalla, batalla.IdJugador2);

                            resumen += $"Batalla {batalla.IdBatalla}: {j1.Nombre} vs {j2.Nombre}\n";
                            resumen += $"Resultado: {rondasJ1}-{rondasJ2} | Ganador: {ganador.Nombre}\n";
                            resumen += $"Fecha: {batalla.Fecha:dd/MM/yyyy HH:mm}\n\n";
                        }
                    }
                }

                return resumen;
            }
            catch (Exception ex)
            {
                return "Error generando resumen: " + ex.Message;
            }
        }
    }
}