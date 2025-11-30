using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace PFormatter.Client.Models
{
    public class Note
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Title { get; set; } = "";
        public string Content { get; set; } = "";
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
