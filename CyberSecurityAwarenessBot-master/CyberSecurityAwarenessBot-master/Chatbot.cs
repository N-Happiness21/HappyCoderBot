using System;
using System.Collections.Generic;
using System.Globalization;
using System.Media;
using System.Speech.Synthesis;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml.Serialization;
using static System.Console;

namespace CyberSecurityAwarenessBot
{
    internal class Chatbot
    {

        private string userName { get; set; }
        private string botName = "HAPPYCODER"; //bot name variable

        //method calling all the methods to ensure console runs
        public void run()
        {
            Title = "CyberSecurity Awareness Bot";
            voiceGreeting();
            ASCIILogo();
            greeting();
            getUserName();
            startConversation(userName);
        }


        //dictionary for keyword topics
        Dictionary<string, string> cyberSecurityTopics = new Dictionary<string, string>()
        {
            //general topics
            {"hello", "Hello! How can I assist you with cybersecurity today?"  },
            {"hi", "Hi there! How can I assist you with cybersecurity today?" },
            {"hey", "Hey! How can I assist you with cybersecurity today?"  },

            {"how are you", "I am functioning perfectly! Ready to help you learn about staying safe online How can I assist you today?" },

            {"what is your name", "My name is Chatbot, your cybersecurity awareness bot! How can I assist you today?"  },

            {"what can you do", "I can provide information on various cybersecurity topics, answer your questions, and help you stay safe online. Just ask me anything related to cybersecurity!" },
            {"purpose", "My purpose is to educate and raise awareness about cybersecurity threats and best practices. I am here to help you understand how to protect yourself and your information online." },

            {"help", "You can ask me about various cybersecurity topics such as:\n" +
                " - password safety\n" +
                " - phishing\n" +
                " - safe browsing\n" +
                " - general cybersecurity tips\n" +
                " - cyber threats\n" +
                " - malware\n" +
                " - ransomware\n" +
                " - social engineering\n" +
                " - password security\n" +
                " - two-factor authentication\n" +
                " - data breaches\n" +
                " - firewalls\n" +
                " - encryption\n" +
                "JUST TYPE THE TOPIC YOU ARE INTERESTED IN!"},

            //cybersecurity topics
           
            {"password safety", "Password safety involves creating strong, unique passwords for each of your accounts and changing them regularly. Avoid using easily guessable information such as birthdays or common words." },
            {"phishing", "Phishing is a cyber attack that uses disguised email as a weapon. The goal is to trick the email recipient into believing that the message is something they want or need — a request from their bank, for instance, or a note from someone in their company — and to click a link or download an attachment."},
            {"safe browsing", "Safe browsing involves being cautious about the websites you visit and the links you click on. It includes using secure connections, avoiding suspicious websites, and keeping your browser and software up to date."},
            {"cybersecurity tips", "Always use strong, unique passwords, enable two‑factor authentication, and keep your software updated to protect against online threats."},
            {"cyber threats", "Cyber threats refer to the potential dangers and attacks that can compromise the security of computer systems, networks, and data."},
            {"malware", "Malware is software that is specifically designed to disrupt, damage, or gain unauthorized access to a computer system."},
            {"ransomware", "Ransomware is a type of malicious software that threatens to publish the victim's data or perpetually block access to it unless a ransom is paid."},
            {"social engineering", "Social engineering is the psychological manipulation of people into performing actions or divulging confidential information."},
            {"password security", "Password security refers to the practices and measures taken to protect passwords from being compromised."},
            {"two-factor authentication", "Two-factor authentication (2FA) is an extra layer of security used to ensure that people trying to gain access to an online account are who they say they are."},
            {"data breaches", "A data breach is an incident in which sensitive, protected, or confidential data is accessed or disclosed without authorization."},
            {"firewalls", "A firewall is a network security device that monitors and filters incoming and outgoing network traffic based on an organization's previously established security policies."},
            {"encryption", "Encryption is the method by which information is converted into secret code that hides the information's true meaning."}
        };

