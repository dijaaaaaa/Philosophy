using Philospoher_Database.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace Philospoher_Database
{
    internal class EducationService
    {
        public void ShowAllPhilosphers()
        {
            using var context = new PhilosophersContext();
            var philosophers = context.Philosophers.ToList();

            foreach (var philosopher in philosophers)
            {
                Console.WriteLine($"ID: {philosopher.PhilosopherId}, First Name: {philosopher.FirstName},  Last Name: {philosopher.LastName}");
            }   
        }

        public void SearchPhilosopherByName()
        {
            Console.WriteLine("Enter the first name of the philosopher: ");
            string firstName = Console.ReadLine();
            Console.WriteLine("Enter the last name of the philospher: ");
            string lastName = Console.ReadLine();

            using var context = new PhilosophersContext();

            var philosophers = context.Philosophers.ToList();

            bool found = false;

            foreach (var philosopher in philosophers)
            {
                Console.WriteLine("Philosopher Found");

                Console.WriteLine("ID: " + philosopher.PhilosopherId);
                Console.WriteLine("Name: " + philosopher.FirstName );
                Console.WriteLine("Last Name: " + philosopher.LastName);

                found = true;
                break;
            }
            if(found == false)
            {
                Console.WriteLine("Philosopher NOT FOUND :(");
            }
        }

        public void LearnAboutAPhilosopher()
        {
            using var context = new PhilosophersContext();

            ShowAllPhilosphers();

            Console.WriteLine("Enter the Philosophers ID: ");
            int philosophersID = Convert.ToInt32(Console.ReadLine());

            var philosophers = context.Philosophers.ToList();

            bool found = false;


            foreach (var philosopher in philosophers)
            {
                if (philosopher.PhilosopherId == philosophersID)
                {

                    Console.WriteLine("=========================================================");
                    Console.WriteLine("|                  FUN FACTS                            |");
                    Console.WriteLine("=========================================================");
                    Console.WriteLine("Name: " + philosopher.FirstName);
                    Console.WriteLine("Last Name: " + philosopher.LastName);
                    Console.WriteLine("Place of birth: " + philosopher.PlaceOfBirth);
                    Console.WriteLine("PLace of death: " + philosopher.PlaceOfDeath);
                    Console.WriteLine("Caouse of death: " + philosopher.CaouseOfDeath);
                    Console.WriteLine("Life Span: " + philosopher.LifeSpan);

                    found = true;
                    break;

                }

            }
            if (found == false)
            {
                Console.WriteLine("Theres no Philosopher with such ID in this DB :(");
            }
        }

        //public void DisplayBooks()
        //{
        //    using var context = new PhilosophersContext();
        //    var book = context.Books.ToList();

        //    foreach (var book in Books)
        //    {
                
        //    }
        //}
    }
}
