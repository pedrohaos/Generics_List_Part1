using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace List
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var lista = new List<string>() { "Maria", "Ana", "Pedro", "Carlos", "Zé" };

            var numeros = new List<int>() { 9, 5, 4, 1, 7, 8, 3, 6, 9, 0 };

            //var listaAdd = AddElementos(lista);
            /*string[] colecao = {"Diana", "Dafiny"};
            var listaAddColecao = AddColecaoElementos(lista, colecao);*/
            //var numerosRemovidos = RemoveElementos(numeros);

            /*foreach (int item in numerosRemovidos)
            {
                Console.Write(item + ", ");
            }*/

            //AcessaEAtualizaElemento(lista);

            //Utilizando Count & Contains
            /*for (int i = 0; i < lista.Count; i++)
            {
                Console.Write(lista[i] + ", ");
            }*/

            /*bool res1 = lista.Contains("Maria"); // true
            bool res2 = lista.Contains("Zé"); // true
            bool res3 = lista.Contains("maria"); // false
            bool res4 = lista.Contains("Ze"); // false

            Console.Write($"{res1}, {res2}, {res3}, {res4}");*/

            OrdenaELimpaLista(lista);

        }

        private static List<string> AddElementos(List<string> lista)
        {
            lista.Add("Marta"); // Esse elemento sera adicionado no fim da lista

            lista.Insert(2, "Bia"); // Esse elemento sera adicionado no index escolido

            return lista;
        }

        private static List<string> AddColecaoElementos(List<string> lista, string[] colecao)
        {
            lista.AddRange(colecao);// Adiciona a coleção no fim da lista

            lista.InsertRange(1, colecao);// Adiciona a coleção apartir do index escolido

            return lista;
        }

        private static List<int> RemoveElementos(List<int> lista)
        {
            lista.Remove(7);// Ira remover o elemento 

            lista.RemoveAt(4);// Ira remover o elemento do Index 4

            lista.RemoveRange(0, 2);// Ira remover 2 elementos apartir do intex 0
            
            return lista;
        }

        private static void AcessaEAtualizaElemento(List<string> lista)
        {
            //acessando elemento
            Console.Write($"{lista[0]}, {lista[3]}");

            //Atualiza elemento
            Console.Write($"\n{lista[0] = "Andre"}, {lista[3] = "Jorel"}");
        }

        private static void OrdenaELimpaLista(List<string> lista)
        {
            Console.WriteLine(lista.Count+" Elementos");
            Console.WriteLine();
            foreach (string nomes in lista)
            {
                Console.WriteLine(nomes);
            }
            Console.WriteLine();
            Console.WriteLine(lista.Count + " Elementos");
            Console.WriteLine();
            lista.Sort();//ordena lista de forma ascendente
            foreach (string nomes in lista)
            {
                Console.WriteLine(nomes);
            }
            Console.WriteLine();
            lista.Clear();
            Console.WriteLine(lista.Count + " Elementos");
            Console.WriteLine();
            foreach (string nomes in lista)
            {
                Console.WriteLine(nomes);
            }
            Console.WriteLine("Fim");
        }
    }
}