        //helper method to write coloured bot name
        public void writeColouredBotName(ConsoleColor color)
        {
            ForegroundColor = color;
            Write($"[{botName}] > ");
            ResetColor();
        }

        //method containing the introductory voice greeting 
        public void voiceGreeting()
        {
            try
            {
                SoundPlayer player = new SoundPlayer(@"C:\Users\Ntokozo & Jabulile\source\repos\CyberSecurityAwarenessBot\HAPPYCODERAWARENESSBOT.wav");
                player.Play();
            }
            catch
            {
                WriteLine("Audio not available");
            }

        }

        //method for the bot logo
        public void ASCIILogo()
        {
            ForegroundColor = ConsoleColor.Cyan;
            string logo = @"
|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
|                                                                                                                                                                          |
|                                /$$$$$$  /$$     /$$ /$$$$$$$  /$$$$$$$$ /$$$$$$$   /$$$$$$  /$$$$$$$$  /$$$$$$  /$$   /$$ /$$$$$$$  /$$$$$$ /$$$$$$$$ /$$     /$$        | 
|                               /$$__  $$|  $$   /$$/| $$__  $$| $$_____/| $$__  $$ /$$__  $$| $$_____/ /$$__  $$| $$  | $$| $$__  $$|_  $$_/|__  $$__/|  $$   /$$/        |
|                              | $$  \__/ \  $$ /$$/ | $$  \ $$| $$      | $$  \ $$| $$  \__/| $$      | $$  \__/| $$  | $$| $$  \ $$  | $$     | $$    \  $$ /$$/         |
|                              | $$        \  $$$$/  | $$$$$$$ | $$$$$   | $$$$$$$/|  $$$$$$ | $$$$$   | $$      | $$  | $$| $$$$$$$/  | $$     | $$     \  $$$$/          |
|                              | $$         \  $$/   | $$__  $$| $$__/   | $$__  $$ \____  $$| $$__/   | $$      | $$  | $$| $$__  $$  | $$     | $$      \  $$/           |
|                              | $$    $$    | $$    | $$  \ $$| $$      | $$  \ $$ /$$  \ $$| $$      | $$    $$| $$  | $$| $$  \ $$  | $$     | $$       | $$            |
|                              |  $$$$$$/    | $$    | $$$$$$$/| $$$$$$$$| $$  | $$|  $$$$$$/| $$$$$$$$|  $$$$$$/|  $$$$$$/| $$  | $$ /$$$$$$   | $$       | $$            |
|                               \______/     |__/    |_______/ |________/|__/  |__/ \______/ |________/ \______/  \______/ |__/  |__/|______/   |__/       |__/            |
|                                                                                                                                                                          |                                                                                                                                   
|                                                                                                                                                                          |
|                                /$$$$$$  /$$      /$$  /$$$$$$  /$$$$$$$  /$$$$$$$$ /$$   /$$ /$$$$$$$$  /$$$$$$   /$$$$$$        /$$$$$$$   /$$$$$$  /$$$$$$$$           |
|                               /$$__  $$| $$  /$ | $$ /$$__  $$| $$__  $$| $$_____/| $$$ | $$| $$_____/ /$$__  $$ /$$__  $$      | $$__  $$ /$$__  $$|__  $$__/           |
|                              | $$  \ $$| $$ /$$$| $$| $$  \ $$| $$  \ $$| $$      | $$$$| $$| $$      | $$  \__/| $$  \__/      | $$  \ $$| $$  \ $$   | $$              |
|                              | $$$$$$$$| $$/$$ $$ $$| $$$$$$$$| $$$$$$$/| $$$$$   | $$ $$ $$| $$$$$   |  $$$$$$ |  $$$$$$       | $$$$$$$ | $$  | $$   | $$              |
|                              | $$__  $$| $$$$_  $$$$| $$__  $$| $$__  $$| $$__/   | $$  $$$$| $$__/    \____  $$ \____  $$      | $$__  $$| $$  | $$   | $$              |
|                              | $$  | $$| $$$/ \  $$$| $$  | $$| $$  \ $$| $$      | $$\  $$$| $$       /$$  \ $$ /$$  \ $$      | $$  \ $$| $$  | $$   | $$              |
|                              | $$  | $$| $$/   \  $$| $$  | $$| $$  | $$| $$$$$$$$| $$ \  $$| $$$$$$$$|  $$$$$$/|  $$$$$$/      | $$$$$$$/|  $$$$$$/   | $$              |
|                              |__/  |__/|__/     \__/|__/  |__/|__/  |__/|________/|__/  \__/|________/ \______/  \______/       |_______/  \______/    |__/              |
|                                                                                                                                                                          |
|                                                                         HAPPYCODER BOT  v1.0                                                                             |
|__________________________________________________________________________________________________________________________________________________________________________|
                                                                                       /        \
                                                                                      /__________\
                                                                                      |  _   _   |
                                                                                      | | | | |  |
                                                                                      | |_| |_|  |
                                                                                      |  _____   |
                                                                                      | |     |  |
                                                                                      | |_____|  |
                                                                                      |__________| 

                                                                                Stay Safe && Stay Secure ";
            WriteLine(logo);
            ResetColor();

        }

