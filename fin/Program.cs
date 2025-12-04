using System;

class Cafeteria
{
    // --- 1. ESTRUCTURAS DE DATOS ---

    // Estructura para definir un Combo (Nombre y Precio)
    public struct Combo
    {
        public string Nombre;
        public double Precio;
    }

    // Estructura para almacenar una Reserva (el dato en cada celda de la matriz)
    public struct Reserva
    {
        // Usamos false para libre, true para ocupada
        public bool EstaReservada;
        public string NombreEstudiante; // Requisito de manejo de cadenas
        public int IdComboElegido;     // Índice del combo en el MenuCombos
    }

    // --- 2. DATOS GLOBALES ---

    private const int MAX_CUPOS = 20;
    private const int NUM_TURNOS = 2; // 0 = Mañana, 1 = Tarde
    private static readonly string[] NombresTurnos = { "Mañana", "Tarde" };

    // Definición de los combos iniciales (mínimo 3)
    private static readonly Combo[] MenuCombos = new Combo[]
    {
        new Combo { Nombre = "Combo 1: Café + Pan", Precio = 5.50 },
        new Combo { Nombre = "Combo 2: Jugo + Sándwich", Precio = 7.00 },
        new Combo { Nombre = "Combo 3: Bebida + Ensalada", Precio = 8.50 }
    };

    // La matriz 2D de Reservas: [Turno, Cupo]
    private static Reserva[,] MatrizReservas = new Reserva[NUM_TURNOS, MAX_CUPOS];

    // --- 3. FUNCIONES DE INTERACCIÓN Y MENÚ ---

    static void MostrarMenuPrincipal()
    {
        Console.Clear();
        Console.WriteLine("==============================================");
        Console.WriteLine("    CAFETERÍA UPN - SISTEMA DE RESERVAS       ");
        Console.WriteLine("==============================================");
        Console.WriteLine("1. Registrar Reserva");
        Console.WriteLine("2. Cancelar Reserva");
        Console.WriteLine("3. Listar Reservas por Turno");
        Console.WriteLine("4. Reportes (Ingresos)");
        Console.WriteLine("5. Buscar Reserva por Nombre");
        Console.WriteLine("6. Mostrar Menú de Combos");
        Console.WriteLine("7. Salir");
        Console.WriteLine("==============================================");
        Console.Write("Seleccione una opción: ");
    }

    // --- 4. FUNCIONES REQUERIDAS ---

    static void MostrarMenuDeCombos()
    {
        Console.Clear();
        Console.WriteLine("--- MENÚ DE COMBOS DISPONIBLES ---");
        for (int i = 0; i < MenuCombos.Length; i++)
        {
            // Muestra el índice (ID) del combo + 1
            Console.WriteLine($"{i + 1}. {MenuCombos[i].Nombre} - Precio: S/. {MenuCombos[i].Precio:F2}");
        }
        Console.WriteLine("----------------------------------");
        Console.WriteLine("\nPresione ENTER para volver al menú principal...");
        Console.ReadLine();
    }

    static void RegistrarReserva()
    {
        Console.Clear();
        Console.WriteLine("--- REGISTRAR NUEVA RESERVA ---");

        // 1. Elegir Turno
        int turno = -1;
        while (turno < 0 || turno > 1)
        {
            Console.Write("Seleccione el turno (0 para Mañana / 1 para Tarde): ");
            if (!int.TryParse(Console.ReadLine(), out turno) || turno < 0 || turno > 1)
            {
                Console.WriteLine("Turno no válido. Intente de nuevo.");
                turno = -1;
            }
        }
        string nombreTurno = NombresTurnos[turno];

        // 2. Validar Cupo por Turno
        int cupoDisponible = -1;
        for (int i = 0; i < MAX_CUPOS; i++)
        {
            if (!MatrizReservas[turno, i].EstaReservada)
            {
                cupoDisponible = i;
                break;
            }
        }

        if (cupoDisponible == -1)
        {
            Console.WriteLine($"\n❌ Lo sentimos, el turno de {nombreTurno} ya no tiene cupos ({MAX_CUPOS} reservas completas).");
            Console.WriteLine("\nPresione ENTER para continuar...");
            Console.ReadLine();
            return;
        }

        // 3. Tomar Datos del Estudiante
        Console.Write("Ingrese el nombre completo del estudiante: ");
        string nombreEstudiante = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(nombreEstudiante))
        {
            Console.WriteLine("El nombre no puede estar vacío. Cancelando reserva.");
            return;
        }

