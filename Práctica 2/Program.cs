using System;

namespace AdivinaElNumero
{
    class Program
    {
        static void Main(string[] args)
        {
            // Inicializa el generador de números aleatorios
            Random aleatorio = new Random();
            int numeroSecreto = aleatorio.Next(1, 101); // Genera entre 1 y 100

            bool haGanado = false;

            // Variable única reutilizada para lecturas, validaciones y cálculos de diferencia
            int valorUsuario = 0;

            Console.WriteLine("========================================");
            Console.WriteLine("¡Bienvenido al juego de Adivina el Número!");
            Console.WriteLine("He pensado un número entre 1 y 100.");
            Console.WriteLine("Tienes 5 intentos para adivinarlo. ¡Suerte!");
            Console.WriteLine("========================================\n");

            // Bucle controlado por intentos usando FOR en lugar de WHILE
            for (int intentoActual = 1; intentoActual <= 5; intentoActual++)
            {
                // Este bucle interno se repite SOLAMENTE si hay errores de entrada, sin gastar intentos
                bool entradaValida = false;

                // El string lleva el signo '?' para evitar la advertencia de literal nulo
                string? entrada = "";

                if (!haGanado)
                {
                    // Solicitar el número hasta que el usuario ponga algo correcto
                    if (!entradaValida)
                    {
                        Console.Write($"Intento ({6 - intentoActual} restantes). Introduce un número: ");
                        entrada = Console.ReadLine();

                        // Validación: Verifica que sea un número entero y se guarda en nuestra variable única
                        if (!int.TryParse(entrada, out valorUsuario))
                        {
                            Console.WriteLine("Error: Por favor, introduce un número entero válido.\n");
                            intentoActual--; // Restamos 1 al ciclo para que no consuma el intento
                        }
                        // Validación: Evita negativos y números fuera del rango 1-100
                        else if (valorUsuario < 1 || valorUsuario > 100)
                        {
                            Console.WriteLine("Error: El número debe estar estrictamente entre 1 y 100.\n");
                            intentoActual--; // Restamos 1 al ciclo para que no consuma el intento
                        }
                        else
                        {
                            // Si pasa los filtros, la entrada es correcta y sale de la validación
                            entradaValida = true;
                        }
                    }

                    // Si la entrada fue correcta, procesamos el juego
                    if (entradaValida)
                    {
                        // Verificación de victoria
                        if (valorUsuario == numeroSecreto)
                        {
                            haGanado = true;
                            intentoActual = 6; // Forzamos la salida del bucle FOR al terminar el juego
                        }
                        else
                        {
                            // Reutilización de la misma variable para calcular la diferencia absoluta
                            valorUsuario = Math.Abs(valorUsuario - numeroSecreto);

                            // Evaluación de cercanía mediante pistas estructurales simples
                            if (valorUsuario <= 5)
                            {
                                Console.WriteLine("Pista: ¡Muy caliente!\n");
                            }
                            else if (valorUsuario <= 10)
                            {
                                Console.WriteLine("Pista: Caliente.\n");
                            }
                            else if (valorUsuario <= 20)
                            {
                                Console.WriteLine("Pista: Tibio.\n");
                            }
                            else if (valorUsuario <= 30)
                            {
                                Console.WriteLine("Pista: Frío.\n");
                            }
                            else
                            {
                                Console.WriteLine("Pista: Muy frío.\n");
                            }
                        }
                    }
                }
            }

            // Desenlace del juego y muestra de resultados finales
            Console.WriteLine("========================================");
            if (haGanado)
            {
                Console.WriteLine("¡Felicidades! ¡Has adivinado el número secreto!");
            }
            else
            {
                Console.WriteLine("Se agotaron tus intentos. ¡Fin del juego!");
                Console.WriteLine($"El número correcto era: {numeroSecreto}");
            }
            Console.WriteLine("========================================");
        }
    }
}

