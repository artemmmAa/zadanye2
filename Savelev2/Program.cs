using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Savelev2
{
        class Работник
        {
            public string ФИО { get; set; }
            public int Оклад { get; set; }

            public Работник(string фио, int оклад)
            {
                ФИО = фио;
                Оклад = оклад;
            }

            public void Показать()
            {
                Console.WriteLine($"Работник: ФИО = {ФИО}, Зарплата = {Оклад}");
            }
            public int Зарплата()
            {
                return Оклад;
            }
        }
        class Инженер
        {
            private Работник работник; 
            public string Специальность { get; set; }

            public Инженер(string фио, int оклад, string специальность)
            {
                работник = new Работник(фио, оклад);
                Специальность = специальность;
            }

            public void Показать()
            {
                Console.WriteLine($"Инженер: ФИО = {работник.ФИО}, зарплата = {работник.Зарплата()}");
            }

            public int Зарплата()
            {
                return работник.Зарплата(); 
            }
        }

        
        class Продавец
        {
            private Работник работник; 
            public int ОбъемПродаж { get; set; }
            public double ПроцентОтПродаж { get; set; }

            public Продавец(string фио, int оклад, int объемПродаж, double процентОтПродаж)
            {
                работник = new Работник(фио, оклад);
                ОбъемПродаж = объемПродаж;
                ПроцентОтПродаж = процентОтПродаж;
            }

            public void Показать()
            {
                Console.WriteLine($"Продавец: ФИО = {работник.ФИО}, зарплата = {Зарплата()}");
            }

            public int Зарплата()
            {
                int премия = (int)(ОбъемПродаж * ПроцентОтПродаж / 100);
                return работник.Оклад + премия; 
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                
                Инженер инженер = new Инженер("Петров Игорь Кириллович", 70000, "Программист");
                Продавец продавец = new Продавец("Сидоров Александр Гайдукевич", 30000, 100000, 5);
                Работник работник = new Работник("Бахмут Никита Борисович", 50000);
                
                инженер.Показать();
                продавец.Показать();
                работник.Показать();
                
                Console.WriteLine($"Зарплата инженера: {инженер.Зарплата()}");
                Console.WriteLine($"Зарплата продавца: {продавец.Зарплата()}");
                Console.WriteLine($"Зарплата работника: {работник.Зарплата()}");

                Console.ReadKey();
            }
        }
    }
