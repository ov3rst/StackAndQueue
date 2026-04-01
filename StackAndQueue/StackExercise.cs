namespace StackAndQueue
{
    /// <summary>
    /// Implementa el historial de navegación usando una Pila (Stack).
    /// La pila sigue el principio LIFO (Last In, First Out):
    /// el último sitio visitado es el primero en salir al presionar "Atrás".
    /// </summary>
    public class StackExercise
    {
        // Pila principal: almacena las páginas visitadas
        private Stack<string> backHistory;

        // Pila secundaria: almacena páginas al navegar hacia adelante
        private Stack<string> forwardHistory;

        // Página actual que el usuario está viendo
        private string currentPage;

        // Constructor: inicializa las pilas vacías
        private StackExercise()
        {
            backHistory = new Stack<string>();
            forwardHistory = new Stack<string>();
            currentPage = "about:blank"; // Página vacía al iniciar
        }

        /// <summary>
        /// Visita una nueva página. Guarda la actual en el historial
        /// y limpia el historial de adelante (comportamiento real de un navegador web).
        /// </summary>
        private void VisitPage(string url)
        {
            // Si hay una página actual, la guardamos en el historial de atrás
            if (currentPage != "about:blank")
            {
                backHistory.Push(currentPage); // PUSH: agregar al final de la pila
            }

            // Limpiar historial de adelante (igual que en Chrome/Firefox)
            forwardHistory.Clear();

            // Actualizar la página actual
            currentPage = url;

            Console.WriteLine($"  Navegando a: {url}");
        }

        /// <summary>
        /// Regresa a la página anterior (botón "Atrás").
        /// Hace POP de la pila de historial.
        /// </summary>
        private void Back()
        {
            // Verificar que haya páginas anteriores
            if (backHistory.Count == 0)
            {
                Console.WriteLine("  No hay páginas anteriores en el historial.");
                return;
            }

            // Guardar la página actual en el historial de adelante
            forwardHistory.Push(currentPage);

            // POP: sacar el tope de la pila (última página visitada)
            currentPage = backHistory.Pop();

            Console.WriteLine($"  Regresando a: {currentPage}");
        }

        /// <summary>
        /// Avanza a la página siguiente (botón "Adelante").
        /// </summary>
        private void Forward()
        {
            if (forwardHistory.Count == 0)
            {
                Console.WriteLine("  No hay páginas siguientes.");
                return;
            }

            // Guardar actual en historial de atrás
            backHistory.Push(currentPage);

            // Tomar la página del historial de adelante
            currentPage = forwardHistory.Pop();

            Console.WriteLine($"  Avanzando a: {currentPage}");
        }

        /// <summary>
        /// Muestra el estado actual del navegador: página actual e historial completo.
        /// Peek() permite ver el tope de la pila sin eliminarlo.
        /// </summary>
        private void ShowState()
        {
            Console.WriteLine("\n  ┌─────────────────────────────────────────────┐");
            Console.WriteLine($"  │ Página actual: {currentPage,-29}│");
            Console.WriteLine("  ├─────────────────────────────────────────────┤");

            // Mostrar historial de atrás (páginas anteriores)
            if (backHistory.Count > 0)
            {
                Console.WriteLine("  │ Historial (Atrás):                          │");
                int i = 1;
                foreach (string page in backHistory)
                {
                    string entry = $"  │   {i}. {page}";
                    Console.WriteLine(entry.PadRight(48) + "│");
                    i++;
                }
            }
            else
            {
                Console.WriteLine("  │ Historial (Atrás): [vacío]                  │");
            }

            Console.WriteLine("  ├─────────────────────────────────────────────┤");

            // Mostrar historial de adelante
            if (forwardHistory.Count > 0)
            {
                Console.WriteLine("  │ Historial (Adelante):                       │");
                int i = 1;
                foreach (string page in forwardHistory)
                {
                    string entry = $"  │   {i}. {page}";
                    Console.WriteLine(entry.PadRight(46) + "  │");
                    i++;
                }
            }
            else
            {
                Console.WriteLine("  │ Historial (Adelante): [vacío]               │");
            }

            Console.WriteLine("  └─────────────────────────────────────────────┘\n");
        }

        /// <summary>
        /// Ejecuta una demostración completa del navegador con casos de prueba.
        /// </summary>
        public static void Execute()
        {
            Console.WriteLine("╔══════════════════════════════════════════════╗");
            Console.WriteLine("║     Ejercicio 1 - Pila: Navegador Web        ║");
            Console.WriteLine("╚══════════════════════════════════════════════╝\n");

            StackExercise navegador = new();

            // --- Caso 1: Visitar páginas ---
            Console.WriteLine("[ Visitando páginas... ]");
            navegador.VisitPage("https://www.google.com");
            navegador.VisitPage("https://www.github.com");
            navegador.VisitPage("https://www.stackoverflow.com");
            navegador.VisitPage("https://docs.microsoft.com");

            Console.WriteLine("\n[ Estado después de navegar 4 páginas ]");
            navegador.ShowState();

            // --- Caso 2: Ir atrás ---
            Console.WriteLine("[ Presionando botón ATRÁS (2 veces)... ]");
            navegador.Back();
            navegador.Back();

            Console.WriteLine("\n[ Estado después de 2 veces Atrás ]");
            navegador.ShowState();

            // --- Caso 3: Ir adelante ---
            Console.WriteLine("[ Presionando botón ADELANTE (1 vez)... ]");
            navegador.Forward();

            Console.WriteLine("\n[ Estado después de Adelante ]");
            navegador.ShowState();

            // --- Caso 4: Visitar nueva página (limpia adelante) ---
            Console.WriteLine("[ Visitando nueva página (limpia historial Adelante)... ]");
            navegador.VisitPage("https://www.wikipedia.org");

            Console.WriteLine("\n[ Estado final ]");
            navegador.ShowState();

            // --- Caso 5: Intentar ir atrás hasta el límite ---
            Console.WriteLine("[ Intentando ir Atrás hasta el límite... ]");
            navegador.Back();
            navegador.Back();
            navegador.Back();
            navegador.Back(); // Este debe mostrar el mensaje de "no hay páginas"
        }
    }
}
