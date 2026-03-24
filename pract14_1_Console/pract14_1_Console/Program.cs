using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract14_1_Console
{
    class Program
    {
        static void Main(string[] args)
        {try { int n; do { Console.Write("Введите число n (> 0): "); n = int.Parse(Console.ReadLine()); } while (n < 0); Stack<int> stack = new Stack<int>(); for (int i = 1; i <= n; i++) { stack.Push(i); } Console.WriteLine($"Размерность стека: {stack.Count}"); if (stack.Count > 0) { Console.WriteLine($"Верхний элемент стека = {stack.Peek()}"); } Console.WriteLine($"Размерность стека: {stack.Count}"); Console.Write("Содержимое стека = "); if (stack.Count == 0) { Console.Write("0"); } else { while (stack.Count > 0) { Console.Write(stack.Pop() + " "); } } Console.WriteLine("\nНовая размерность стека: " + stack.Count); } catch { Console.WriteLine("неверный формат данных"); } Console.ReadKey();
        }
    }
}
