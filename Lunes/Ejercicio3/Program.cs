using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3
{

    class Nodo // Se define la clase Nodo
    {
        public int Valor;
        public Nodo Izq, Der;
        public Nodo(int v) { Valor = v; } // La clase Nodo tiene un constructor que inicializa el valor del nodo, en este caso un entero
    }

    class BST // Se define la clase BST (Binary Search Tree)
    {
        public Nodo Raiz; // La clase BST tiene un atributo Raiz que es de tipo Nodo

        public void Insertar(int v) // Método para insertar un valor en el árbol
        {
            Raiz = InsertarRec(Raiz, v);
        }

        private Nodo InsertarRec(Nodo nodo, int v) // Método para insertar un valor en el árbol, en donde ocurre la verificación de valores
        {
            if (nodo == null) return new Nodo(v);

            if (v < nodo.Valor) nodo.Izq = InsertarRec(nodo.Izq, v); // Si el valor es menor, se inserta en el subárbol izquierdo
            else nodo.Der = InsertarRec(nodo.Der, v);

            return nodo;
        }

        public int Sumar(Nodo nodo) // Método para sumar los valores de los nodos del árbol
        {
            if (nodo == null) return 0;
            return nodo.Valor + Sumar(nodo.Izq) + Sumar(nodo.Der); // Se suma valor actual + valores izquierda y derecha 
        }

        public void ContarParesImpares(Nodo nodo, ref int pares, ref int impares) // Método para contar nodos pares e impares
        {
            if (nodo == null) return;

            if (nodo.Valor % 2 == 0) pares++; // Si el valor es par, se incrementa el contador de pares
            else impares++; // Si el valor es impar, se incrementa el contador de impares

            ContarParesImpares(nodo.Izq, ref pares, ref impares);
            ContarParesImpares(nodo.Der, ref pares, ref impares);
        }

        public void Postorden(Nodo nodo) // Método para recorrer el árbol en postorden, es decir, izquierda, derecha, raíz
        {
            if (nodo == null) return;
            Postorden(nodo.Izq);
            Postorden(nodo.Der);
            Console.Write(nodo.Valor + " ");
        }
    }

    class ProgramaBST // Clase principal para ejecutar el programa
    {
        static void Main()
        {
            BST arbol = new BST(); // Se crea una instancia del árbol binario de búsqueda, la instancia se refiere a "arbol"

            Console.Write("Cantidad de valores a insertar: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++) // Se inicializa para insertar los valores en el árbol
            {
                Console.Write($"Ingrese el valor #{i + 1}: ");
                arbol.Insertar(int.Parse(Console.ReadLine()));
            }

            int suma = arbol.Sumar(arbol.Raiz); // Se llama al método Sumar para obtener la suma de los valores de los nodos
            int pares = 0, impares = 0; // Se inicializan los contadores de nodos pares e impares

            arbol.ContarParesImpares(arbol.Raiz, ref pares, ref impares);

            Console.WriteLine("\nRecorrido Postorden:");
            arbol.Postorden(arbol.Raiz);

            Console.WriteLine($"\n\nSuma total = {suma}");
            Console.WriteLine($"Nodos pares = {pares}");
            Console.WriteLine($"Nodos impares = {impares}");
        }
    }

}
