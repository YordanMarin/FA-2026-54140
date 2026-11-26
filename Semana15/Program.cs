using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana15 {
    internal class Program {
        static void Main(string[] args) {
            int opcion;
            do {
                do {
                    Console.Clear();
                    Console.WriteLine("=== SISTEMA DE REGISTRO DE REGISTRO DE PRODUCTOS ===");
                    Console.WriteLine("1. Registrar");
                    Console.WriteLine("2. Mostrar");
                    Console.WriteLine("3. Modificar");
                    Console.WriteLine("4. Salir\n");
                    Console.Write("Seleccione una opción: ");
                    string entrada = Console.ReadLine();
                    if (!int.TryParse(entrada, out opcion) || opcion < 1 || opcion > 4) {
                        Console.Write("\nEntrada inválida. Presione una tecla para intentarlo nuevamente...");
                        Console.ReadKey();
                    }
                } while (opcion < 1 || opcion > 4);
                switch (opcion) {
                    case 1: registrar(); break;
                    case 2: mostrar(); break;
                    case 3: break;
                    case 4: Console.WriteLine("\nSaliendo del programa..."); return;
                }
                if (opcion != 4) {
                    Console.Write("\nPresione una tecla para regresar al menú...");
                    Console.ReadKey();
                }
            } while (opcion != 4);
        }
        static string[,] productos = new string[0, 3];
        static int cant = 0;
        
        static void redimensionar(int nt) {
            string[,] nuevoArreglo = new string[nt,3];

            for(int i = 0; i < cant; i++) {
                for(int j = 0; j < productos.GetLength(1); j++) {
                    nuevoArreglo[i,j]= productos[i,j];
                }
            }
            productos = nuevoArreglo;
        }
        static void registrar() {
            redimensionar(cant + 1);
            Console.Write("Ingrese el nombre del producto: ");
            productos[cant,0] = Console.ReadLine();
            Console.Write("Ingrese el stock del producto: ");
            productos[cant, 1] = Console.ReadLine();
            Console.Write("Ingrese el precio del producto: ");
            productos[cant, 2] = Console.ReadLine();

            cant++;
            Console.WriteLine("\nProducto registrado correctamente.!");
        }

        static void mostrar() {
            for( int i = 0;i < cant; i++) {
                Console.WriteLine($"Producto {i + 1}:");
                Console.WriteLine($"Nombre: {productos[i, 0]}");
                Console.WriteLine($"Stock: {productos[i, 1]}");
                Console.WriteLine($"Precio: {productos[i, 2]}");
                Console.WriteLine();
            }
        }

        static void ejer1() {
            int[,] matriz = new int[4, 4];

            for (int i = 0; i < matriz.GetLength(0); i++) {
                for (int j = 0; j < matriz.GetLength(1); j++) {
                    if (i == j) matriz[i, j] = 0;
                    else matriz[i, j] = 5;
                }
            }

            for (int i = 0; i < matriz.GetLength(0); i++) {
                for (int j = 0; j < matriz.GetLength(1); j++) {
                    Console.Write(matriz[i, j] + "\t");
                }
                Console.WriteLine();
            }
            Console.ReadKey();
        }

        static void ejer2() {
            Console.Write("Ingrese la cantidad: ");
            int cant = int.Parse(Console.ReadLine());

            int[,] matriz = new int[cant, cant];
            Random rnd = new Random();

            Console.Write("\nMATRIZ ALEATORIA: \n");
            for (int i = 0;i < matriz.GetLength(0); i++) {
                for(int j = 0;j < matriz.GetLength(1); j++) {
                    matriz[i, j] = rnd.Next(40, 51);
                    Console.Write(matriz[i,j] + "\t");
                }
                Console.WriteLine();
            }

            int[,] matrizT = new int[cant, cant];

            Console.Write("\nMATRIZ TRANSPUESTA: \n");
            for (int i = 0; i < matriz.GetLength(0); i++) {
                for (int j = 0; j < matriz.GetLength(1); j++) {
                    matrizT[i,j] = matriz[j,i];
                    Console.Write(matrizT[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        static void ejer3() {
            Console.Write("Ingrese la cantidad de filas: ");
            int f = int.Parse(Console.ReadLine());
            Console.Write("Ingrese la cantidad de columnas: ");
            int c = int.Parse(Console.ReadLine());

            int[,] matriz = new int[f, c];
            Random rnd = new Random();

            Console.WriteLine("\nMATRIZ:");
            for(int i = 0;i < f; i++) {
                for(int j = 0; j < c; j++) {
                    matriz[i, j] = rnd.Next(20, 31);
                    Console.Write(matriz[i, j] + "\t");
                }
                Console.WriteLine();
            }
            int[] suma = new int[c];
            for(int i = 0; i < f; i++) {
                for( int j = 0; j < c; j++) {
                    suma[j] += matriz[i, j];
                }
            }
            Console.ForegroundColor = ConsoleColor.Yellow;
            for(int i = 0; i < suma.Length; i++) {
                Console.Write(suma[i] + "\t");
            }
            Console.ReadKey();
        }
    }
}
