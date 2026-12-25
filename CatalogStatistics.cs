using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesAgregator
{
    //Статистика каталога
    internal class CatalogStatistics
    {
        public int TotalGames { get; init; } //Всего игр
        public double AverageSales { get; init; } //Средние продажи
        public double TotalSales { get; init; } //Итоговые продажи
        public int MinYear { get; init; } //Минимальный год
        public int MaxYear { get; init; } //Максимальный год
        public List<GenreStat> GenreBreakdown { get; init; } = new();
    }
}
