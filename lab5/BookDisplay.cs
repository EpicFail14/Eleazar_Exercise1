using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5
{
    public class BookDisplay
    {
        public int BookID { get; set; }

        public string Title { get; set; }

        public string AuthorName { get; set; }

        public override string ToString()
        {
            return BookID + " - " + Title + " - " + AuthorName;
        }
    }
}
