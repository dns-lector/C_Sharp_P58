using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Generics
{
    internal class Intro
    {
        public void Run()
        {
            Console.WriteLine("Generic - узагальнене програмування");
            Type dbl = typeof(double);
            Console.WriteLine( FirstG<int>(10,20) );
        }

        // узагальнена функція, що повертає перший аргумент
        public T FirstG<T>(T x, T y) => x;

        // public T MaxG<T>(T x, T y) => x > y ? x : y;

        
    }
}
/* Generic - узагальнене програмування
 * Можна розглядати як розвиток шаблонного (template) програмування у С++
 * Проте
 * - template швидше є "заготовкою" за якою компілятор створює копії
 *    під кожен знайдений тип даних
 * - Generic дозволяє прямо передавати тип даних без необхідності 
 *    створення копій
 * Узагальнене програмування - створення коду, який придатний для роботи
 * з різними типами даних, які передаються в якості додаткового параметра.
 */