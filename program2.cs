using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hackathon
{
    internal class program2

    {

        public static List<string> Seperation(List<string> list)
        {
            List<(string title, string author)> result = new List<(string, string)>();
            foreach (var item in list)
            {
                int titlestart = item.IndexOf('"');
                int titleend = item.LastIndexOf("\"");

                string title = item.Substring(titlestart + 1, titleend - (titlestart + 1));
                string author = item.Substring(titleend + 5);
                
                string firstAuthor = author.Split(',')[0].Trim(); 
                result.Add((title, author));
            }
            List<string> finalresult=sortlist(result);
            return finalresult;


        }
        public static List<string> sortlist(List<(string title, string author)> books)
        {
            
            for (int i = 0; i < books.Count - 1; i++)
            {
                for (int j = 0; j < books.Count - i - 1; j++)
                {
                    var current = books[j];
                    var next = books[j + 1];

                    int authorCompare = string.Compare(current.author, next.author);

                    if (authorCompare > 0 ||
                       (authorCompare == 0 && string.Compare(current.title, next.title) > 0))
                    {
                        // Swap
                        books[j] = next;
                        books[j + 1] = current;
                    }
                }
            }

            return books.Select(book => book.title).ToList();
        }

            
        
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of books");
            int N=int.Parse(Console.ReadLine());
            List<string> list = new List<string>(); 
            for(int i = 0; i < N; i++)
            {
                Console.WriteLine("Enter the details in this format \"title\" by authorname");
                list.Add(Console.ReadLine());

            }
            List<string> list2=Seperation(list); 
            foreach(string s in list2)
            {
                Console.WriteLine(s);
            }
        }
    }
}
