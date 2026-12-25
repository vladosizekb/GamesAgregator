using GamesAgregator;
using NUnit.Framework;
using System.ComponentModel.DataAnnotations;

namespace GamesAgregator
{
    internal class GameCatalog
    {
        private readonly List<Game> allGames; //Список со всеми играми
        private List<Game> filteredGames; //Игры по критериям фильтра
        private readonly Dictionary<string, Func<Game, bool>> activeFilters = new(); //Список использующихся фильров
        private readonly List<Game> gamesSortedByYear; //Список игр, отсортированных по году

        private readonly Dictionary<string, List<Game>> gamesByExactName = new(StringComparer.OrdinalIgnoreCase); //Словарь игр по названиям

       public IEnumerable<string> ActiveFilterDescriptions => activeFilters.Keys;

        public IReadOnlyList<Game> CurrentGames => filteredGames;
        //Конструктор класса
        public GameCatalog(List<Game> games)
        {
            allGames = games ?? new List<Game>();
            filteredGames = new List<Game>(allGames);
            //Создаем словарь списков игр по части названия
            gamesSortedByYear = new List<Game>(allGames);
            if (gamesSortedByYear.Count > 1)
            {
                QuickSort(gamesSortedByYear, 0, gamesSortedByYear.Count - 1, (a, b) => a.Year.CompareTo(b.Year), ascending: true);
            }

            foreach (var game in allGames)
            {
                if (!gamesByExactName.TryGetValue(game.Name, out var list))
                {
                    list = new List<Game>();
                    gamesByExactName[game.Name] = list;
                }
                list.Add(game);
            }
        }

        //Фильтр по жанру
        public void FilterByGenre(string genre)
        {
            if (string.IsNullOrWhiteSpace(genre)) //Граничный случай
                return;

            string cleanGenre = genre.Trim();
            activeFilters[$"Жанр: {cleanGenre}"] = game =>
                game.Genre.Equals(cleanGenre, StringComparison.OrdinalIgnoreCase);

            ApplyFilters();
        }

        //Поиск по имени игры
        public List<Game>  SearchByExactName(string exactName)
        {
            if (string.IsNullOrWhiteSpace(exactName))
            {
                return new List<Game>();
            }

            var results = gamesByExactName.TryGetValue(exactName.Trim(), out var found)
                ? new List<Game>(found)
                : new List<Game>();

            return results;
        }

        //Поиск по части имени игры
        public List<Game>  SearchByPartialName(string query)
        {
            var results = new List<Game>();

            if (!string.IsNullOrWhiteSpace(query))
            {
                string cleanQuery = query.Trim();
                foreach (var game in allGames)
                {
                    if (game.Name.Contains(cleanQuery, StringComparison.OrdinalIgnoreCase))
                    {
                        results.Add(game);
                    }
                }
            }
            return results;
        }

        //Фильтр по годам
        public void FilterByYearRange(int minYear, int maxYear)
        {
            //Если пользователь переепутал и ввел максимальное и минимальное значение наоборот
            if (minYear > maxYear)
                (minYear, maxYear) = (maxYear, minYear); 

            activeFilters[$"Годы: {minYear}-{maxYear}"] = game =>
                game.Year >= minYear && game.Year <= maxYear;

            ApplyFilters();
        }

        //Фильтр по продажам
        public void FilterByMinSales(double minSales)
        {
            if (minSales < 0)
                return;

            activeFilters[$"Продажи от {minSales:F1} млн"] = game =>
                game.GlobalSales >= minSales;

            ApplyFilters();
        }

        //Сброс фильров
        public void ResetFilters()
        {
            activeFilters.Clear();
            filteredGames = new List<Game>(allGames);
        }

