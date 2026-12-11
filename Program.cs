using System;
using System.Collections.Generic;
using System.Linq;

var tareas = new List<Tarea>();
bool salir = false;

while (!salir)
{
    Console.WriteLine("\n=== GESTOR DE TAREAS ===");
    Console.WriteLine("1. Agregar tarea");
    Console.WriteLine("2. Listar tareas");
    Console.WriteLine("3. Marcar como hecha");
    Console.WriteLine("4. Eliminar tarea");
    Console.WriteLine("5. Salir");
    Console.Write("Seleccione una opción: ");

    string? opcion = Console.ReadLine();

    switch (opcion)
    {
case "1":
    Console.Write("Ingrese el título de la tarea: ");
    string? titulo = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(titulo))
    {
        Console.WriteLine("El título no puede estar vacío.");
        break;
    }

    int nuevoId = tareas.Count == 0 ? 1 : tareas.Max(t => t.Id) + 1;
    tareas.Add(new Tarea
    {
        Id = nuevoId,
        Titulo = titulo.Trim(),
        Completada = false
    });

    Console.WriteLine($"Tarea #{nuevoId} agregada correctamente.");
    break;
case "2":
    if (tareas.Count == 0)
    {
        Console.WriteLine("No hay tareas registradas.");
        break;
    }

    Console.WriteLine("\n--- LISTA DE TAREAS ---");
    foreach (var tarea in tareas)
    {
        string estado = tarea.Completada ? "[X]" : "[ ]";
        Console.WriteLine($"{tarea.Id}. {estado} {tarea.Titulo}");
    }
    break;
case "3":
    if (tareas.Count == 0)
    {
        Console.WriteLine("No hay tareas registradas.");
        break;
    }

    Console.Write("Ingrese el ID de la tarea a marcar como hecha: ");
    if (!int.TryParse(Console.ReadLine(), out int idCompletar))
    {
        Console.WriteLine("ID inválido.");
        break;
    }

    var tareaCompletar = tareas.FirstOrDefault(t => t.Id == idCompletar);
    if (tareaCompletar == null)
    {
        Console.WriteLine("No se encontró una tarea con ese ID.");
        break;
    }

    tareaCompletar.Completada = true;
    Console.WriteLine($"Tarea #{tareaCompletar.Id} marcada como completada.");
    break;
            // TODO: Implementar marcar como hecha
            break;
case "4":
    if (tareas.Count == 0)
    {
        Console.WriteLine("No hay tareas registradas.");
        break;
    }

    Console.Write("Ingrese el ID de la tarea a eliminar: ");
    if (!int.TryParse(Console.ReadLine(), out int idEliminar))
    {
        Console.WriteLine("ID inválido.");
        break;
    }

    var tareaEliminar = tareas.FirstOrDefault(t => t.Id == idEliminar);
    if (tareaEliminar == null)
    {
        Console.WriteLine("No se encontró una tarea con ese ID.");
        break;
    }

    tareas.Remove(tareaEliminar);
    Console.WriteLine($"Tarea #{idEliminar} eliminada correctamente.");
    break;
    break;
        case "5":
            salir = true;
            Console.WriteLine("Saliendo del sistema...");
            break;
        default:
            Console.WriteLine("Opción no válida.");
            break;
    }
}

class Tarea
{
    public string Nombre { get; set; } = string.Empty;
    public int Prioridad { get; set; }
    public bool Completada { get; set; }
}