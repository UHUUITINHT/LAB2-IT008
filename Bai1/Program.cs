using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Bai1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int month;
            do
            {
                Console.Write("Nhap thang: ");
                month = int.Parse(Console.ReadLine());
                if (month < 1 || month > 12)
                {
                    Console.WriteLine("Thang khong hop le! Vui long nhap lai");
                }
            } while (month < 1 || month > 12);
            int year;
            do
            {
                Console.Write("Nhap nam: ");
                year = int.Parse(Console.ReadLine());
                if (year < 1)
                    Console.WriteLine("Nam khong hop le! Vui long nhap lai");
            } while (year < 1);
            Console.WriteLine($"Month: {month:D2}/{year}");
            string[] days = { "Sun", "Mon", "Tue", "Web", "Thu", "Fri", "Sat" };
            foreach (string day in days)
                Console.Write($"{day,5}");
            Console.WriteLine();
            DateTime firstDay = new DateTime(year, month, 1);
            int startDay = (int)firstDay.DayOfWeek;
            int daysInMonth = DateTime.DaysInMonth(year, month);
            for (int i = 0; i < startDay; i++)
                Console.Write("     ");
            for (int day = 1; day <= daysInMonth; day++)
            {
                Console.Write($"{day,5}");
                if ((startDay + day) % 7 == 0)
                    Console.WriteLine();
            }
            Console.WriteLine();

        }
    }
}
