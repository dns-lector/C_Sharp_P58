using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Intro
{
    internal class Exceptions
    {
        public void Run()
        {
            Console.WriteLine("Винятки, обробка виняткових ситуацій (Exception Handling)");
            throw new Exception();
        }
    }
}
/* Винятки, обробка виняткових ситуацій (Exception Handling)
 * У .NET винятки є частиною платформи і контролюються нею. 
 * Винятки позначають, що нормальна робота не може бути продовжена
 * і повідомляють причину виникнення проблеми
 * - типом винятку (класом)
 * - повідомленням, що передаєтся з об'єктом-винятком
 * Всі винятки є похідними від спільного класу Exception, але 
 * створення винятків цього типу не рекомендується, оскільки
 * губиться інформація про характер винятку.
 */