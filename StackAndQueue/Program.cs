using StackAndQueue;

//Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
Console.WriteLine("║     Tarea: Estructura de datos - Pila Y Cola             ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════╝\n");

// Ejecutar Ejercicio 1: Pila (Navegador Web)
StackExercise.Execute();

Console.WriteLine("\n" + new string('═', 60) + "\n");

// Ejecutar Ejercicio 2: Cola (Banco)
QueueExercise.Execute();

Console.WriteLine("\n╔══════════════════════════════════════════════════════════╗");
Console.WriteLine("║             Programa finalizado exitosamente             ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════╝");

Console.ReadKey(true);