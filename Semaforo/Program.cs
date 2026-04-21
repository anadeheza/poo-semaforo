using System;
using System.Threading;

namespace Semaphore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Semaforo semaforo = new Semaforo("Verde");

            Console.WriteLine("Iniciando secuencia: normal -> intermitente -> normal\n");

            int totalElapsed = 0;

            Console.WriteLine("\nModo normal: 60s");
            string last = semaforo.colorAct;
            Console.WriteLine($"t={totalElapsed}s: {last}");

            for (int i = 0; i < 60; i++)
            {
                totalElapsed++;
                semaforo.pasoDelTiempo(1);
                if (semaforo.colorAct != last)
                {
                    Console.WriteLine($"t={totalElapsed}s: {semaforo.colorAct}");
                    last = semaforo.colorAct;
                }
            }

            semaforo.ponerEnIntermitente();
            Console.WriteLine("\nIntermitente 5s");
            if (semaforo.colorAct != last)
            {
                Console.WriteLine($"t={totalElapsed}s: {semaforo.colorAct}");
                last = semaforo.colorAct;
            }
            for (int i = 0; i < 5; i++)
            {
                totalElapsed++;
                semaforo.pasoDelTiempo(1);
                if (semaforo.colorAct != last)
                {
                    Console.WriteLine($"t={totalElapsed}s: {semaforo.colorAct}");
                    last = semaforo.colorAct;
                }
            }

            semaforo.sacarDeIntermitente();
            Console.WriteLine("\nVolviendo a normal: 21s");
            if (semaforo.colorAct != last)
            {
                Console.WriteLine($"t={totalElapsed}s: {semaforo.colorAct}");
                last = semaforo.colorAct;
            }
            for (int i = 0; i < 21; i++)
            {
                totalElapsed++;
                semaforo.pasoDelTiempo(1);
                if (semaforo.colorAct != last)
                {
                    Console.WriteLine($"t={totalElapsed}s: {semaforo.colorAct}");
                    last = semaforo.colorAct;
                }
            }

            Console.WriteLine("\nSecuencia completada. Presiona Enter para salir.");
            Console.ReadLine();

            /*bool stop = false;
            Console.CancelKeyPress += (s, e) => { e.Cancel = true; stop = true; };

            string lastColor = semaforo.colorAct;
            bool lastInter = semaforo.intermitente;

            semaforo.MostrarColor();

            while (!stop)
            {
                Thread.Sleep(1000);

                semaforo.PasoDelTiempo(1);

                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.I)
                    {
                        semaforo.ponerEnIntermitente();
                        Console.WriteLine($"Intermitente: {semaforo.intermitente}");
                    }
                    else if (key.Key == ConsoleKey.O)
                    {
                        semaforo.sacarDeIntermitente();
                        Console.WriteLine($"Intermitente: {semaforo.intermitente}");
                    }
                }

                if (semaforo.colorAct != lastColor || semaforo.intermitente != lastInter)
                {
                    semaforo.MostrarColor();
                    lastColor = semaforo.colorAct;
                    lastInter = semaforo.intermitente;
                }
            }*/
        }
    }
}
