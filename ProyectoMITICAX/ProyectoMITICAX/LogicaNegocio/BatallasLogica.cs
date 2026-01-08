/*
 * Universidad Estatal a Distancia (UNED) - III Cuatrimestre 2025
 * Proyecto 1: Sistema de Batallas con Criaturas Misticas - MITICAX
 * Estudiante: Saul Cordero Campos
 * Fecha: 23/9/2025
 * Descripcion: Clase de logica de negocio para gestionar las batallas y su mecanica de combate
*/

using ProyectoMITICAX.Entidades;
using ProyectoMITICAX.AccesoDatos;
using System;

namespace ProyectoMITICAX.LogicaNegocio
{
    /// <summary>
    /// Clase de logica de negocio para gestionar las batallas y la mecanica de combate
    /// Incluye la logica completa de rondas y determinacion de los ganadores
    /// </summary>
    public class BatallasLogica
    {
        private BatallasDatos batallasDatos;
        private RondasDatos rondasDatos;
        private JugadoresLogica jugadoresLogica;
        private EquiposLogica equiposLogica;
        private InventarioJugadorLogica inventarioLogica;

        /// <summary>
        /// Verifica si existe una batalla
        /// </summary>
        /// <param name="idBatalla">ID a verificar</param>
        /// <returns>True si existe, False si no</returns>
        public bool ExisteBatalla(int idBatalla)
        {
            return batallasDatos.ExisteBatalla(idBatalla);
        }

        /// <summary>
        /// Obtiene la cantidad de batallas registradas
        /// </summary>
        /// <returns>Numero de batallas</returns>
        public int ObtenerCantidadBatallas()
        {
            return batallasDatos.ObtenerCantidadBatallas();
        }
        ///<summary>
        /// Constructor que inicializa todas las capas relacionadas
        /// </summary>
        public BatallasLogica()
    {
        batallasDatos = new BatallasDatos();
        rondasDatos = new RondasDatos();
        jugadoresLogica = new JugadoresLogica();
        equiposLogica = new EquiposLogica();
        inventarioLogica = new InventarioJugadorLogica();
    }

    /// <summary>
    /// Inicia una nueva batalla entre dos jugadores
    /// </summary>
    /// <param name="batalla">Datos de la batalla a iniciar</param>
    /// <returns>Mensaje de resultado de la operacion</returns>
    public string IniciarBatalla(BatallaEntidad batalla)
    {
        try
        {
            // Validar datos basicos
            string validacion = ValidarDatosBatalla(batalla);
            if (validacion != "OK")
            {
                return validacion;
            }

            // Establecer fecha actual
            batalla.Fecha = DateTime.Now;
            batalla.Ganador = 0; // Se establecera despues de las rondas

            // Verificar espacio en arreglo
            if (batallasDatos.ArregloLleno())
            {
                return "No se pueden ingresar mas registros";
            }

            // Agregar batalla
            if (!batallasDatos.AgregarBatalla(batalla, out string mensaje))
            {
                return "Error: No se pudo registrar la batalla.";
            }

            // Ejecutar las 3 rondas automaticamente
            string resultadoRondas = EjecutarRondasBatalla(batalla);
            if (resultadoRondas != "OK")
            {
                return resultadoRondas;
            }

            return "El registro se ha ingresado correctamente";
        }
        catch (Exception ex)
        {
            return "Error inesperado: " + ex.Message;
        }
    }

    /// <summary>
    /// Valida todos los datos basicos de una batalla
    /// </summary>
    /// <param name="batalla">Batalla a validar</param>
    /// <returns>"OK" si es valida, mensaje de error si no</returns>
    private string ValidarDatosBatalla(BatallaEntidad batalla)
    {
        if (batalla == null)
            return "Error: Los datos de la batalla son requeridos.";

        if (batalla.IdBatalla <= 0)
            return "Error: El ID de la batalla debe ser mayor a cero.";

        if (batallasDatos.ExisteBatalla(batalla.IdBatalla))
            return "Error: Ya existe una batalla con ese ID.";

        if (batalla.IdJugador1 <= 0 || batalla.IdJugador2 <= 0)
            return "Error: Los IDs de los jugadores deben ser mayor a cero.";

        if (batalla.IdJugador1 == batalla.IdJugador2)
            return "Error: Un jugador no puede batallar contra el mismo.";

        if (!jugadoresLogica.ExisteJugador(batalla.IdJugador1))
            return "Error: El primer jugador no existe.";

        if (!jugadoresLogica.ExisteJugador(batalla.IdJugador2))
            return "Error: El segundo jugador no existe.";

        if (!equiposLogica.ValidarEquipoPertenece(batalla.IdJugador1, batalla.IdEquipo1))
            return "Error: El primer equipo no pertenece al primer jugador.";

        if (!equiposLogica.ValidarEquipoPertenece(batalla.IdJugador2, batalla.IdEquipo2))
            return "Error: El segundo equipo no pertenece al segundo jugador.";

        return "OK";
    }

