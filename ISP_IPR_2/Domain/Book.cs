using System;
using System.Collections.Generic;
using System.Text;

namespace ISP_IPR_2.Domain
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public double Rating { get; set; }          // ← обязательное свойство (вариант 10)
        public int Pages { get; set; }
        public int PublishedYear { get; set; }
        public string? Genre { get; set; }

        public int AuthorId { get; set; }           // FK: идентификатор группы
        public Author? Author { get; set; }         // навигация: объект группы
    }
}
