using GamesAgregator;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace GamesAggregator
{
    internal class Menu
    {
        private readonly GameCatalog catalog; //искомый каталог
        private string currentSortLabel = "нет"; //текущий статус сортировки
        private const int PageSize = 15; // будем выводить по 15 игр

        public Menu(GameCatalog catalog)
        {
            this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        }

        //Основной цикл работы консоли
        public void Run()
        {
            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();
                PrintHeader();

                string choice = Console.ReadLine()?.Trim() ?? ""; //Выбор пользователя
                switch (choice)
                {
                    case "1": ShowPagedCatalog(catalog.CurrentGames); break;
                    case "2": HandleAddFilter(); break;
                    case "3":
                        catalog.ResetFilters();
                        currentSortLabel = "нет";
                        Pause("Все фильтры сброшены.");
                        break;
                    case "4": HandleSort(); break;
                    case "5": HandleSearch(); break;
                    case "6": ShowStatistics(); break;
                    case "0": isRunning = false; break;
                    default: Pause("Неизвестная команда. Введите цифру от 0 до 6."); break;
                }
            }
        }

        //Вывести заголовок
        private void PrintHeader()
        {
            var filters = catalog.ActiveFilterDescriptions.ToList();
            string filtersStatus = filters.Count > 0 ? string.Join(", ", filters) : "нет";

            Console.WriteLine($"ИГРОВОЙ АГРЕГАТОР   Фильтры: {filtersStatus}   Сортировка: {currentSortLabel}");
            Console.WriteLine("  1. Показать каталог\n  2. Добавить фильтр\n  3. Сбросить фильтры\n  4. Сортировка\n  5. Поиск\n  6. Статистика\n  0. Выход");
            Console.Write("> ");
        }

        //Вывести страницу каталога
        private void ShowPagedCatalog(IReadOnlyList<Game> games)
        {
            if (games.Count == 0)
            {
                Pause("По вашему запросу ничего не найдено.");
                return;
            }

            int totalPages = (int)Math.Ceiling(games.Count / (double)PageSize); //общее число страниц
            int currentPage = 1; //текущая страница

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Найдено: {games.Count:N0}. Страница {currentPage} из {totalPages}");
                Console.WriteLine($"{"#",4} {"Год",-6} {"Название",-36} {"Платформа",-10} {"Продажи",10}");

                int startIndex = (currentPage - 1) * PageSize; //начальный индекс
                int endIndex = Math.Min(startIndex + PageSize, games.Count); //конченый индекс

                for (int i = startIndex; i < endIndex; i++)
                {
                    Game g = games[i];
                    string shortName = g.Name.Length > 34 ? g.Name[..31] + "..." : g.Name;
                    Console.WriteLine($"{i + 1,4} {g.Year,-6} {shortName,-36} {g.Platform,-10} {g.GlobalSales,8:F2} м");
                }

                Console.WriteLine("\n[n] след.  [p] пред.  [g] к странице  [номер] карточка игры  [q] в меню"); //Действие пользователя
                Console.Write("> ");
                string cmd = Console.ReadLine()?.Trim().ToLower() ?? "";

                //Выполнение выбора пользователя
                if (cmd == "q") break;
                if (cmd == "n" && currentPage < totalPages) currentPage++;
                else if (cmd == "p" && currentPage > 1) currentPage--;
                else if (cmd == "g") currentPage = ReadInt($"Введите номер страницы (1-{totalPages}): ", 1, totalPages);
                else if (int.TryParse(cmd, out int itemNumber) && itemNumber >= startIndex + 1 && itemNumber <= endIndex)
                {
                    ShowGameCard(games[itemNumber - 1]);
                }
            }
        }

        //Показать карточку игрока
        private void ShowGameCard(Game game)
        {
            Console.Clear();
            Console.WriteLine($"========================================\nНазвание:  {game.Name}\nГод:       {game.Year}\nПлатформа: {game.Platform}\nЖанр:      {game.Genre}\nИздатель:  {game.Publisher}\nПродажи:   {game.GlobalSales:F2} млн копий\n========================================");
            Pause("Нажмите Enter, чтобы вернуться к списку...");
        }

        //Выбор фильтра пользователем
        private void HandleAddFilter()
        {
            Console.WriteLine("\nВыберите тип фильтра: 1) По жанру (текст)  2) По годам (диапазон)  3) По продажам (от X млн)");
            int type = ReadInt("> ", 1, 3);

            if (type == 1)
            {
                Console.Write("Введите жанр (например, Action, Sports, Role-Playing): ");
                string genre = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(genre)) { Pause("Жанр не может быть пустым."); return; }
                catalog.FilterByGenre(genre);
            }
            else if (type == 2)
            {
                catalog.FilterByYearRange(ReadInt("Год с: ", 1950, 2030), ReadInt("Год по: ", 1950, 2030));
            }
            else
            {
                catalog.FilterByMinSales(ReadDouble("Минимальные продажи (млн копий): ", 0, 1000));
            }

            currentSortLabel = "нет";
            Pause($"Фильтр применён. Найдено игр: {catalog.CurrentGames.Count:N0}.");
        }

        //Выбор сортировки пользователем
        private void HandleSort()
        {
            Console.WriteLine("\nСортировать по: 1) Году (сначала новые)  2) Продажам (по убыванию)  3) Названию (А-Я)");
            int type = ReadInt("> ", 1, 3);

            if (type == 1) { catalog.SortByYear(false); currentSortLabel = "год (новые)"; }
            else if (type == 2) { catalog.SortBySales(false); currentSortLabel = "продажи (убыв.)"; }
            else { catalog.SortByName(true); currentSortLabel = "название (А-Я)"; }

            Pause("Каталог отсортирован.");
        }

        //Выбор критерия поиска пользователем
        private void HandleSearch()
        {
            Console.WriteLine("\nПоиск: 1) По части названия  2) Точное название (словарь)  3) По годам (бинарный поиск)");
            int type = ReadInt("> ", 1, 3);

            if (type == 1)
            {
                Console.Write("Введите часть названия: ");
                var res = catalog.SearchByPartialName(Console.ReadLine() ?? "");
                ShowPagedCatalog(res);
            }
            else if (type == 2)
            {
                Console.Write("Введите точное название игры: ");
                var res = catalog.SearchByExactName(Console.ReadLine() ?? "");
                ShowPagedCatalog(res);
            }
            else
            {
                var res = catalog.SearchByYearRangeBinary(ReadInt("Год с: ", 1950, 2030), ReadInt("Год по: ", 1950, 2030));;
                ShowPagedCatalog(res);
            }
        }

        //Показать статистику
        private void ShowStatistics()
        {
            Console.Clear();
            var stats = catalog.GetStatistics();

            Console.WriteLine($"Всего игр: {stats.TotalGames:N0}   Средние продажи: {stats.AverageSales:F2} млн   Годы: {stats.MinYear}–{stats.MaxYear}\n");
            Console.WriteLine($"{"Жанр",-18} {"Игр",10} {"Ср. продажи",15} {"Всего млн",15}");
            foreach (var item in stats.GenreBreakdown)
                Console.WriteLine($"{item.Genre,-18} {item.GamesCount,10:N0} {item.AverageSales,15:F2} {item.TotalSales,15:F2}");

            Pause("\nНажмите Enter, чтобы вернуться в меню...");
        }

        //Проичтать число в строке INT
        private int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int val) && val >= min && val <= max) return val;
                Console.WriteLine($"Ошибка: введите целое число от {min} до {max}.");
            }
        }

        //прочитать числов в строке DOUBLE
        private double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Replace(',', '.');
                if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double val) && val >= min && val <= max) return val;
                Console.WriteLine($"Ошибка: введите число от {min} до {max}.");
            }
        }

        //"Паузное" сообщение
        private void Pause(string message)
        {
            Console.WriteLine(message);
            Console.WriteLine("Нажмите Enter для продолжения...");
            Console.ReadLine();
        }
    }
}