    /// <summary>
    /// Ejecuta las 3 rondas de una batalla automaticamente //TODO
    /// </summary>
    /// <param name="batalla">Batalla en curso</param>
    /// <returns>"OK" si se ejecutaron correctamente, mensaje de error si no</returns>
    private string EjecutarRondasBatalla(BatallaEntidad batalla)
    {
        try
        {
            int[] criaturasUsadasJ1 = new int[3]; // Para no repetir criaturas
            int[] criaturasUsadasJ2 = new int[3];
            int contadorUsadasJ1 = 0, contadorUsadasJ2 = 0;

            int rondasGanadasJ1 = 0, rondasGanadasJ2 = 0;

            // Ejecutar 3 rondas
            for (int numeroRonda = 1; numeroRonda <= 3; numeroRonda++)
            {
                // Seleccionar criaturas aleatorias (sin repetir)
                int criaturaJ1 = equiposLogica.SeleccionarCriaturaAleatoria(batalla.IdEquipo1,
                    ObtenerSubarreglo(criaturasUsadasJ1, contadorUsadasJ1));
                int criaturaJ2 = equiposLogica.SeleccionarCriaturaAleatoria(batalla.IdEquipo2,
                    ObtenerSubarreglo(criaturasUsadasJ2, contadorUsadasJ2));

                if (criaturaJ1 == -1 || criaturaJ2 == -1)
                {
                    return "Error: No se pudo seleccionar criaturas para la ronda.";
                }

                // Marcar criaturas como usadas
                criaturasUsadasJ1[contadorUsadasJ1] = criaturaJ1;
                criaturasUsadasJ2[contadorUsadasJ2] = criaturaJ2;
                contadorUsadasJ1++;
                contadorUsadasJ2++;

                // Determinar ganador de la ronda
                int ganadorRonda = DeterminarGanadorRonda(batalla.IdJugador1, criaturaJ1,
                                                        batalla.IdJugador2, criaturaJ2);

                // Crear registro de ronda
                RondasEntidad ronda = new RondasEntidad
                {
                    IdRonda = numeroRonda,
                    IdBatalla = batalla.IdBatalla,
                    IdJugador1 = batalla.IdJugador1,
                    IdCriatura1 = criaturaJ1,
                    IdJugador2 = batalla.IdJugador2,
                    IdCriatura2 = criaturaJ2,
                    GanadorRonda = ganadorRonda
                };

                // Agregar ronda
                if (!rondasDatos.AgregarRonda(ronda, out string mensaje))
                {
                    return "Error: No se pudo registrar la ronda " + numeroRonda;
                }

                // Procesar efectos de la ronda
                ProcesarEfectosRonda(ganadorRonda, criaturaJ1, criaturaJ2, batalla.IdJugador1, batalla.IdJugador2);

                // Contar rondas ganadas
                if (ganadorRonda == batalla.IdJugador1)
                    rondasGanadasJ1++;
                else
                    rondasGanadasJ2++;
            }

            // Determinar ganador de la batalla
            int ganadorBatalla = (rondasGanadasJ1 >= 2) ? batalla.IdJugador1 : batalla.IdJugador2;

            // Actualizar batalla con ganador
            batalla.Ganador = ganadorBatalla;
            batallasDatos.ActualizarBatalla(batalla);

            // Procesar efectos de batalla ganada
            jugadoresLogica.ProcesarBatallaGanada(ganadorBatalla, 30);

            return "OK";
        }
        catch (Exception ex)
        {
            return "Error ejecutando rondas: " + ex.Message;
        }
    }

