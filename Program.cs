// Sistema_De_Integraciones (El nombre de nuestro "universo" de código)
namespace Sistema_De_Integraciones;

// Estas son herramientas que necesitamos prestadas de .NET.
// using System; -> Nos da Console.WriteLine, entre miles de cosas más.
// using System.Net.Http; -> Nos dará el HttpClient (para APIs) más adelante.
using System;
using System.Net.Http;

// Esta es nuestra clase principal. El punto de entrada del programa.
// La llamamos "Program" por convención.
internal class Program
{
    // El método Main es el que se ejecuta primero. Siempre.
    // static void Main() es su firma clásica.
    // "args" puede recibir argumentos desde la consola (como IDs de orden para probar).
    static void Main(string[] args)
    {
        // --- 1. SIMULACIÓN DE DATOS DE UNA ORDEN ---
        // Estas variables guardan información típica de una orden de Shopify o Amazon.
        string idDeOrden = "ORD-12346-HLP"; // Tipo 'string' para texto y códigos.
        string skuDelProducto = "PROD-123ABC"; // SKU = Stock Keeping Unit.
        int cantidadOrdenada = 4; // Tipo 'int' para números enteros (cantidades).
        bool ordenEstaPagada = false; // Tipo 'bool' para valores VERDADERO/FALSO (booleano).
        decimal precioUnitario = 10.50m;

        // --- 2. "LOGGEAR" INFORMACIÓN EN CONSOLA ---
        // Esto es lo que verás en tu terminal. Es vital para debuggear.
        Console.WriteLine("=== PLUGIN DE OMS INICIADO ===");
        Console.WriteLine(""); // Escribe una línea en blanco.

        // Mostramos los datos que "recibimos".
        Console.WriteLine($"Información de la Orden Recibida:");
        Console.WriteLine($"ID: {idDeOrden}");
        Console.WriteLine($"SKU: {skuDelProducto}");
        Console.WriteLine($"Cantidad: {cantidadOrdenada}");
        Console.WriteLine($"¿Está pagada?: {ordenEstaPagada}");
        Console.WriteLine($"El precio unitario es: {precioUnitario}");

        Console.WriteLine(""); // Línea en blanco again.

        // --- 3. PREPARARSE PARA UNA CONEXIÓN API (Visualización) ---
        // Aquí INTRODUCIMOS el concepto del cliente HTTP, pero aún no lo usamos.
        // Es como decir " tengo el teléfono listo para hacer una llamada".
        HttpClient clienteParaApi = new HttpClient();

        // Simulamos que configuramos una dirección base típica de una API.
        // Ej: La URL de tu OMS, o de Shopify, o de Amazon.
        clienteParaApi.BaseAddress = new Uri("https://api.mi-oms.com/v1/");

        Console.WriteLine("> Cliente HTTP configurado.");
        Console.WriteLine($"> Listo para conectar con: {clienteParaApi.BaseAddress}");
        Console.WriteLine(""); 
        Console.WriteLine("=== EJECUCIÓN FINALIZADA ===");

        // Pausa la consola hasta que presiones una tecla. Útil para ver el resultado.
        Console.ReadKey();
    }
}