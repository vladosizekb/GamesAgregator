using GamesAgregator;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GamesAgregator
{
    internal class CsvLoader
    {
        private string[] SplitCsvLine(string line)
        {
            // Регулярное выражение для корректного разбиения CSV с кавычками
            return Regex.Split(line, ",(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)");
        }

        //Создать список всех игр
        public List<Game> CreateListGames(string filename)
        {
            var games = new List<Game>();
            var lines = File.ReadAllLines(filename, Encoding.UTF8).Skip(1);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) //Граничный случай
                    continue;

                var columns = SplitCsvLine(line);
                var game = GameParser(columns);
                if (game != null)
                {
                    games.Add(game);
                }
            }
            return games;
        }

        //Парсер строки с игрой
        private Game? GameParser(string[] columns)
        {
            if (columns == null || columns.Length < 11) //Отбросим варианты, меньшие 11 критериев
                return null;
            var yearValid = int.TryParse(columns[3], out int year); //Корректность года
            var salesValid = double.TryParse(
                columns[10],
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out double globalSales); //Корректность продаж

            if (!yearValid || !salesValid) //null, если некорректно
                return null;

            try
            {
                return new Game(
                    name: columns[1].Trim('"'),
                    platform: columns[2],
                    year: year,
                    genre: columns[4],
                    publisher: columns[5],
                    globalSales: globalSales);
            }
            catch (ArgumentException) //Ловим ошибку
            {
                return null;
            }
        }
    }
}

[TestFixture]
internal class CsvLoaderTests
{
    [Test]
    public void Load_RealDataset_LoadsValidAndSkips271BrokenYearRows()
    {
        var loader = new CsvLoader();
        var games = loader.CreateListGames("vgsales.csv");

        // Из 16598 строк 271 имеют Year  ==  "N/A", должно загрузиться ровно 16327 игр
        Assert.That(games.Count, Is.EqualTo(16327));

        // Проверяем первую запись
        Assert.That(games[0].Name, Is.EqualTo("Wii Sports"));
        Assert.That(games[0].GlobalSales, Is.EqualTo(82.74).Within(0.001));
    }

    [Test]
    public void Load_EdgeCasesFromDataset_HandlesQuotesAndNA()
    {
        string tempFile = Path.GetTempFileName();
        File.WriteAllLines(tempFile, new[]
        {
            "Rank,Name,Platform,Year,Genre,Publisher,NA_Sales,EU_Sales,JP_Sales,Other_Sales,Global_Sales",
            "945,\"Hey You, Pikachu!\",N64,1998,Simulation,Nintendo,0.83,0.06,0.93,0,1.83",
            "2411,Monster Strike 3DS,3DS,2015,Action,\"mixi, Inc\",0,0,0.86,0,0.86",
            "180,Madden NFL 2004,PS2,N/A,Sports,Electronic Arts,4.26,0.26,0.01,0.71,5.23"
        });


            var loader = new CsvLoader();
            var games = loader.CreateListGames(tempFile);

            Assert.That(games.Count, Is.EqualTo(2));;
            Assert.That(games[0].Name, Is.EqualTo("Hey You, Pikachu!"));
            Assert.That(games[1].Publisher, Is.EqualTo("mixi, Inc"));
    }
}


