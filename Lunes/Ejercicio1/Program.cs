using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1
{
    class Nodo // Se define la clase Nodo
    {
        // El nodo clasifica a los hijos en derecha e izquierda
        public int Valor;
        public Nodo Izquierda, Derecha;

        public Nodo(int valor) //
        {
            Valor = valor;
            Izquierda = Derecha = null;
        }
    }

    class ArbolBinario // Se define la clase ArbolBinario
    {
        public Nodo Raiz; // Raiz del arbol

        public ArbolBinario() // Se define el constructor del arbol
        {
            Raiz = null; // Inicializa la raiz como nula
        }

        public void Insertar(int valor) // Método para insertar un nuevo nodo
        {
            Raiz = InsertarRec(Raiz, valor); // Define la ráiz del árbol, es decir, fue el primer número ingresado por el usuario
        }

        private Nodo InsertarRec(Nodo raiz, int valor) // Método para insertar los nodos hijos
        {
            if (raiz == null) return new Nodo(valor); // Verifica si posee una raíz, en caso de no tenerla, crea un nuevo nodo con el valor ingresado

            Console.WriteLine($"¿Insertar {valor} a la izquierda o derecha de {raiz.Valor}? (i/d): ");
            string respuesta = Console.ReadLine().ToLower();

            // Automatiza la clasificación de los nodos hijos, en caso de i (izquierda) y d (derecha)
            if (respuesta == "i")
                raiz.Izquierda = InsertarRec(raiz.Izquierda, valor);
            else
                raiz.Derecha = InsertarRec(raiz.Derecha, valor);

            return raiz; // Vuelve la raíz del árbol
        }

        public void Preorden(Nodo nodo) // Es el método para recorrer el árbol en preorden
        {
            if (nodo == null) return; // Verifica si el nodo es nulo
            Console.WriteLine(nodo.Valor + " ");

            // Recorre el árbol en preorden: raíz, izquierda, derecha
            Preorden(nodo.Izquierda);
            Preorden(nodo.Derecha);
        }

        public int ContarNodos(Nodo nodo) // Método que cuenta la cantidad de nodos en el árbol
        {
            if (nodo == null) return 0; // Verificación de si esta vacío
            return 1 + ContarNodos(nodo.Izquierda) + ContarNodos(nodo.Derecha); // Cuenta el nodo actual más los nodos de la izquierda y derecha
        }
    }

    class Programa // Se crea una clase Programa para ejecutar el árbol binario
    {
        static void Main()
        {
            ArbolBinario arbol = new ArbolBinario(); // Crea una instancia del árbol binario, la instancia es el objeto arbol

            Console.WriteLine("¿Cuántos nodos desea insertar? ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++) // Es un bucle para insertar los nodos, es decir, una repetición de la cantidad de nodos que el usuario desee
            {
                Console.Write($"Ingrese valor del nodo #{i + 1}: ");
                arbol.Insertar(int.Parse(Console.ReadLine()));
            }

            Console.WriteLine("\nRecorrido Preorden:");
            arbol.Preorden(arbol.Raiz); // LLama al método preorden para lograr el recorrido del árbol

            Console.WriteLine($"\n\nCantidad de nodos: {arbol.ContarNodos(arbol.Raiz)}");
        }
    }

}
