// Sistema_De_Integraciones
namespace Sistema_De_Integraciones;

// Importamos las herramientas necesarias
using System;
using System.Net.Http;
using System.Collections.Generic; // Necesario para List<T> y Dictionary<,>
using Newtonsoft.Json; // Necesario para JsonConvert

// --- 1. DEFINICIÓN DE CLASES ---
// Creamos clases para modelar nuestros datos.
// Esto es como crear un "molde" para la información.

// Modela un producto individual dentro de una orden
public class ItemDeOrden
{
    public string Sku { get; set; } // = PROD-789XYZ
    public int Cantidad { get; set; } // = 3
    public decimal PrecioUnitario { get; set; } // = 29.99m
}

// Modela la orden completa
public class Orden
{
    public string Id { get; set; } // = ORD-12345-SHP
    public string Canal { get; set; } // = "shopify", "amazon", "mercadolibre"
    public List<ItemDeOrden> Items { get; set; } // Una lista de ítems!
    public bool EstaPagada { get; set; } // = true

    // Un método para calcular el total de la orden
    public decimal CalcularTotal()
    {
        decimal total = 0;
        foreach (var item in Items)
        {
            total += item.Cantidad * item.PrecioUnitario;
        }
        return total;
    }
}

// Esta es nuestra clase principal con el punto de entrada Main.
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== MÓDULO 2: MANIPULACIÓN DE DATOS ===");
        Console.WriteLine("");

        // --- 2. CREACIÓN DE UNA ORDEN (Instanciar objetos) ---
        // "Creamos" una orden con sus ítems, simulando lo que recibirías de Shopify.

        // Primero, creamos los ítems
        var item1 = new ItemDeOrden
        {
            Sku = "PROD-789XYZ",
            Cantidad = 2,
            PrecioUnitario = 29.99m // Nota la 'm' para decimal
        };

        var item2 = new ItemDeOrden
        {
            Sku = "PROD-555ABC",
            Cantidad = 1,
            PrecioUnitario = 99.99m
        };

        // Luego, creamos la orden y le asignamos los ítems
        var miOrden = new Orden
        {
            Id = "ORD-12345-SHP",
            Canal = "shopify",
            EstaPagada = true,
            Items = new List<ItemDeOrden> { item1, item2 } // Metemos los ítems en una Lista
        };

        // --- 3. ACCEDER A LOS DATOS ---
        Console.WriteLine("> Orden creada:");
        Console.WriteLine($"ID: {miOrden.Id}");
        Console.WriteLine($"Canal: {miOrden.Canal}");
        Console.WriteLine($"Total: ${miOrden.CalcularTotal()}");
        Console.WriteLine($"Número de ítems: {miOrden.Items.Count}"); // .Count cuenta los elementos en la lista.

        Console.WriteLine("");
        Console.WriteLine("> Ítems de la orden:");
        // Recorremos la lista de ítems con un 'for'
        for (int i = 0; i < miOrden.Items.Count; i++)
        {
            Console.WriteLine($"  Ítem {i + 1}: {miOrden.Items[i].Cantidad} x {miOrden.Items[i].Sku} (${miOrden.Items[i].PrecioUnitario} c/u)");
        }

        // --- 4. SERIALIZACIÓN JSON ---
        // Esto es MAGIA. Convertimos nuestro objeto complejo 'miOrden' en un string JSON
        // que cualquier API (GraphQL o REST) puede entender.
        string jsonDeLaOrden = JsonConvert.SerializeObject(miOrden, Formatting.Indented);

        Console.WriteLine("");
        Console.WriteLine("> JSON preparado para enviar a la API:");
        Console.WriteLine(jsonDeLaOrden);

        // --- 5. SIMULACIÓN DE RESPUESTA DE LA API ---
        // Often, las APIs devuelven un JSON con un ID confirmado o un status.
        // Simulamos una respuesta típica.
        var respuestaDeApi = new Dictionary<string, string>(); // Un Key/Value pair
        respuestaDeApi["id"] = "12345";
        respuestaDeApi["status"] = "success";
        respuestaDeApi["message"] = "Orden recibida correctamente";

        // Serializamos la respuesta también
        string jsonDeRespuesta = JsonConvert.SerializeObject(respuestaDeApi, Formatting.Indented);
        Console.WriteLine("");
        Console.WriteLine("> Respuesta simulada de la API:");
        Console.WriteLine(jsonDeRespuesta);

        Console.WriteLine("");
        Console.WriteLine("=== EJECUCIÓN FINALIZADA ===");
        Console.ReadKey();
    }
}