using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2
{
    class Nodo // Se define la clase Nodo para el árbol binario
    {
        // Clasifica el valor del nodo y sus hijos izquierdo y derecho
        public int Valor;
        public Nodo Izq, Der;

        public Nodo(int valor)
        {
            Valor = valor;
            Izq = Der = null; //
        }
    }

    class Arbol // Se define la clase Arbol para manejar las operaciones del árbol binario
    {
        public Nodo Raiz;

        public Nodo Insertar(Nodo nodo, int valor) // Método para insertar nodos al árbol
        {
            if (nodo == null) return new Nodo(valor); // Verifica si el nodo es nulo, se crea uno nuevo

            Console.Write($"¿Insertar {valor} a la izquierda o derecha de {nodo.Valor}? (i/d): ");
            string resp = Console.ReadLine().ToLower();

            if (resp == "i")
                nodo.Izq = Insertar(nodo.Izq, valor);
            else
                nodo.Der = Insertar(nodo.Der, valor);

            return nodo;
        }

        public Nodo CrearEspejo(Nodo nodo) // Método para crear el árbol espejo, es decir, que los valores hijos izquierdo y derecho se intercambian
        {
            if (nodo == null) return null;

            Nodo espejo = new Nodo(nodo.Valor); // Crea un nuevo nodo con el mismo valor, solo intercambia la posición de los hijos

            espejo.Izq = CrearEspejo(nodo.Der);
            espejo.Der = CrearEspejo(nodo.Izq);

            return espejo;
        }

        public void Inorden(Nodo nodo) // Método para recorrer el árbol en inorden, que significa que primero se visita el hijo izquierdo, luego el nodo actual y finalmente el hijo derecho
        {
            if (nodo == null) return;
            Inorden(nodo.Izq);
            Console.Write(nodo.Valor + " ");
            Inorden(nodo.Der);
        }

        public void Preorden(Nodo nodo) // Método para recorrer el árbol en preorden, que significa que primero se visita el nodo actual, luego el hijo izquierdo y finalmente el hijo derecho
        {
            if (nodo == null) return;
            Console.Write(nodo.Valor + " ");
            Preorden(nodo.Izq);
            Preorden(nodo.Der);
        }

        public void Postorden(Nodo nodo) // Método para recorrer el árbol en postorden, que significa que primero se visita el hijo izquierdo, luego el hijo derecho y finalmente el nodo actual
        {
            if (nodo == null) return;
            Postorden(nodo.Izq);
            Postorden(nodo.Der);
            Console.Write(nodo.Valor + " ");
        }
    }

    class ProgramaEspejo // Clase principal para ejecutar el programa
    {
        static void Main()
        {
            Arbol arbol = new Arbol(); // Crea una instancia del árbol binario, es decir, un objeto de la clase Arbol

            Console.Write("Cuántos nodos ingresará: ");
            int n = int.Parse(Console.ReadLine());

            // EL bucle comienza con la inicialización de la variable i en 0 y se ejecuta mientras i sea menor que n.
            for (int i = 0; i < n; i++) //Es un bucle que se repite n veces, donde n es el número de nodos que el usuario desea ingresar al árbol
            {
                Console.Write($"Valor nodo #{i + 1}: ");
                int valor = int.Parse(Console.ReadLine());
                arbol.Raiz = arbol.Insertar(arbol.Raiz, valor); // Inserta el valor ingresado en el árbol
            }

            Nodo espejo = arbol.CrearEspejo(arbol.Raiz); // Crea el árbol espejo a partir del árbol original

            Console.WriteLine("\nÁrbol espejo - Inorden:");
            arbol.Inorden(espejo);

            Console.WriteLine("\nÁrbol espejo - Preorden:");
            arbol.Preorden(espejo);

            Console.WriteLine("\nÁrbol espejo - Postorden:");
            arbol.Postorden(espejo);
        }
    }
}
