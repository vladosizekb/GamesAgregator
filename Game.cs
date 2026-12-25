using GamesAgregator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace GamesAgregator
{
    //класс игры
    internal class Game
    {
        public string Name { get; } //Название
        public int Year { get; } //Год
        public string Platform { get; } //Платформа
        public string Publisher { get; } //Создатель
        public double GlobalSales { get; } //Продажи
        public string Genre { get; } //Жанр

        //Конструктор класса
        public Game(string name, int year, string platform, string genre, string publisher, double globalSales)
        {
            //Проверяем граничные случае, выбрасываем через throw ошибки, которые потом будем ловить в дургом классе
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название игры не может быть пустым.", nameof(name));

            if (year < 1950 || year > DateTime.Now.Year)
                throw new ArgumentOutOfRangeException(nameof(year), "Некорректный год выхода игры.");

            if (globalSales < 0)
                throw new ArgumentOutOfRangeException(nameof(globalSales), "Продажи не могут быть отрицательными.");

            Name = name.Trim();
            Year = year;
            Platform = string.IsNullOrWhiteSpace(platform) ? "Не указана" : platform.Trim();
            Genre = string.IsNullOrWhiteSpace(genre) ? "Не указан" : genre.Trim();
            Publisher = string.IsNullOrWhiteSpace(publisher) ? "Не указан" : publisher.Trim();
            GlobalSales = globalSales;
        }
    }
}

[TestFixture]
internal class GameTests
{
    [Test]
    public void Constructor_InvalidInputs_ThrowsExceptions()
    {
        Assert.Throws<ArgumentException>(() => new Game("", 2006, "Wii", "Sports", "Nintendo", 82.74));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Game("Wii Sports", 1940, "Wii", "Sports", "Nintendo", 82.74));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Game("Wii Sports", 2006, "Wii", "Sports", "Nintendo", -1.0));
    }
}


