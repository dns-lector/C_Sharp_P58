using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Oop
{
    internal class Inheritance
    {
        public void Run()
        {

        }
    }

    internal class Product
    {
        private String _name = "";
        public String Name { get => _name; set { _name = value; } }

        public Product(String name)
        {
            _name = name;
        }
    }

    // спадкування - ":", у .NET дозволяється лише один базовий клас
    internal class Laptop : Product  
    {
        public String Manufacturer { get; set; } = "";

        // делегування конструктора: декларація про попередній виклик
        // конструктора базового класу (base)
        public Laptop(String name, String manufacturer) : base(name)
        {

            // _name = name // поля, описані як private, недоступні у спадковому класі
            // Name = name; // public поля залишаються доступними
            this.Manufacturer = manufacturer;
            // base.Name = name; // base - аналог this тільки для звернення до батьківського класу
        }
    }
}
/* Product [Product(name) ->{_name}, Name]
 * 
 *                          
 * Laptop:Product         /-----------------------------\
 * [ [Product(name) ->{_name}, Name] Manufacturer Laptop() ]
 */
/* ООП - об'єктно-орієнтована парадигма програмування
 * Центральне поняття - об'єкт - поєднання властивостей та поведінки.
 * Властивості - дані, що зберігаються в об'єкті і представляються полями
 * Поведінка - активність, що її може виконувати об'єкт, представлена методами.
 * 
 * Класи - типи даних, які описують структуру об'єктів
 * Об'єкти - це екземпляри (instance) класів. Для створення об'єкту необхідно
 *  вказати клас - "креслення", "зразок" за яким він буде створюватись.
 *  
 * Успадкування - механізм утворення нових типів на базі вже наявних типів,
 *  також відомий як "розширення" (extension), що відповідає сенсу механізму.
 *  При цьому розрізняють успадкування зі збереженням типізації та
 *  Mixin - поєднання методів без збереження даних про тип.
 *  
 * Абстрагування (узагальнення, генералізація) - створення абстрактних типів,
 *  які поєднують у собі ряд конкретних типів, наприклад тип Product узагальнює
 *  такі типи як Laptop, Display тощо
 */
