namespace Task2 
{
    public class CircleQueries
    {
        private List<Circle> _circles;

        public CircleQueries(List<Circle> circles)
        {
            _circles = circles ?? throw new ArgumentNullException(nameof(circles));
        }

        // 1. Окружности, центры которых лежат на заданной прямой y = kx + b
        public IEnumerable<Circle> GetCirclesOnLineQuery(double k, double b)
        {
            return from circle in _circles
                   where Math.Abs(circle.Y - (k * circle.X + b)) < 0.001
                   select circle;
        }

        public IEnumerable<Circle> GetCirclesOnLineExtension(double k, double b)
        {
            return _circles.Where(circle => Math.Abs(circle.Y - (k * circle.X + b)) < 0.001);
        }

        // 2. Наибольший и наименьший по периметру объект
        public (Circle min, Circle max) GetMinMaxByPerimeterQuery()
        {
            var circlesWithPerimeter = from circle in _circles
                                      let perimeter = 2 * Math.PI * circle.Radius
                                      orderby perimeter
                                      select circle;

            var minCircle = circlesWithPerimeter.FirstOrDefault();
            var maxCircle = circlesWithPerimeter.LastOrDefault();

            return (minCircle, maxCircle);
        }

        public (Circle min, Circle max) GetMinMaxByPerimeterExtension()
        {
            var minCircle = _circles.OrderBy(c => 2 * Math.PI * c.Radius).FirstOrDefault();
            var maxCircle = _circles.OrderByDescending(c => 2 * Math.PI * c.Radius).FirstOrDefault();

            return (minCircle, maxCircle);
        }

        // 3. Количество окружностей заданного радиуса
        public int GetCircleCountByRadiusQuery(double radius)
        {
            return (from circle in _circles
                    where Math.Abs(circle.Radius - radius) < 0.001
                    select circle).Count();
        }

        public int GetCircleCountByRadiusExtension(double radius)
        {
            return _circles.Count(circle => Math.Abs(circle.Radius - radius) < 0.001);
        }

        // 4. Первая окружность, лежащая в первой четверти координат
        public Circle GetFirstCircleInFirstQuadrantQuery()
        {
            return (from circle in _circles
                    where circle.X >= 0 && circle.Y >= 0
                    select circle).FirstOrDefault();
        }

        public Circle GetFirstCircleInFirstQuadrantExtension()
        {
            return _circles.FirstOrDefault(circle => circle.X >= 0 && circle.Y >= 0);
        }

        // 5. Упорядоченный список окружностей по площади (с выбором порядка)
        public IEnumerable<Circle> GetCirclesOrderedByAreaQuery(bool ascending = true)
        {
            if (ascending)
            {
                return from circle in _circles
                       let area = Math.PI * circle.Radius * circle.Radius
                       orderby area
                       select circle;
            }
            else
            {
                return from circle in _circles
                       let area = Math.PI * circle.Radius * circle.Radius
                       orderby area descending
                       select circle;
            }
        }

        public IEnumerable<Circle> GetCirclesOrderedByAreaExtension(bool ascending = true)
        {
            if (ascending)
            {
                return _circles.OrderBy(circle => Math.PI * circle.Radius * circle.Radius);
            }
            else
            {
                return _circles.OrderByDescending(circle => Math.PI * circle.Radius * circle.Radius);
            }
        }

        // Вспомогательный метод для вычисления площади
        private double GetCircleArea(Circle circle)
        {
            return Math.PI * circle.Radius * circle.Radius;
        }

        // Вспомогательный метод для вычисления периметра
        private double GetCirclePerimeter(Circle circle)
        {
            return 2 * Math.PI * circle.Radius;
        }
    }
}