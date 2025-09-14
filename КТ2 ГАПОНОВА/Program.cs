using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace КТ2_ГАПОНОВА
{
    internal class Program
    {
        public class book
        {
            //публичное название
            //приватные кол-во страничек
            //свойство для доступа к кол-ву страниц с проверкой
            public string Title;
            private int ppages;
            public int Pages
            {
                get { return ppages; } //возвращаем значение и проверяем, что значение больше или равно 1
                set
                {
                    if (value >= 1)
                        ppages = value;
                    else
                        Console.WriteLine("количество страниц не может быть меньше 1");
                }
            }
        
        public void PrintInfo()
        { //метод чтоб сделать вывод информации о книге
            Console.WriteLine($"книга:{Title}");
                Console.WriteLine($"страниц:{Pages}");

        }
            static void Main(string[] args)
            { //создаем новый объект и вписываем данные
                book b = new book();
                b.Title = ("Мертвые души");
                b.Pages = 300;
                b.PrintInfo();
                b.Pages = -1; //проверка, чтоб вышло сообщение об ошибке
            }


        }
    }
}
