using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01.Classes
{
    internal class Book
    {
        public int Id { get; set; }
        public int ISBN { get; set; }

        public string Title { get; set; }

        public decimal Price { get; set; }

        public int N_Of_Pages { get; set; }

        public int Year_Of_Publication { get; set; }

        public bool Is_In_Stock { get; set; }

    }
}
