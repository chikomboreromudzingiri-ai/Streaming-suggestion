using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamingSuggestion
{
    class Program
    {
        static void Main()
        {
            
            Console.Write("How are you feeling today? (happy, sad, bored, excited): ");
            string mood = Console.ReadLine().ToLower();

            
            string suggestion = SuggestShow(mood);
            Console.WriteLine("Suggested show: " + suggestion);

            
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();

        }

        //Custom method to suggest show based on how user is feeling
        private static string SuggestShow(string mood)
        {
            string suggestion;
            //Check mood and suggest movie
            
            switch (mood)
            {
                case "happy":
                    suggestion = "Brooklyn Nine-Nine";
                    break;
                case "sad":
                    suggestion = "The Pursuit of Happyness";
                    break;
                case "bored":
                    suggestion = "Dream Home Makeover";
                    break;
                case "excited":
                    suggestion = "The Chosen";
                    break;
                default:
                    suggestion = "Read a book!";
                    break;
            }
            return suggestion;
        }
    }
}
