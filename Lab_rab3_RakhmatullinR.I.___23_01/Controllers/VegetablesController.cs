using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;          // ← Core, не System.Web.Mvc
using Lab_rab3_RakhmatullinR.I.___23_01.Models;

namespace Lab_rab3_RakhmatullinR.I.___23_01.Controllers
{

    public class VegetablesController : Controller
    {

        private static List<Vegetable> GetVegetables()
        {
            return new List<Vegetable>
            {
                new Vegetable(1,  "Баклажан"),
                new Vegetable(2,  "Брокколи"),
                new Vegetable(3,  "Горох"),
                new Vegetable(4,  "Кабачок"),
                new Vegetable(5,  "Капуста"),
                new Vegetable(6,  "Картофель"),
                new Vegetable(7,  "Морковь"),
                new Vegetable(8,  "Лук"),
                new Vegetable(9,  "Огурец"),
                new Vegetable(10, "Перец"),
                new Vegetable(11, "Свекла"),
                new Vegetable(12, "Томат")
            };
        }


        public IActionResult FirstViewMethod()          
        {
            List<Vegetable> vegetables = GetVegetables();

            if (!vegetables.Any())
            {
                ViewBag.Error = "Список овощей пуст.";
                return View(Enumerable.Empty<Vegetable>());
            }

            ViewBag.Title = "Список овощей";
            return View(vegetables);
        }


        public IActionResult SecondViewMethod()
        {
            List<Vegetable> vegetables = GetVegetables();

            if (!vegetables.Any())
            {
                ViewBag.Error = "Список овощей пуст.";
                return View(Enumerable.Empty<Vegetable>());
            }

            IEnumerable<Vegetable> sorted = vegetables
                .OrderBy(v => v.Name, StringComparer.CurrentCultureIgnoreCase);

            ViewBag.Title = "Отсортированный список овощей (таблица)";
            return View(sorted);
        }


        public IActionResult ThirdViewMethod()
        {
            List<Vegetable> vegetables = GetVegetables();

            if (!vegetables.Any())
            {
                ViewBag.Error = "Список овощей пуст.";
                return View(new Dictionary<char, List<Vegetable>>());
            }

            Dictionary<char, List<Vegetable>> grouped = vegetables
                .OrderBy(v => v.Name, StringComparer.CurrentCultureIgnoreCase)
                .GroupBy(v => char.ToUpperInvariant(v.Name[0]))
                .OrderBy(g => g.Key)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(v => v.Name).ToList()
                );

            ViewBag.Title = "Овощи, сгруппированные по первой букве";
            return View(grouped);
        }
    }
}
