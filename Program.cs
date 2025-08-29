using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

class Traductor
{
    static void Main()
    {
        Dictionary<string, string> diccionario = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            {"Time", "tiempo"}, {"Person", "persona"}, {"Year", "año"}, {"Way", "camino"}, {"Day", "día"},
            {"Thing", "cosa"}, {"Man", "hombre"}, {"World", "mundo"}, {"Life", "vida"}, {"Hand", "mano"},
            {"Part", "parte"}, {"Child", "niño"}, {"Eye", "ojo"}, {"Woman", "mujer"}, {"Place", "lugar"},
            {"Work", "trabajo"}, {"Week", "semana"}, {"Case", "caso"}, {"Point", "punto"}, {"Government", "gobierno"},
            {"Company", "empresa"}
        };

        int opcion;

        do
        {
            Console.WriteLine("\n==================== MENÚ ====================");
            Console.WriteLine("1. Traducir una frase");
            Console.WriteLine("2. Agregar palabras al diccionario");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");

            string? entrada = Console.ReadLine();
            if (!int.TryParse(entrada, out opcion))
            {
                Console.WriteLine("Opción no válida. Intente de nuevo.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    TraducirFrase(diccionario);
                    break;
                case 2:
                    AgregarPalabra(diccionario);
                    break;
                case 0:
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    break;
            }

        } while (opcion != 0);
    }

    static void TraducirFrase(Dictionary<string, string> diccionario)
    {
        Console.Write("\nIngrese la frase a traducir: ");
        string? frase = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(frase))
        {
            Console.WriteLine("No ingresó ninguna frase.");
            return;
        }

        string[] palabras = frase.Split(' ');
        for (int i = 0; i < palabras.Length; i++)
        {
            string palabra = palabras[i];
            if (palabra == null) continue;

            Match match = Regex.Match(palabra, @"^(\W*)(\w+)(\W*)$");
            if (match.Success)
            {
                string inicio = match.Groups[1].Value;
                string palabraLimpia = match.Groups[2].Value;
                string fin = match.Groups[3].Value;

                if (diccionario.ContainsKey(palabraLimpia))
                {
                    string traduccion = diccionario[palabraLimpia];
                    if (char.IsUpper(palabraLimpia[0]))
                        traduccion = char.ToUpper(traduccion[0]) + traduccion.Substring(1);

                    palabras[i] = inicio + traduccion + fin;
                }
            }
        }

        string fraseTraducida = string.Join(" ", palabras);
        Console.WriteLine("Frase traducida (parcial): " + fraseTraducida);
    }

    static void AgregarPalabra(Dictionary<string, string> diccionario)
    {
        Console.Write("\nIngrese la palabra en inglés: ");
        string? ingles = Console.ReadLine();
        Console.Write("Ingrese la traducción al español: ");
        string? espanol = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(ingles) || string.IsNullOrWhiteSpace(espanol))
        {
            Console.WriteLine("No se puede agregar una palabra vacía.");
            return;
        }

        if (!diccionario.ContainsKey(ingles))
        {
            diccionario.Add(ingles, espanol);
            Console.WriteLine($"Palabra '{ingles}' agregada correctamente.");
        }
        else
        {
            Console.WriteLine($"La palabra '{ingles}' ya existe en el diccionario.");
        }
    }
}