        //method with the greeting after logo has been displayed
        public void greeting()
        {
            
            WriteLine("\n" + new string('=', 150), ForegroundColor = ConsoleColor.Green);
            TypeText("WELCOME TO HAPPYCODER, THE CYBERSECURITY AWARENESS BOT!\n" +
                " I'm here to help you learn about cybersecurity and how to stay safe online.\n", ConsoleColor.DarkGreen);
            WriteLine("\n" + new string('=', 150), ForegroundColor=ConsoleColor.Green);
            ResetColor();

            WriteLine();

            TypeText("I am HAPPYCODER your virtual assistant, and I will provide you with tips and information on how to protect yourself from cyber threats.", ForegroundColor = ConsoleColor.White);

            WriteLine();

        }


        //method to ask for the users name 
        public void getUserName()
        {

            ForegroundColor = ConsoleColor.Blue;
            WriteLine(@"
    +------------------------------------------------------+
    |                                                      |
    |   HI! I am your CYBERSECURITY AWARENESS BOT          |
    |   Type 'exit' anytime you want to end your session   |
    |                                                      |
    +------------------------------------------------------+");
            ResetColor();

            //validation loop to ensure user enters a name

            while (true)
            {
                Write("\nPlease enter your name: ");
                userName = ReadLine().Trim().ToUpper();
                 
                //checking for exit

                if (userName == "EXIT")
                {
                    WriteLine("Thank you for using the Cybersecurity Awareness Bot. Stay safe online!", ForegroundColor = ConsoleColor.DarkGreen);
                    Environment.Exit(0);
                    ResetColor() ;
                }

                //check if it is empty or contains only whitespace
                if (string.IsNullOrWhiteSpace(userName))
                {
                    WriteLine("Name cannot be empty. Please enter a valid name.", ForegroundColor = ConsoleColor.Red);
                    continue;
                   
                }


                //check minimum length
                if (userName.Length < 2)
                {
                    WriteLine("Name must be at least 2 characters long. Please enter a valid name.", ForegroundColor = ConsoleColor.Red);
                    continue;
                }

                //check for alphabetic characters only
                if (!Regex.IsMatch(userName, @"^[a-zA-Z\s\-]+$"))
                {

                    WriteLine("Name must contain only letters (A-Z), spaces, or hyphens. Please try again.");
                    continue;
                }

                //if name is valid, break out of the loop
                break;
            }

            //if login is successful, welcome user 
            Console.Clear();

            ForegroundColor = ConsoleColor.Cyan;
            WriteLine(@"
    +--------------------------------------------------------+
    ||======================================================||
    ||                                                      ||
    ||     WELCOME TO                                       ||
    ||                                                      ||
    ||                  THE CYBERSECURITY AWARENESS BOT!    ||
    ||                                                      ||
    ||     I am your trusted assistant for online safety    ||
    ||                                                      ||
    ||======================================================||
    +--------------------------------------------------------+");
            ResetColor();

            //custom user welcome message
            string welcomeMessage = $"WELCOME {userName}!\n";
            string welcomeMessage2 = $" I'm here to help you learn about cybersecurity and how to stay safe online. Let's get started!\n";
            TypeText(welcomeMessage, ConsoleColor.Magenta);
            TypeText(welcomeMessage2, ConsoleColor.White);

        }


        public void startConversation(string userName)
        {

            TypeText("Type 'help' to see a list of topics or 'exit' to quit\n", ConsoleColor.Cyan);
            
            bool hasSearched = false;

            while (true)
            {

                //user prompt - cyan colour for username
                ForegroundColor = ConsoleColor.Cyan;
                Write($"\n[{userName}] > ");
                ForegroundColor = ConsoleColor.White;

                string userInput = ReadLine().Trim().ToLower();

                //check if input is empty
                if (string.IsNullOrEmpty(userInput))
                {
                    //bot error message
                    writeColouredBotName(ConsoleColor.DarkYellow);
                    WriteLine("Input cannot be empty. Please enter a valid choice.", ForegroundColor = ConsoleColor.Red);
                    ResetColor();
                    continue;

                }

                //check is user wants to end sessionS
                if (userInput.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    WriteLine("Thank you for using the Cybersecurity Awareness Bot. Stay safe online!", ForegroundColor = ConsoleColor.DarkGreen);
                    ResetColor();
                    Environment.Exit(0);
                }



                //handle help command - dont set hasSearched flag
                if (userInput.Equals("help"))
                {
                    writeColouredBotName(ConsoleColor.DarkYellow);
                    WriteLine(cyberSecurityTopics["help"], ForegroundColor = ConsoleColor.DarkGray);
                    ResetColor();
                    WriteLine();
                    continue;
                }


                //check for alphabetic characters only
                if (!Regex.IsMatch(userInput, @"^[a-zA-Z\s\-]+$"))
                {

                    WriteLine("Input must contain only letters (A-Z), spaces, or hyphens. Please try again.");
                    continue;
                }


                
                //first heck exact match for multi-words topics
                if (cyberSecurityTopics.ContainsKey(userInput))
                {
                    writeColouredBotName(ConsoleColor.DarkYellow);
                    WriteLine(cyberSecurityTopics[userInput], ForegroundColor = ConsoleColor.DarkGray);
                    ResetColor();
                    WriteLine();

                    //show continous message after every search
                    
                        WriteLine("YOU MAY CONTINUE SEARCHING FOR ANOTHER TOPIC OR EXIT THE SESSION", ForegroundColor = ConsoleColor.Green);
                    hasSearched = true;

                    continue;                   

                }

                 //check for individual words in the user input
                string[] words = userInput.Split(' ');
                bool foundTopic = false;

                foreach (string word in words)
                {
                     //check for exact word match                   
                    if (cyberSecurityTopics.ContainsKey(word))
                    {
                        writeColouredBotName(ConsoleColor.DarkYellow);
                        WriteLine(cyberSecurityTopics[word], ForegroundColor = ConsoleColor.DarkGray);
                        foundTopic = true;
                        ResetColor();
                        WriteLine();

                        //show continous message after every search
                       
                            WriteLine("YOU MAY CONTINUE SEARCHING FOR ANOTHER TOPIC OR EXIT THE SESSION", ForegroundColor = ConsoleColor.Green);
                            hasSearched = true;
                        


                        break; //exit loop after finding the first matching topic
                    }
                }

                if (!foundTopic)
                {
                    writeColouredBotName(ConsoleColor.DarkYellow);
                    WriteLine("Sorry, I couldn't find information on that topic. Please try another topic.", ForegroundColor = ConsoleColor.Red);
                    ResetColor() ;
                }
            }

        }   


        static void TypeText(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(25); // Typing effect delay
            }
            Console.ResetColor();
        }
    }
}