    /// <summary>
    /// Determina el ganador de una ronda segun las reglas de combate
    /// </summary>
    /// <param name="idJugador1">ID del primer jugador</param>
    /// <param name="idCriatura1">ID de la criatura del primer jugador</param>
    /// <param name="idJugador2">ID del segundo jugador</param>
    /// <param name="idCriatura2">ID de la criatura del segundo jugador</param>
    /// <returns>ID del jugador ganador de la ronda</returns>
    private int DeterminarGanadorRonda(int idJugador1, int idCriatura1, int idJugador2, int idCriatura2)
    {
        try
        {
            // Obtener estadisticas de las criaturas del inventario
            InventarioJugadorEntidad criatura1 = inventarioLogica.BuscarCriaturaEnInventario(idJugador1, idCriatura1);
            InventarioJugadorEntidad criatura2 = inventarioLogica.BuscarCriaturaEnInventario(idJugador2, idCriatura2);

            if (criatura1 == null || criatura2 == null)
            {
                // Si no se pueden obtener las criaturas, ganador aleatorio
                Random random = new Random();
                return random.Next(2) == 0 ? idJugador1 : idJugador2;
            }

            // Determinar quien ataca primero aleatoriamente
            Random rand = new Random();
            bool primerAtacante = rand.Next(2) == 0; // true = criatura1 ataca primero

            int poder1 = criatura1.Poder;
            int resistencia1 = criatura1.Resistencia;
            int poder2 = criatura2.Poder;
            int resistencia2 = criatura2.Resistencia;

            if (primerAtacante)
            {
                // Criatura1 ataca primero
                int resultado1 = resistencia2 - poder1;
                if (resultado1 <= 0)
                {
                    return idJugador1; // Criatura1 gana
                }

                // Contraataque de criatura2
                int resultado2 = resistencia1 - poder2;
                if (resultado2 <= 0)
                {
                    return idJugador2; // Criatura2 gana
                }
            }
            else
            {
                // Criatura2 ataca primero
                int resultado2 = resistencia1 - poder2;
                if (resultado2 <= 0)
                {
                    return idJugador2; // Criatura2 gana
                }

                // Contraataque de criatura1
                int resultado1 = resistencia2 - poder1;
                if (resultado1 <= 0)
                {
                    return idJugador1; // Criatura1 gana
                }
            }

            // Si ninguna logra vencer, calcular remanente de poder
            int remanente1 = poder1 - resistencia2;
            int remanente2 = poder2 - resistencia1;

            if (remanente1 > remanente2)
            {
                return idJugador1;
            }
            else if (remanente2 > remanente1)
            {
                return idJugador2;
            }
            else
            {
                // Si son iguales, ganador aleatorio
                return rand.Next(2) == 0 ? idJugador1 : idJugador2;
            }
        }
        catch
        {
            // En caso de error, ganador aleatorio
            Random random = new Random();
            return random.Next(2) == 0 ? idJugador1 : idJugador2;
        }
    }

    /// <summary>
    /// Procesa los efectos de una ronda (cristales y poder)
    /// </summary>
    /// <param name="ganadorRonda">ID del jugador ganador</param>
    /// <param name="criaturaJ1">ID de criatura del jugador 1</param>
    /// <param name="criaturaJ2">ID de criatura del jugador 2</param>
    /// <param name="idJugador1">ID del jugador 1</param>
    /// <param name="idJugador2">ID del jugador 2</param>
    private void ProcesarEfectosRonda(int ganadorRonda, int criaturaJ1, int criaturaJ2, int idJugador1, int idJugador2)
    {
        try
        {
            // Dar cristales al ganador de la ronda
            jugadoresLogica.ProcesarRondaGanada(ganadorRonda, 10);

            // Aumentar poder de la criatura ganadora
            if (ganadorRonda == idJugador1)
            {
                inventarioLogica.AumentarPoderCriatura(idJugador1, criaturaJ1, 5);
            }
            else
            {
                inventarioLogica.AumentarPoderCriatura(idJugador2, criaturaJ2, 5);
            }
        }
        catch (Exception ex)
        {
            // En caso de error, continuar sin procesar efectos
            Console.WriteLine("Error procesando efectos: " + ex.Message);
        }
    }

    /// <summary>
    /// Obtiene un subarreglo con elementos validos
    /// </summary>
    /// <param name="arreglo">Arreglo original</param>
    /// <param name="cantidad">Cantidad de elementos validos</param>
    /// <returns>Subarreglo con solo elementos validos</returns>
    private int[] ObtenerSubarreglo(int[] arreglo, int cantidad)
    {
            if (cantidad == 0) return null;

        int[] subarreglo = new int[cantidad];
        for (int i = 0; i < cantidad; i++)
        {
            subarreglo[i] = arreglo[i];
        }
        return subarreglo;
    }

    /// <summary>
    /// Obtiene todas las batallas registradas
    /// </summary>
    /// <returns>Arreglo de batallas</returns>
    public BatallaEntidad[] ObtenerBatallas()
    {
        return batallasDatos.ObtenerBatallasRegistradas();
    }

    /// <summary>
    /// Busca una batalla por ID
    /// </summary>
    /// <param name="idBatalla">ID de la batalla</param>
    /// <returns>Batalla encontrada o null</returns>
    public BatallaEntidad BuscarBatalla(int idBatalla)
    {
        return batallasDatos.BuscarBatallaPorId(idBatalla);
    }

    /// <summary>
    /// Obtiene las batallas de un jugador
    /// </summary>
    /// <param name="idJugador">ID del jugador</param>
    /// <returns>Arreglo de batallas del jugador</returns>
    public BatallaEntidad[] ObtenerBatallasPorJugador(int idJugador)
    {
        return batallasDatos.ObtenerBatallasPorJugador(idJugador);

        }
    }
}
