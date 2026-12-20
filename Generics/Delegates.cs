using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Generics
{
    internal class Delegates
    {
        //     тип повернення
        //        |    назва делегату
        //        |      |      перелік параметрів (без параметрів)
        //        |      |        |
        delegate void EmptyMethod();

        public void Run()
        {
            Console.WriteLine("Делегати");
            // через те, що метод PrintHello відповідає сигнатурі делегата EmptyMethod
            // (повернення - void та без параметрів) він може бути переданий до Execute
            Execute(PrintHello);
            // окрім постійних методів делегатом може бути анонімний метод (лямбда)
            Execute(PrintHello, () => Console.WriteLine("Anonymous method") );
        }
        private void PrintHello()
        {
            Console.WriteLine("Hello");
        }
        //    делегат, як тип даних, дозволяє оперувати з методами, зокрема, робити їх масиви
        //                              |
        private void Execute(params EmptyMethod[] actions)
        {
            foreach (var action in actions)
            {
                action();  // або  action.Invoke();
            }
        }
    }
}
/* Делегати
 * Делегати - типізація методів
 * оголошення делегату задає назву типу, який відповідає за сигнатуру методів:
 * які результати повертаються та які параметри приймаються
 */