        //Добавить фильтр
        private void ApplyFilters()
        {
            var result = new List<Game>();

            foreach (var game in allGames)
            {
                bool matchesAll = true;
                foreach (var filter in activeFilters.Values)
                {
                    if (!filter(game))
                    {
                        matchesAll = false;
                        break;
                    }
                }

                if (matchesAll)
                    result.Add(game);
            }

            filteredGames = result;
        }

        //Сортировка по годам
        public void SortByYear(bool ascending = true)
        {
            Sort((a, b) => a.Year.CompareTo(b.Year), ascending);
        }

        //Сортировка по продажам
        public void SortBySales(bool ascending = true)
        {
            Sort((a, b) => a.GlobalSales.CompareTo(b.GlobalSales), ascending);
        }

        //Сортировка по имени
        public void SortByName(bool ascending = true)
        {
            Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase), ascending);
        }

        //Общий метод Sort для всех методов выше
        private void Sort(Comparison<Game> comparison, bool ascending)
        {
            if (filteredGames.Count <= 1)
                return;

            QuickSort(filteredGames, 0, filteredGames.Count - 1, comparison, ascending);
        }

        //Быстрая сортировка
        private void QuickSort(List<Game> games, int start, int end, Comparison<Game> comparison, bool ascending)
        {
            if (start >= end)
                return;

            int middle = start + (end - start) / 2;
            (games[middle], games[end]) = (games[end], games[middle]);

            Game pivot = games[end];
            int storeIndex = start;

            for (int i = start; i < end; i++)
            {
                int compareResult = comparison(games[i], pivot);
                bool shouldSwap = ascending ? compareResult <= 0 : compareResult >= 0;

                if (shouldSwap)
                {
                    (games[i], games[storeIndex]) = (games[storeIndex], games[i]);
                    storeIndex++;
                }
            }

            (games[storeIndex], games[end]) = (games[end], games[storeIndex]);

            QuickSort(games, start, storeIndex - 1, comparison, ascending);
            QuickSort(games, storeIndex + 1, end, comparison, ascending);
        }
        //Бинарный поиск по верхней планке года
        private int BinarySearchUpperBound(List<Game> games, int maxValue)
        {
            var result = -1;
            var left = 0;
            var right = games.Count - 1;
            while (left <= right)
            {
                var mid = left + (right - left) / 2;
                if (games[mid].Year <= maxValue)
                {
                    result = mid;
                    left = mid + 1;
                }
                else
                    right = mid - 1;
            }
            return result;
        }
        //Бинарный поиск по нижней планке года
        private int BinarySearchLowerBound(List<Game> sortedGames, int minValue)
        {
            int left = 0;
            int right = sortedGames.Count - 1;
            int result = -1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (sortedGames[mid].Year >= minValue)
                {
                    result = mid;
                    right = mid - 1;
                }
                else
                {
                    left = mid + 1;
                }
            }

            return result;
        }

        //Сортировка по диапазону лет
        public List<Game> SearchByYearRangeBinary(int minYear, int maxYear)
        {
            if (minYear > maxYear)
                (minYear, maxYear) = (maxYear, minYear);

            int leftIndex = BinarySearchLowerBound(gamesSortedByYear, minYear);
            int rightIndex = BinarySearchUpperBound(gamesSortedByYear, maxYear);

            List<Game> results = (leftIndex == -1 || rightIndex == -1 || leftIndex > rightIndex)
                ? new List<Game>()
                : gamesSortedByYear.GetRange(leftIndex, rightIndex - leftIndex + 1);

            return results;
        }

        //Каталог статистики
        public CatalogStatistics GetStatistics()
        {
            if (filteredGames.Count == 0)
            {
                return new CatalogStatistics();
            }

            int minYear = int.MaxValue;
            int maxYear = int.MinValue;
            double totalSales = 0;

            var genreGroups = new Dictionary<string, (int Count, double SalesSum)>(StringComparer.OrdinalIgnoreCase);

            foreach (var game in filteredGames)
            {
                totalSales += game.GlobalSales;

                if (game.Year < minYear) minYear = game.Year;
                if (game.Year > maxYear) maxYear = game.Year;

                if (genreGroups.TryGetValue(game.Genre, out var current))
                {
                    genreGroups[game.Genre] = (current.Count + 1, current.SalesSum + game.GlobalSales);
                }
                else
                {
                    genreGroups[game.Genre] = (1, game.GlobalSales);
                }
            }

            var breakdown = new List<GenreStat>();
            foreach (var pair in genreGroups)
            {
                breakdown.Add(new GenreStat
                {
                    Genre = pair.Key,
                    GamesCount = pair.Value.Count,
                    TotalSales = pair.Value.SalesSum,
                    AverageSales = pair.Value.SalesSum / pair.Value.Count
                });
            }

            breakdown.Sort((a, b) => b.GamesCount.CompareTo(a.GamesCount));

            return new CatalogStatistics
            {
                TotalGames = filteredGames.Count,
                TotalSales = totalSales,
                AverageSales = totalSales / filteredGames.Count,
                MinYear = minYear,
                MaxYear = maxYear,
                GenreBreakdown = breakdown
            };
        }
    }
}

