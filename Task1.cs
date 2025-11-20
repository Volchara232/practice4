using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
namespace Task1
{
      public abstract class Month
      {
        protected readonly string[] name_months = 
        {
            "June", "July", "May", "December", "January", 
            "February", "March", "April", "August", 
            "September", "October", "November" 
        };
      }
      /*пунтк 1
       выбрать последовательность месяцев с длиной строки названия равной заданному числу n
       */
      public class MonthLengthFilter : Month
      {
        public IEnumerable<string> GetMonthsByLengthQuery(int n)
        {
            return from month in name_months
                   where month.Length == n
                   select month;
        }

        public IEnumerable<string> GetMonthsByLengthExtension(int n)
        {
            return name_months.Where(month => month.Length == n);
        }
      }
      /*Пункт 2
        выбрать только летние и зимние месяцы   
      */
      public class SeasonMonthFilter : Month
      {
        private readonly string[] _winterSummerMonths = 
        { 
            "december", "january", "february", "june", "july", "august" 
        };

        public IEnumerable<string> GetSeasonMonthsQuery()
        {
            return from month in name_months
                   where _winterSummerMonths.Contains(month.ToLower())
                   select month;
        }

        public IEnumerable<string> GetSeasonMonthsExtension()
        {
            return name_months.Where(month => _winterSummerMonths.Contains(month));
        }
       }
       /*Пункт 3
       вывести названия месяцев в алфавитном порядке
       */
       public class MonthSorter : Month
        {
        public IEnumerable<string> GetSortedMonthsQuery()
        {
            return from month in name_months
                   orderby month
                   select month;
        }

        public IEnumerable<string> GetSortedMonthsExtension()
        {
            return name_months.OrderBy(month => month);
        }
        }
        /*Пункт 4
        подсчитать количество месяцев, содержащих в названии букву «u» и
        длиной имени не менее 4-х символов.
        */
        public class MonthCounter : Month
        {
        public int CountMonthsWithUQuery()
        {
            return (from month in name_months
                    where month.Contains("u", StringComparison.OrdinalIgnoreCase) 
                    && month.Length >= 4
                    select month).Count();
        }

        public int CountMonthsWithUExtension()
        {
            return name_months.Count(month => 
                month.Contains("u", StringComparison.OrdinalIgnoreCase) && month.Length >= 4);
        }
        }
        /*Дополнительное задание
        */
        public class MonthFoundA : Month
        {
            public IEnumerable<(string Month, int Count)> CountA()
            {
                return from month in name_months
                    select (month, month.Count(a => char.ToLower(a) == 'a'));
            }
        } 
        
        class Task1
        {
        static void Main()
        {
            Console.WriteLine("=== LINQ ПРАКТИКА ===\n");

            // 1. 
            var lengthFilter = new MonthLengthFilter();
            Console.WriteLine("1. Месяцы с длиной 4:");
            if (lengthFilter.GetMonthsByLengthQuery(4).Count() > 0)
            {
            Console.WriteLine($"Запрос: {string.Join(", ", lengthFilter.GetMonthsByLengthQuery(4))}");
            Console.WriteLine($"Методы: {string.Join(", ", lengthFilter.GetMonthsByLengthExtension(4))}\n");
            }
            else
            {
                Console.WriteLine("Таких нет");
            }
            // 2.
            var seasonFilter = new SeasonMonthFilter();
            Console.WriteLine("2. Летние и зимние месяцы:");
            Console.WriteLine($"Запрос: {string.Join(", ", seasonFilter.GetSeasonMonthsQuery())}");
            Console.WriteLine($"Методы: {string.Join(", ", seasonFilter.GetSeasonMonthsExtension())}\n");

            // 3. 
            var sorter = new MonthSorter();
            Console.WriteLine("3. Месяцы в алфавитном порядке:");
            if (sorter.GetSortedMonthsQuery().Any())
            {
            Console.WriteLine($"Запрос: {string.Join(", ", sorter.GetSortedMonthsQuery())}");
            Console.WriteLine($"Методы: {string.Join(", ", sorter.GetSortedMonthsExtension())}\n");
            }
            else{
                Console.WriteLine("массив пустой");
            }
            // 4. 
            var counter = new MonthCounter();
            Console.WriteLine("4. Количество месяцев с буквой 'u' и длиной ≥ 4:");
            if (counter.CountMonthsWithUQuery() != 0){
            Console.WriteLine($"Запрос: {counter.CountMonthsWithUQuery()}");
            Console.WriteLine($"Методы: {counter.CountMonthsWithUExtension()}\n");
            }
           
            else {
                Console.WriteLine("Таких слов нет");
            }
            // ДОП
            var counterA = new MonthFoundA();
            Console.WriteLine("=== ДОПОЛНИТЕЛЬНО ===");
            foreach (var (month, count) in counterA.CountA())
            {
                Console.WriteLine($"  {month}: {count} букв(ы) 'a'");
            }
         
        }
        }



}