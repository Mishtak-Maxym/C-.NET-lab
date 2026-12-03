using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Triangles.Models;

namespace Triangles.Controllers
{
    public class TriangleController : Controller
    {
        private const double Tolerance = 0.00001;
        private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

        public IActionResult Index() => View();

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            bool valid = context.ModelState.IsValid &&
                context.ActionArguments.Values.All(value => value switch
                {
                    Triangle t => IsValid(t),
                    Triangle[] tr => tr.Length > 0 && tr.All(IsValid),
                    _ => false
                });
            if (!valid)
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    ContentType = "text/html; charset=utf-8",
                    Content = "<!doctype html><html lang='uk'><meta charset='utf-8'><title>Помилка</title><h1>Некоректний трикутник</h1><p>Усі сторони мають бути додатними скінченними числами. Сума двох менших сторін має бути більшою за третю. Введіть усі необхідні дані.</p><p><a href='/'>Повернутися на головну</a></p></html>"
                };
            }
        }

        private static double[] Sides(Triangle t) =>
            new[] { t.Side1, t.Side2, t.Side3 }.OrderBy(x => x).ToArray();

        private static bool IsValid(Triangle t)
        {
            if (t == null) return false;
            var s = Sides(t);
            return s.All(x => double.IsFinite(x) && x > 0)
                && s[0] > s[2] - s[1] && double.IsFinite(s.Sum())
                && double.IsFinite(AreaValue(t));
        }

        private static bool Equal(double a, double b) =>
            a == b || Math.Abs(a - b) < Math.Abs(a) * Tolerance;

        private static double AreaValue(Triangle t)
        {
            var s = Sides(t);
            // Heron's formula, rearranged for better numerical stability.
            double a = s[2], b = s[1], c = s[0];
            return 0.25 * Math.Sqrt((a + (b + c)) * (c - (a - b))
                * (c + (a - b)) * (a + (b - c)));
        }

        public string Info(Triangle triangle)
        {
            var s = Sides(triangle);
            double p = Perimeter(triangle);
            string n = Environment.NewLine;
            return string.Format(Culture,
                "Triangle:{0}({1}, {2}, {3}){0}Reduced:{0}({4:F2}, {5:F2}, {6:F2}){0}{0}Area = {7:F2}{0}Perimeter = {8}",
                n, s[0], s[1], s[2], s[0] / p, s[1] / p, s[2] / p, AreaValue(triangle), p);
        }

        public string Area(Triangle triangle) => AreaValue(triangle).ToString("F4", Culture);
        public double Perimeter(Triangle triangle) => triangle.Side1 + triangle.Side2 + triangle.Side3;

        public bool IsRightAngled(Triangle triangle)
        {
            var s = Sides(triangle);
            double x = s[0] / s[2], y = s[1] / s[2];
            return Equal(x * x + y * y, 1);
        }

        public bool IsEquilateral(Triangle triangle)
        {
            var s = Sides(triangle);
            return Equal(s[0], s[2]);
        }

        public bool IsIsosceles(Triangle triangle)
        {
            var s = Sides(triangle);
            return Equal(s[0], s[1]) || Equal(s[1], s[2]);
        }

        public bool AreCongruent(Triangle tr1, Triangle tr2)
        {
            var a = Sides(tr1);
            var b = Sides(tr2);
            return Enumerable.Range(0, 3).All(i => Equal(a[i], b[i]));
        }

        public bool AreSimilar(Triangle tr1, Triangle tr2)
        {
            var a = Sides(tr1);
            var b = Sides(tr2);
            return Enumerable.Range(0, 3).All(i => Equal(a[i] / a[2], b[i] / b[2]));
        }

        public string InfoGreatestPerimeter(Triangle[] tr) =>
            Info(tr.OrderByDescending(Perimeter).First());

        public string InfoGreatestArea(Triangle[] tr) =>
            Info(tr.OrderByDescending(AreaValue).First());

        public string NumbersPairwiseNotSimilar(Triangle[] tr)
        {
            var pairs = new List<string>();
            for (int i = 0; i < tr.Length; i++)
                for (int j = i + 1; j < tr.Length; j++)
                    if (!AreSimilar(tr[i], tr[j]))
                        pairs.Add($"({i + 1}, {j + 1})");
            return string.Join(Environment.NewLine, pairs);
        }

        public string GreatesByPerimeter(Triangle[] tr) => InfoGreatestPerimeter(tr);
        public string GreatestByPerimeter(Triangle[] tr) => InfoGreatestPerimeter(tr);
        public string GreatestByArea(Triangle[] tr) => InfoGreatestArea(tr);
        public string PairwiseNonSimilar(Triangle[] tr) => NumbersPairwiseNotSimilar(tr);
    }
}
