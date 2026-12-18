using Philospoher_Database.Models;
using System.Drawing;
using System.Net.NetworkInformation;

namespace Philospoher_Database
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                DisplayMenu();

                Console.WriteLine("Please enter a nummber:");
                string userInput = Console.ReadLine();
                Console.WriteLine("You enterd: " + userInput);
                switch (userInput)
                {
                    case "1":
                        EducateOnPhilosophers();
                        break;
                    case "2":
                        EditDatabase();
                        break;
                    case "3":
                        CheckEditReadingList();
                        break;
                    default:
                        Console.WriteLine("Invalid input. Please try again.");
                        break;
                }
            }

            static void DisplayMenu()
            {
                Console.WriteLine("=========================================================");
                Console.WriteLine("|          Welcome to the Philosopher Database!         |");
                Console.WriteLine("=========================================================");
                Console.WriteLine("[1] Get Educated on Philospopers");
                Console.WriteLine("[2] Edit the database                                    ");
                Console.WriteLine("[3] Check/Edit your reading list                         ");
                Console.WriteLine("Please put in where youd like to go to:");
            }

            static void EducateOnPhilosophers()
            {
  
                bool educateOnPhilosophersrunning = true;

                while (educateOnPhilosophersrunning)
                {
                    EducationService education = new EducationService();

                    Console.WriteLine("=========================================================");
                    Console.WriteLine("|                  Explore Philosophy                   |");
                    Console.WriteLine("=========================================================");
                    Console.WriteLine("[1] Display all Philosophers");
                    Console.WriteLine("[2] Serach for a Philosopher by name");
                    Console.WriteLine("[3] Learn infos ablout a spesific philosopher");
                    Console.WriteLine("[4] Display all Philospohical books");
                    Console.WriteLine("[0] Return to main menu ");
                    Console.WriteLine("Little Info: By all we mean all the books/Philosophers that are in the DB btw");

                    string userInput = Console.ReadLine();
                    Console.WriteLine("You enterd" + userInput);
                    switch (userInput)
                    {
                        case "1":
                            education.ShowAllPhilosphers();
                            break;
                        case "2":
                            education.SearchPhilosopherByName();
                            break;
                        case "3":
                            education.LearnAboutAPhilosopher();
                            break;
                        case "4":
                            Console.WriteLine("doesnt work sorry");
                            break;
                        case "0":
                            DisplayMenu();
                            break;
                        default:
                            Console.WriteLine("Plese type in only the nummbers that are shown! (0-4)");
                            break;

                    }

                }

            }

            static void EditDatabase()
            {
                bool databserunning = true;

                while (databserunning)
                {
                    DatabaseService database = new DatabaseService();

                    Console.WriteLine("=========================================================");
                    Console.WriteLine("|                  Edit the Database                    |");
                    Console.WriteLine("=========================================================");
                    Console.WriteLine("[1] Add a Philosopher");
                    Console.WriteLine("[2] Edit a Philosopher");
                    Console.WriteLine("[3] Add a Book");
                    Console.WriteLine("[4] Edit a Book");
                    Console.WriteLine("[0] Return to main menu ");

                    Console.WriteLine("Pease put in one of the nummbers that are above: ");
                    string userInput = Console.ReadLine();

                    Console.WriteLine("You choose " + userInput);

                    switch (userInput)
                    {
                        case "1":
                            database.AddAPhilosopher();
                            break;
                        case "2":
                            database.EditPhilosopher();
                            break;
                        case "3":
                            Console.WriteLine("doesnt work sorry");
                            break;
                        case "4":
                            Console.WriteLine("doesnt work sorry");
                            break;
                        case "5":
                            Console.WriteLine("doesnt work sorry");
                            break;
                        case "6":
                            Console.WriteLine("doesnt work sorry");
                            break;
                        case "0":
                            DisplayMenu();
                            break;
                    }
                }

            }

            static void CheckEditReadingList()
            {
                Console.WriteLine("=========================================================");
                Console.WriteLine("|                  Your reading list                    |");
                Console.WriteLine("=========================================================");
                Console.WriteLine("[1] Display my reading list");
                Console.WriteLine("[2] Add a book to my reading list");
                Console.WriteLine("[3] Remove a book from my reading list");
                Console.WriteLine("[4] Update reading status");
                Console.WriteLine("[5] Rate a book");
                Console.WriteLine("[0] Return to main menu ");
            }

        }
    }      

}