[TestFixture]
internal class GameCatalogTests
{
    private GameCatalog catalog = null!;

    [SetUp]
    public void Setup()
    {
        var loader = new CsvLoader();
        var games = loader.CreateListGames("vgsales.csv");
        catalog = new GameCatalog(games);
    }

    [Test]
    public void SearchByExactName_GrandTheftAutoV_FindsAll5Platforms()
    {
        // В датасете GTA V выходила на PS3, X360, PS4, XOne и PC
        var results= catalog.SearchByExactName("grand theft auto v");

        Assert.That(results.Count, Is.EqualTo(5));
        Assert.That(results.All(g => g.Name == "Grand Theft Auto V"), Is.True);
    }

    [Test]
    public void SearchByYearRangeBinary_1980To1980_Finds9AtariGames()
    {
        // В 1980 году в файле ровно 9 игр (Asteroids, Missile Command, Kaboom! и др.)
        var results= catalog.SearchByYearRangeBinary(1980, 1980);

        Assert.That(results.Count, Is.EqualTo(9));
        Assert.That(results.All(g => g.Year == 1980), Is.True);
    }

    [Test]
    public void QuickSort_BySalesDescending_PlacesWiiSportsFirst()
    {
        catalog.SortBySales(ascending: false);

        Assert.That(catalog.CurrentGames[0].Name, Is.EqualTo("Wii Sports"));
        Assert.That(catalog.CurrentGames[0].GlobalSales, Is.EqualTo(82.74).Within(0.001));
    }

    [Test]
    public void Filters_ByGenreYearAndSales_FiltersAndResetsProperly()
    {
        catalog.FilterByGenre("Sports");
        catalog.FilterByYearRange(2006, 2009);
        catalog.FilterByMinSales(20.0);

        // С продажами > 20 млн в жанре Sports за 2006-2009 только Wii Sports, Wii Sports Resort, Wii Fit, Wii Fit Plus
        Assert.That(catalog.CurrentGames.Count, Is.EqualTo(4));

        catalog.ResetFilters();
        Assert.That(catalog.CurrentGames.Count, Is.EqualTo(16327));
    }

    [Test]
    public void GetStatistics_FullDataset_ReturnsExactDatasetMetrics()
    {
        var stats = catalog.GetStatistics();

        Assert.That(stats.TotalGames, Is.EqualTo(16327));
        Assert.That(stats.MinYear, Is.EqualTo(1980));
        Assert.That(stats.MaxYear, Is.EqualTo(2020));
        // Самый популярный жанр в датасете — Action
        Assert.That(stats.GenreBreakdown[0].Genre, Is.EqualTo("Action"));
        Assert.That(stats.GenreBreakdown[0].GamesCount, Is.EqualTo(3253));
    }
}


