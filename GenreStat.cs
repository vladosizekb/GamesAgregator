using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesAgregator
{
    //Статистика по жанрам
    internal class GenreStat
    {
        public string Genre { get; init; } = ""; //Жанр
        public int GamesCount { get; init; } //Кол-во игр
        public double AverageSales { get; init; } //Средние продажи
        public double TotalSales { get; init; } //Итоговые продажи
    }
}
