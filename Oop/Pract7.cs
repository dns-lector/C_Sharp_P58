using System;
using System.Collections.Generic;
using System.Text;

// https://materials.itstep.org/content/8cc540e5-b27a-415b-aacc-080d1baeeab7/uk
namespace C_Sharp_P58.Oop
{
    internal class Pract7
    {
        public void Run()
        {
            Array arr = new() { Data = [1, 2, 3, 4, 5] };
            String addon;
            if (arr is IMath math)
            {
                addon = $" min: {math.Min()}, max: {math.Max()}, avg: {
                    math.Avg():F2}, includes 3: {
                    math.Search(3)}, includes 7: {math.Search(7)}";
            }
            else addon = " -- END OF MESSAGE --";

            if(arr is IOutput otp)
            {
                otp.Show();
                Console.WriteLine();
                otp.Show(addon);
            }
            else
            {
                Console.WriteLine("Object does not implement IOutput");
            }
        }
    }

    interface IOutput
    {
        void Show();
        void Show(String addon);
    }
    interface IMath
    {
        int Max(); // — повертає максимум;
        int Min(); // — повертає мінімум;
        float Avg(); // — повертає середньоарифметичне;
        bool Search(int valueToSearch); // — шукає valueSearch всередині контейнера даних.Повертає true, якщо значення знайдено.Повертає false, якщо значення не знайдено.
    }
    class Array : IOutput, IMath
    {
        public int[] Data { get; set; } = [];

        public float Avg() => (float)Data.Average();
        
        public int Max() => Data.Max();

        public int Min() => Data.Min();

        public bool Search(int valueToSearch) => Data.Any(x => x == valueToSearch);

        public void Show()
        {
            Console.Write(String.Join(", ", Data));
        }

        public void Show(string addon)
        {
            Show();
            Console.Write(addon);
        }
    }
}
/* Завдання 1
Створіть інтерфейс IOutput. У ньому має бути два методи:
void Show() — відображає інформацію;
void Show(string info) — відображає інформацію та інформаційне повідомлення, яке було вказано в параметрі info.
Створіть клас Array (масив цілого типу) з необхідними методами. Цей клас має імплементувати інтерфейс IOutput.
Метод Show() — відображає на екран елементи масиву.
Метод Show(string info) — відображає на екран елементи масиву та інформаційне повідомлення, зазначене в параметрі info.
Напишіть код для тестування отриманої функціональності.
 */