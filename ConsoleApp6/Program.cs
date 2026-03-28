using System;

namespace Zadanie1_14
{
    class Salary
    {
        public double first;
        public int second;

        public void Read()
        {
            Console.WriteLine("Введите данные для расчета зарплаты:");

            Console.Write("Оклад (рублей): ");
            first = Convert.ToDouble(Console.ReadLine());

            Console.Write("Сколько дней отработано: ");
            second = Convert.ToInt32 (Console.ReadLine());
        }

        public void Display()
        {
            Console.WriteLine("Информация о сотруднике:");
            Console.WriteLine("Оклад: " + first + " рублей");
            Console.WriteLine("Отработано дней: " + second);
        }

      

        public double Summa()
        {

            int daysInMonth = 30;

       
            double result = (first / daysInMonth) * second;

            return result;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            Console.OutputEncoding = System.Text.Encoding.UTF8;

           
            Salary mySalary = new Salary();

           
            mySalary.Read();

            Console.WriteLine(); 

         
            mySalary.Display();

            Console.WriteLine();

            
            double money = mySalary.Summa();

       
            Console.WriteLine("Начисленная зарплата: " + money.ToString("F2") + " рублей");

            
            Console.ReadLine();
        }
    }
}