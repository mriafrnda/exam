using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.WriteLine("(1)ejercicio 1 (2)ejerccicio 2 (3)ejerccicio 3 (0)Salida ->");
                opcion = int.Parse(Console.ReadLine()); Menu(opcion);
            } while (opcion!=0);
        }
        static void Menu(int opcion)
        {
            switch (opcion)
            {
                case 1:
                    ejercicio1();
                    break;
                case 2:
                    ejercicio2();
                    break;
                    case 3:ejercicio3(); break;
                case 4: 
                    Console.WriteLine("Saliendo...");
                    break;
                default:Console.WriteLine("opcion no valida");
                    break;
            }
        }
        static void ejercicio1()      //1)GENERAR LAS VENTAS DIARIAS (L-V) ENTRE 500-2000 HASTA QUE LA VENTA MÁXIMA SEA LA DE DIA VIERNES
        {
            Random num = new Random();
            string[] dias= { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes" };
            int[]ventas= new int[5];
            int VMAX;//valor de venta maximo del viernes
            do
            {
                for (int i = 0; i < 5; i++)
                {
                    ventas[i] = num.Next(500, 2001);
                }
                Console.WriteLine("\t Ventas generadas:");
                for (int i = 0; i < 5; i++)
                {
                    Console.WriteLine($"{dias[i]}:{ventas[i]}");
                }
                VMAX = ventas[4];
            } while (VMAX != ventas.Max());

        }
        static void ejercicio2()    //2) GENERA LAS VOCALES DE MANERA ALEATORIA Y ORDENALAS ALFABETICAMENTE
        {
                char[] vocales = { 'a', 'e', 'i', 'o', 'u' };
                Random num = new Random();
                char[] vocalAleatorias = new char[5];
                for (int i = 0; i < vocalAleatorias.Length; i++)
                {
                    int alet = num.Next(5); // número entre 0 y 4
                    vocalAleatorias[i] = vocales[alet];
                }
                Console.WriteLine("Vocales generadas aleatoriamente:");
                for (int i = 0; i < vocalAleatorias.Length; i++)
                {
                    Console.Write(vocalAleatorias[i] + " ");
                }
                Console.WriteLine("\n");
                Array.Sort(vocalAleatorias);
                Console.WriteLine("Vocales ordenadas:");
                for (int i = 0; i < vocalAleatorias.Length; i++)
                {
                    Console.Write(vocalAleatorias[i] + " ");
                }
                Console.WriteLine();
            }
        static void ejercicio3()//3)GENERA UNA MATRIZ USANDO 0 Y 1 DONDE LA DIAGONAL SEA EL SIGNO DE DOLAR 
        {
                Console.Write("Ingrese la cantidad de filas: ");
                int filas = int.Parse(Console.ReadLine());
                Console.Write("Ingrese la cantidad de columnas: ");
                int columnas = int.Parse(Console.ReadLine());
                string[,] matriz = new string[filas, columnas];
                for (int i = 0; i < filas; i++)
                {
                    for (int j = 0; j < columnas; j++)
                    {
                        if (i == j) // diagonal principal
                        {
                            matriz[i, j] = "$";
                        }
                        else
                        {
                            // alternar entre 1 y 0
                            matriz[i, j] = ((i + j) % 2 == 0) ? "1" : "0";
                        }
                    }
                }
                Console.WriteLine("\nMatriz generada:");
                for (int i = 0; i < filas; i++)
                {
                    for (int j = 0; j < columnas; j++)
                    {
                        Console.Write(matriz[i, j] + " ");
                    }
                    Console.WriteLine();
                }
        }
    }
}

//4) GENERA 20 NÚMEROS ALEATORIOS ENTRE 1-1000 Y CUENTA CUANTOS SON PRIMOS
