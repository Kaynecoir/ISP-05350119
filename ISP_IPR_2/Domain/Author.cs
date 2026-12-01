using System;
using System.Collections.Generic;
using System.Text;

namespace ISP_IPR_2.Domain
{
    public class Author
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public DateTime? BirthDate { get; set; }
        public string? PhotoFileName { get; set; }  // п.7: только имя, не BLOB
        public List<Book> Books { get; set; } = []; // 1-ко-многим
    }
}
