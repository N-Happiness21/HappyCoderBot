using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberSecurityAwarenessBot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "CyberSecurity Awareness Bot";
            Chatbot bot = new Chatbot();

            bot.run();
        }
    }
}
