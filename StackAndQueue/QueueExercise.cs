namespace StackAndQueue
{
    /// <summary>
    /// Representa a un cliente del banco con sus datos básicos.
    /// </summary>
    public class Client
    {
        public int Number { get; set; }        // Turno del cliente
        public string Name { get; set; }     // Nombre del cliente
        public string Service { get; set; }   // Tipo de trámite a realizar
        public DateTime ArrivalTime { get; set; } // Hora de llegada

        public Client(int number, string name, string service)
        {
            Number = number;
            Name = name;
            Service = service;
            ArrivalTime = DateTime.Now;
        }

        // Representación en texto del cliente
        public override string ToString()
        {
            return $"Turno #{Number:D3} | {Name,-20} | {Service,-25} | {ArrivalTime:HH:mm:ss}";
        }
    }

    /// <summary>
    /// Implementa el sistema de atención bancaria usando una Cola (Queue).
    /// La cola sigue el principio FIFO (First In, First Out):
    /// el primer cliente en llegar es el primero en ser atendido.
    /// </summary>
    public class QueueExercise
    {
        // Cola principal de espera
        private Queue<Client> waitQueue;

        // Cliente actualmente siendo atendido (puede ser null)
        private Client? customerService;

        // Contador para generar números de turno
        private int turnCount;

        // Registro de clientes ya atendidos
        private List<Client> servicesHistory;

        // Constructor
        public QueueExercise()
        {
            waitQueue = new Queue<Client>();
            customerService = null;
            turnCount = 0;
            servicesHistory = [];
        }

        /// <summary>
        /// Agrega un nuevo cliente al final de la cola (ENQUEUE).
        /// Simula cuando un cliente llega al banco y toma un turno.
        /// </summary>
        public Client AddClient(string name, string service)
        {
            turnCount++;
            Client newClient = new Client(turnCount, name, service);

            // ENQUEUE: agregar al final de la cola
            waitQueue.Enqueue(newClient);

            Console.WriteLine($"  + Cliente agregado → {newClient}");
            return newClient;
        }

        /// <summary>
        /// Llama al siguiente cliente en la cola (DEQUEUE).
        /// El cajero atiende al primero que llegó.
        /// </summary>
        public void AttendNext()
        {
            // Si hay un cliente siendo atendido, terminar su atención
            if (customerService != null)
            {
                servicesHistory.Add(customerService);
                Console.WriteLine($"  Atención finalizada: {customerService.Name} (Turno #{customerService.Number:D3})");
            }

            // Verificar si hay clientes en espera
            if (waitQueue.Count == 0)
            {
                customerService = null;
                Console.WriteLine("  No hay clientes en la cola de espera.");
                return;
            }

            // DEQUEUE: sacar al primer cliente de la cola (el que más tiempo lleva esperando)
            customerService = waitQueue.Dequeue();

            Console.WriteLine($"  → Llamando al cliente: {customerService.Name} (Turno #{customerService.Number:D3})");
            Console.WriteLine($"    Servicio requerido: {customerService.Service}");
        }

        /// <summary>
        /// Muestra el cliente que está siendo atendido actualmente.
        /// Equivalente a Peek() en la lógica de atención.
        /// </summary>
        public void ShowCurrentCustomer()
        {
            Console.WriteLine("\n  [ Cliente en Ventanilla ]");
            if (customerService != null)
            {
                Console.WriteLine($"{customerService}");
            }
            else
            {
                Console.WriteLine("Ningún cliente en atención actualmente.");
            }
        }

        /// <summary>
        /// Lista todos los clientes que están esperando en la cola.
        /// Peek() permite ver el primero sin sacarlo de la cola.
        /// </summary>
        public void ShowWaitQueue()
        {
            Console.WriteLine("\n  ┌─────────────────────────────────────────────────────────────────────────┐");
            Console.WriteLine($"  │ COLA DE ESPERA - {waitQueue.Count} cliente(s) aguardando                                │");
            Console.WriteLine("  ├───────┬──────────────────────┬───────────────────────────┬──────────────┤");
            Console.WriteLine("  │ Turno │ Nombre               │ Servicio                  │ Hora         │");
            Console.WriteLine("  ├───────┼──────────────────────┼───────────────────────────┼──────────────┤");

            if (waitQueue.Count == 0)
            {
                Console.WriteLine("  │                     Cola vacía - No hay clientes esperando              │");
            }
            else
            {
                // Peek() - Ver el primero sin eliminarlo (el próximo a ser atendido)
                Client first = waitQueue.Peek();

                int position = 1;
                foreach (Client c in waitQueue)
                {
                    string marker = (c == first) ? "►" : " "; // Marcar el próximo
                    Console.WriteLine($"  │ {marker}#{c.Number:D3} │ {c.Name,-20} │ {c.Service,-25} │ {c.ArrivalTime:HH:mm:ss}     │");
                    position++;
                }
            }

            Console.WriteLine("  └───────┴──────────────────────┴───────────────────────────┴──────────────┘");

            // Mostrar quién será el próximo
            if (waitQueue.Count > 0)
            {
                Console.WriteLine($"  ► Próximo en ser atendido: {waitQueue.Peek().Name}\n");
            }
        }

        /// <summary>
        /// Muestra un resumen completo del estado actual del banco.
        /// </summary>
        public void ShowCompletedState()
        {
            Console.WriteLine("\n  ══════════════════ ESTADO DEL BANCO ══════════════════");

            ShowCurrentCustomer();
            ShowWaitQueue();

            if (servicesHistory.Count > 0)
            {
                Console.WriteLine($"\n  [ Clientes atendidos hoy: {servicesHistory.Count} ]");
                foreach (Client c in servicesHistory)
                {
                    Console.WriteLine($"  ✔ {c}");
                }
            }

            Console.WriteLine("  ═══════════════════════════════════════════════════════\n");
        }

        /// <summary>
        /// Ejecuta una demostración completa del sistema bancario.
        /// </summary>
        public static void Execute()
        {
            Console.WriteLine("\n╔══════════════════════════════════════════════╗");
            Console.WriteLine("║   Ejercicio 2 - cola: Banco de Clientes      ║");
            Console.WriteLine("╚══════════════════════════════════════════════╝\n");

            QueueExercise bank = new QueueExercise();

            // --- Caso 1: Clientes llegan al banco ---
            Console.WriteLine("[ Clientes llegando al banco... ]\n");
            bank.AddClient("María García", "Apertura de cuenta");
            bank.AddClient("Carlos López", "Depósito en efectivo");
            bank.AddClient("Ana Martínez", "Solicitud de préstamo");
            bank.AddClient("Luis Rodríguez", "Retiro de fondos");
            bank.AddClient("Elena Torres", "Pago de servicios");

            // Mostrar cola inicial
            Console.WriteLine("\n[ Estado inicial - 5 clientes en espera ]");
            bank.ShowCompletedState();

            // --- Caso 2: Cajero atiende al primer cliente ---
            Console.WriteLine("[ El cajero llama al primer cliente... ]");
            bank.AttendNext();

            bank.ShowCompletedState();

            // --- Caso 3: Llega un nuevo cliente mientras se atiende ---
            Console.WriteLine("[ Llega un nuevo cliente mientras se atiende... ]");
            bank.AddClient("Pedro Jiménez", "Consulta de saldo");

            bank.ShowWaitQueue();

            // --- Caso 4: Se atienden más clientes ---
            Console.WriteLine("[ Atendiendo más clientes... ]\n");
            bank.AttendNext();
            Console.WriteLine();
            bank.AttendNext();

            bank.ShowCompletedState();

            // --- Caso 5: Agotar la cola completa ---
            Console.WriteLine("[ Atendiendo hasta vaciar la cola... ]\n");
            bank.AttendNext();
            Console.WriteLine();
            bank.AttendNext();
            Console.WriteLine();
            bank.AttendNext();
            Console.WriteLine();
            bank.AttendNext(); // Este debe indicar que no hay más clientes

            bank.ShowCompletedState();
        }
    }
}
