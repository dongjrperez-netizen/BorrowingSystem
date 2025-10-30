using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal class Library
    {
        private int bookID;
        private string titles;
        public string Titles { get => titles; set => titles = value; }
        public int BookID { get => bookID; set => bookID = value; }

        private int LBID;
        public int LibrarianID { get => LBID; set => LBID = value; }

    }
}
