using System.Text.RegularExpressions;

namespace Hackathon
{
    internal class Program
    {
        public static Dictionary<string, int> frequency(string str)
        {
            MatchCollection matches = Regex.Matches(str.ToLower(), @"[a-zA-Z]+");

            Dictionary<string, int> keyValuePairs = new Dictionary<string, int>();
            foreach (Match match in matches) {
                if (keyValuePairs.ContainsKey(match.Value)) {
                    keyValuePairs[match.Value]++;
                }
                else
                {
                    keyValuePairs[match.Value] = 1;
                }
            }
                //var sorted = keyValuePairs.OrderByDescending(kv => kv.Key).ThenByDescending(kvp => new string(kvp.Key.Reverse().ToArray())).ToDictionary(kv => kv.Key,kv=> kv.Value);
                //return sorted;
                Dictionary<string, int> keyValuePairs1 = SortDictionary(keyValuePairs);
            return keyValuePairs1;
        }
        static Dictionary<string, int> SortDictionary(Dictionary<string, int> input)
        {
            var list = new List<KeyValuePair<string, int>>(input);

            
            list.Sort((a, b) =>
            {
               
                int valueCompare = b.Value.CompareTo(a.Value);
                if (valueCompare != 0)
                    return valueCompare;

                
                string reversedA = new string(a.Key.ToCharArray().ToArray());
                string reversedB = new string(b.Key.ToCharArray().ToArray());
                return string.Compare(reversedB, reversedA);
            });

            
            var sortedDict = new Dictionary<string, int>();
            foreach (var kvp in list)
            {
                sortedDict[kvp.Key] = kvp.Value;
            }

            return sortedDict;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter the string");
            string input = Console.ReadLine();
            var map = frequency(input);
            foreach (var kvp in map)
            {
                Console.WriteLine($"{kvp.Value} {kvp.Key}");
            }


        }        
                    
    }
}
