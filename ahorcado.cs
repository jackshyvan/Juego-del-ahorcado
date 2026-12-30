/*
 * LINK DEL VIDEO: https://youtu.be/FXIAHLPRq68
 * PROGRAMA: Juego del Ahorcado (2 jugadores)
 * MATERIA: Estructura de datos
 * INTEGRANTES:
 *   - Jonathan Alexis Soto Sanchez
 *   - Jacobo Roberto Moran Huertas
 */

using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Constante local que define el número de intentos disponibles por partida
        const int vidasIniciales = 6;

        // Controla si los jugadores desean iniciar una nueva ronda
        string jugarDeNuevo;

        do
        {
            // El Jugador 1 ingresa la palabra secreta y se limpia la consola para ocultarla
            string palabraSecreta = SolicitarPalabraSecreta();
            Console.Clear();

            // Lista dinámica para el progreso visible (guiones bajos y letras acertadas)
            List<char> progreso = new List<char>();
            for (int i = 0; i < palabraSecreta.Length; i++)
            {
                progreso.Add('_');
            }

            // Lista dinámica para registrar las letras ya intentadas sin duplicados
            List<char> letrasUsadas = new List<char>();

            int vidasRestantes = vidasIniciales;
            int letrasAdivinadas = 0;

            // Ciclo principal de turnos: continúa mientras haya vidas y falten letras
            while (vidasRestantes > 0 && letrasAdivinadas < palabraSecreta.Length)
            {
                Console.Clear();
                DibujarAhorcado(vidasRestantes);

                Console.WriteLine($"\nIntentos restantes: {vidasRestantes}");
                Console.WriteLine($"Letras ingresadas ({letrasUsadas.Count}): {string.Join(", ", letrasUsadas)}");
                Console.WriteLine($"\nPalabra: {string.Join(" ", progreso)}\n");

                Console.Write("Jugador 2, ingresa una letra: ");
                string entrada = (Console.ReadLine() ?? "").Trim().ToUpper();

                // Valida que la entrada sea exactamente una sola letra válida (A-Z o Ñ)
                if (entrada.Length != 1 || !EsLetraValida(entrada[0]))
                {
                    Console.WriteLine("Entrada no válida. Ingresa solo una letra (sin acentos). Presiona Enter...");
                    Console.ReadLine();
                    continue;
                }

                char letra = entrada[0];

                // Verifica si la letra ya fue ingresada para avisar y no descontar intento
                if (letrasUsadas.Contains(letra))
                {
                    Console.WriteLine($"Ya habías ingresado la letra '{letra}'. No pierdes intento. Presiona Enter...");
                    Console.ReadLine();
                    continue;
                }

                letrasUsadas.Add(letra);

                // Recorre toda la palabra secreta para descubrir todas las coincidencias
                bool acierto = false;
                for (int i = 0; i < palabraSecreta.Length; i++)
                {
                    if (palabraSecreta[i] == letra)
                    {
                        progreso[i] = letra;
                        letrasAdivinadas++;
                        acierto = true;
                    }
                }

                // Si la letra no apareció en ninguna posición, se descuenta un intento
                if (!acierto)
                {
                    vidasRestantes--;
                }
            }

            // Pantalla final con el resultado de la ronda
            Console.Clear();
            DibujarAhorcado(vidasRestantes);
            Console.WriteLine();

            if (letrasAdivinadas == palabraSecreta.Length)
            {
                Console.WriteLine($"¡Ganaste, Jugador 2! La palabra era: {palabraSecreta}");
            }
            else
            {
                Console.WriteLine($"Se terminaron los intentos. Perdiste. La palabra correcta era: {palabraSecreta}");
            }

            // Pregunta y valida si desean comenzar otra partida o finalizar
            jugarDeNuevo = SolicitarOtraPartida();

        } while (jugarDeNuevo == "S");

        Console.WriteLine("\nGracias por jugar. ¡Hasta luego!");
    }

    // Solicita y valida la palabra secreta ingresada por el Jugador 1
    static string SolicitarPalabraSecreta()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== JUEGO DEL AHORCADO (2 JUGADORES) ===");
            Console.Write("\nJugador 1, ingresa la palabra secreta (solo letras, sin espacios ni acentos): ");
            string palabra = (Console.ReadLine() ?? "").Trim().ToUpper();

            if (string.IsNullOrEmpty(palabra))
            {
                Console.WriteLine("La palabra no puede estar vacía. Presiona Enter...");
                Console.ReadLine();
                continue;
            }

            // Revisa que cada carácter de la palabra pertenezca al alfabeto permitido
            bool soloLetras = true;
            for (int i = 0; i < palabra.Length; i++)
            {
                if (!EsLetraValida(palabra[i]))
                {
                    soloLetras = false;
                    break;
                }
            }

            if (soloLetras)
            {
                return palabra;
            }

            Console.WriteLine("Palabra no válida. Usa solo letras (A-Z o Ñ), sin espacios, números ni acentos. Presiona Enter...");
            Console.ReadLine();
        }
    }

    // Pregunta y valida la respuesta para repetir partida (solo acepta S o N)
    static string SolicitarOtraPartida()
    {
        while (true)
        {
            Console.Write("\n¿Desean jugar otra partida? (S/N): ");
            string respuesta = (Console.ReadLine() ?? "").Trim().ToUpper();

            if (respuesta == "S" || respuesta == "N")
            {
                return respuesta;
            }

            Console.WriteLine("Opción no válida. Escribe 'S' para sí o 'N' para no.");
        }
    }

    // Evalúa si un carácter (ya convertido a mayúscula) es una letra válida
    static bool EsLetraValida(char caracter)
    {
        return (caracter >= 'A' && caracter <= 'Z') || caracter == 'Ñ';
    }

    // Dibuja la figura del ahorcado según los intentos restantes
    static void DibujarAhorcado(int vidas)
    {
        Console.WriteLine("=== JUEGO DEL AHORCADO ===");
        Console.WriteLine("  +---+");
        Console.WriteLine("  |   |");

        if (vidas <= 5) Console.WriteLine("  O   |");
        else Console.WriteLine("      |");

        if (vidas == 4) Console.WriteLine("  |   |");
        else if (vidas == 3) Console.WriteLine(" /|   |");
        else if (vidas <= 2) Console.WriteLine(" /|\\  |");
        else Console.WriteLine("      |");

        if (vidas == 1) Console.WriteLine(" /    |");
        else if (vidas == 0) Console.WriteLine(" / \\  |");
        else Console.WriteLine("      |");

        Console.WriteLine("      |");
        Console.WriteLine("=========");
    }
}