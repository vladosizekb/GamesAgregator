using GamesAgregator;
using System;
using System.Collections.Generic;
using System.Text;

namespace GamesAggregator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задали кодироввки, которые будут принимать данные на вход и на выход
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            //Открываем файл
            string filePath = "games.csv";
            var loader = new CsvLoader();
            var games = loader.CreateListGames(filePath);

            //"Прдеменю"
            Console.WriteLine($"Успешно загружено игр: {games.Count:N0}.");
            Console.WriteLine("Нажмите Enter, чтобы открыть меню...");
            Console.ReadLine();

            //Само меню
            var catalog = new GameCatalog(games);
            var menu = new Menu(catalog);
            menu.Run();
        }
    }
}

