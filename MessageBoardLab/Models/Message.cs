using System;
using System.Collections.Generic;
using System.Text;

namespace MessageBoardLab.Models
{
    public class Message
    {

        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime Date { get; set; }
        public List<string> Keywords { get; set; } = new List<string>();
        public bool IsPublished { get; set; }

        public Message()
        {
            Date = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Title} ({Date:dd.MM.yyyy HH:mm})";
        }

    }
}
