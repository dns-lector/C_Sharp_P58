using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Generics
{
    internal class PractDelegates
    {
        delegate void MessagePrinter(String message);

        public void Run()
        {
            MessagePrinter[] printers = [PrintLower, PrintUpper];
            String message = "Hello, World!";
            Console.WriteLine($"Зареєстровано принтерів: {printers.Length}");
            Console.WriteLine("Який використати?");
            int choice = Convert.ToInt32(Console.Read() - '0');
            printers[choice - 1](message);
        }

        private void PrintUpper(String message)
        {
            Console.WriteLine(message.ToUpper());
        }

        private void PrintLower(String message)
        {
            Console.WriteLine(message.ToLower());
        }
    }
}
/* https://lb.itstep.org/materials?id_form=14&id_spec=1767&lang=uk
 * Завдання 1
Створіть додаток, що відображає текстове повідомлення. 
Використовуйте механізм делегатів. 
Делегат повинен повертати void і приймати один параметр типу string (текст повідомлення). 
Для тестування додатка створіть різні методи для виклику через делегат.
 */