        // 4. Elegir Combo
        MostrarMenuDeCombos();
        int idCombo = -1;
        while (idCombo < 1 || idCombo > MenuCombos.Length)
        {
            Console.Write($"\nSeleccione el número del Combo (1 a {MenuCombos.Length}): ");
            if (!int.TryParse(Console.ReadLine(), out idCombo) || idCombo < 1 || idCombo > MenuCombos.Length)
            {
                Console.WriteLine("Opción de combo no válida. Intente de nuevo.");
                idCombo = -1;
            }
        }

        // 5. Registrar en la Matriz
        MatrizReservas[turno, cupoDisponible] = new Reserva
        {
            EstaReservada = true,
            NombreEstudiante = nombreEstudiante,
            IdComboElegido = idCombo - 1 // Se guarda el índice (0, 1, 2...)
        };

        Console.WriteLine($"\n✅ Reserva registrada con éxito para {nombreEstudiante} en el turno de {nombreTurno} (Cupo #{cupoDisponible + 1}).");
        Console.WriteLine("\nPresione ENTER para continuar...");
        Console.ReadLine();
    }

    static void CancelarReserva()
    {
        Console.Clear();
        Console.WriteLine("--- CANCELAR RESERVA ---");

        Console.Write("Ingrese el nombre del estudiante cuya reserva desea cancelar: ");
        string nombreBuscar = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nombreBuscar))
        {
            Console.WriteLine("El nombre no puede estar vacío.");
            return;
        }

        bool encontrada = false;

        // Iterar sobre la matriz 2D (Turnos x Cupos)
        for (int i = 0; i < NUM_TURNOS; i++) // Filas (Turnos)
        {
            for (int j = 0; j < MAX_CUPOS; j++) // Columnas (Cupos)
            {
                if (MatrizReservas[i, j].EstaReservada &&
                    MatrizReservas[i, j].NombreEstudiante.Equals(nombreBuscar, StringComparison.OrdinalIgnoreCase))
                {
                    // Cancelar la reserva (vaciar la celda)
                    MatrizReservas[i, j] = new Reserva { EstaReservada = false };

                    Console.WriteLine($"\n✅ Reserva de {nombreBuscar} en el turno de {NombresTurnos[i]} (Cupo #{j + 1}) ha sido cancelada.");
                    encontrada = true;
                    // Salimos de ambos bucles una vez que se encuentra y cancela la reserva
                    i = NUM_TURNOS;
                    break;
                }
            }
        }

        if (!encontrada)
        {
            Console.WriteLine($"\n❌ No se encontró una reserva a nombre de '{nombreBuscar}'.");
        }

        Console.WriteLine("\nPresione ENTER para continuar...");
        Console.ReadLine();
    }

    static void ListarReservasPorTurno()
    {
        Console.Clear();
        Console.WriteLine("--- LISTADO DE RESERVAS POR TURNO ---");

        // Iterar sobre los turnos (filas de la matriz)
        for (int i = 0; i < NUM_TURNOS; i++)
        {
            Console.WriteLine($"\n>>> TURNO: {NombresTurnos[i]} <<<");
            int reservasContadas = 0;

            // Iterar sobre los cupos (columnas de la matriz)
            for (int j = 0; j < MAX_CUPOS; j++)
            {
                if (MatrizReservas[i, j].EstaReservada)
                {
                    int idCombo = MatrizReservas[i, j].IdComboElegido;
                    Console.WriteLine($"- Cupo #{j + 1}: {MatrizReservas[i, j].NombreEstudiante} | Combo: {MenuCombos[idCombo].Nombre}");
                    reservasContadas++;
                }
            }

            if (reservasContadas == 0)
            {
                Console.WriteLine("No hay reservas registradas en este turno.");
            }
            Console.WriteLine($"Cupos Ocupados: {reservasContadas} / {MAX_CUPOS}");
        }

        Console.WriteLine("\nPresione ENTER para continuar...");
        Console.ReadLine();
    }

    static void BuscarReservaPorNombre()
    {
        Console.Clear();
        Console.WriteLine("--- BUSCAR RESERVA POR NOMBRE ---");
        Console.Write("Ingrese el nombre del estudiante a buscar: ");
        string nombreBuscar = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nombreBuscar))
        {
            Console.WriteLine("El nombre no puede estar vacío.");
            return;
        }

        bool encontrada = false;

        for (int i = 0; i < NUM_TURNOS; i++) // Turnos
        {
            for (int j = 0; j < MAX_CUPOS; j++) // Cupos
            {
                if (MatrizReservas[i, j].EstaReservada &&
                    MatrizReservas[i, j].NombreEstudiante.Equals(nombreBuscar, StringComparison.OrdinalIgnoreCase))
                {
                    int idCombo = MatrizReservas[i, j].IdComboElegido;
                    Console.WriteLine("\n✅ RESERVA ENCONTRADA:");
                    Console.WriteLine($"- Estudiante: {MatrizReservas[i, j].NombreEstudiante}");
                    Console.WriteLine($"- Turno: {NombresTurnos[i]} (Cupo #{j + 1})");
                    Console.WriteLine($"- Combo: {MenuCombos[idCombo].Nombre} (S/. {MenuCombos[idCombo].Precio:F2})");
                    encontrada = true;
                    // No salimos del bucle por si un estudiante se registró dos veces (aunque el requisito no lo prohíbe explícitamente)
                }
            }
        }

        if (!encontrada)
        {
            Console.WriteLine($"\n❌ No se encontró ninguna reserva a nombre de '{nombreBuscar}'.");
        }

        Console.WriteLine("\nPresione ENTER para continuar...");
        Console.ReadLine();
    }

    static double CalcularIngresosPorTurno(int turno)
    {
        double ingresos = 0.0;
        for (int j = 0; j < MAX_CUPOS; j++) // Cupos
        {
            if (MatrizReservas[turno, j].EstaReservada)
            {
                int idCombo = MatrizReservas[turno, j].IdComboElegido;
                ingresos += MenuCombos[idCombo].Precio;
            }
        }
        return ingresos; // Retorna el ingreso del turno (double)
    }

    static void MostrarReportes()
    {
        Console.Clear();
        Console.WriteLine("--- REPORTE DE INGRESOS ---");

        double ingresosManana = CalcularIngresosPorTurno(0);
        double ingresosTarde = CalcularIngresosPorTurno(1);
        double ingresosTotales = ingresosManana + ingresosTarde;

        Console.WriteLine($"\nINGRESOS TURNO {NombresTurnos[0]}: S/. {ingresosManana:F2}");
        Console.WriteLine($"INGRESOS TURNO {NombresTurnos[1]}: S/. {ingresosTarde:F2}");
        Console.WriteLine("--------------------------------------");
        Console.WriteLine($"INGRESOS TOTALES: S/. {ingresosTotales:F2}");

        Console.WriteLine("\nPresione ENTER para continuar...");
        Console.ReadLine();
    }


    // --- 5. FUNCIÓN PRINCIPAL (Main) ---

    static void Main(string[] args)
    {
        int opcion;

        do
        {
            MostrarMenuPrincipal();
            if (int.TryParse(Console.ReadLine(), out opcion))
            {
                switch (opcion)
                {
                    case 1:
                        RegistrarReserva();
                        break;
                    case 2:
                        CancelarReserva();
                        break;
                    case 3:
                        ListarReservasPorTurno();
                        break;
                    case 4:
                        MostrarReportes();
                        break;
                    case 5:
                        BuscarReservaPorNombre();
                        break;
                    case 6:
                        MostrarMenuDeCombos();
                        break;
                    case 7:
                        Console.WriteLine("Saliendo del sistema. ¡Hasta pronto!");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Entrada no válida. Por favor, ingrese un número.");
            }
        } while (opcion != 7);
    }
}