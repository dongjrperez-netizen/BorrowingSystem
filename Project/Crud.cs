using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal class Crud
    {
        private static ArrayList list = new ArrayList();

        public static ArrayList getList() {
            return list;
        }
        public static void delete() {
            list.Clear();
        }
        public static void BookID(int ids) {
            Library library = new Library();
            library.BookID = ids;
            list.Add(library);
        }

        public static void Title(string title)
        {
            Library library = new Library();
            library.Titles = title;
            list.Add(library);
        }
    }
}
