namespace Task2
{
    class Program{
        
        static void xxxMain(){

        List<Circle> circles = new List<Circle>
            {
                new Circle(0, 0, 5.0),
                new Circle(10, 10, 3.0),
                new Circle(-5, 8, 4.5),
                new Circle(7, -3, 6.0),
                new Circle(-8, -6, 2.5),
                new Circle(15, 2, 7.0),
                new Circle(-12, 15, 3.5),
                new Circle(4, 12, 4.0),
                new Circle(-10, -10, 5.5),
                new Circle(20, -5, 2.0),
                new Circle(3, 18, 6.5),
                new Circle(-15, 5, 3.0),
                new Circle(8, -8, 4.0),
                new Circle(-20, -15, 7.5),
                new Circle(12, 6, 2.5),
                new Circle(-7, -12, 5.0),
                new Circle(18, -2, 3.5),
                new Circle(-3, 20, 4.5),
                new Circle(5, -18, 6.0),
                new Circle(-18, -8, 3.0)
            };
            
        CircleQueries queries = new CircleQueries(circles);  
        Console.WriteLine("=== LINQ ЗАПРОСЫ ДЛЯ ОКРУЖНОСТЕЙ ===\n");

        // 1. Окружности на прямой y = x (k=1, b=0)
        Console.WriteLine("1. Окружности на прямой y = x:");
        var circlesOnLineQuery = queries.GetCirclesOnLineQuery(1, 0).ToList();
        var circlesOnLineExtension = queries.GetCirclesOnLineExtension(1, 0).ToList();
        if (circlesOnLineQuery.Any())
        {
        Console.WriteLine("Запрос: " + string.Join(", ", queries.GetCirclesOnLineQuery(1, 0)));
        Console.WriteLine("Методы: " + string.Join(", ", queries.GetCirclesOnLineExtension(1, 0)));
        Console.WriteLine();        
        }
        else
        {
             Console.WriteLine("нет окружностей на одной прямой");
        }

        // 2. Наибольший и наименьший по периметру
        var (minPerimQuery, maxPerimQuery) = queries.GetMinMaxByPerimeterQuery();
        var (minPerimExt, maxPerimExt) = queries.GetMinMaxByPerimeterExtension();
        if (minPerimQuery!= maxPerimQuery){
        Console.WriteLine("2. Наибольший и наименьший по периметру:");
        Console.WriteLine($"Запрос - Мин: {minPerimQuery}, Макс: {maxPerimQuery}");
        Console.WriteLine($"Методы - Мин: {minPerimExt}, Макс: {maxPerimExt}");
        Console.WriteLine();
        }
        else{
            Console.WriteLine("Недостаточно значений");
        }
        

        // 3. Количество окружностей радиуса 3.0
        double radius = 3.0;
        if (queries.GetCircleCountByRadiusQuery(radius) > 0)
        {
        Console.WriteLine($"3. Количество окружностей радиуса {radius}:");
        Console.WriteLine($"Запрос: {queries.GetCircleCountByRadiusQuery(radius)}");
        Console.WriteLine($"Методы: {queries.GetCircleCountByRadiusExtension(radius)}");
        Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Таких окружностей нет");
        }
        

        // 4. Первая окружность в первой четверти
        var circlesOnFirstQuarter = queries.GetFirstCircleInFirstQuadrantQuery();
        if(circlesOnFirstQuarter !=null){
        Console.WriteLine("4. Первая окружность в первой четверти:");
        Console.WriteLine($"Запрос: {queries.GetFirstCircleInFirstQuadrantQuery()}");
        Console.WriteLine($"Методы: {queries.GetFirstCircleInFirstQuadrantExtension()}");
        Console.WriteLine();
        }
        else{
            Console.WriteLine("Таких окружностей нет");
        }
        // 5. Упорядоченный список по площади
        var ascList = queries.GetCirclesOrderedByAreaQuery(true).ToList();
        var descList = queries.GetCirclesOrderedByAreaQuery(false).ToList();
        if (ascList.Any())
        {
        Console.WriteLine("5. Упорядоченный список по площади (возрастание):");
        var ascendingQuery = queries.GetCirclesOrderedByAreaQuery(true).Take(5);
        var ascendingExt = queries.GetCirclesOrderedByAreaExtension(true).Take(5);
        Console.WriteLine("Запрос: " + string.Join(", ", ascendingQuery));
        Console.WriteLine("Методы: " + string.Join(", ", ascendingExt));
        Console.WriteLine();

        Console.WriteLine("5. Упорядоченный список по площади (убывание):");
        var descendingQuery = queries.GetCirclesOrderedByAreaQuery(false).Take(5);
        var descendingExt = queries.GetCirclesOrderedByAreaExtension(false).Take(5);
        Console.WriteLine("Запрос: " + string.Join(", ", descendingQuery));
        Console.WriteLine("Методы: " + string.Join(", ", descendingExt)); 
        }
        else
        { 
            Console.WriteLine("Нет окружностей для сортировки");
        }
        }
    }
    
}