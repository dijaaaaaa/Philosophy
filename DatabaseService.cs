using Philospoher_Database.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace Philospoher_Database
{
    internal class DatabaseService
    {
        public void AddAPhilosopher()
        {
            using var context = new PhilosophersContext();
            Philosopher philosopher = new Philosopher();

            Console.WriteLine("Enter the first name of the philosopher: ");
            philosopher.FirstName = Console.ReadLine();

            Console.WriteLine("Enter the last name of the philosopher: ");
            philosopher.LastName = Console.ReadLine();

            Console.WriteLine("Enter place od birth: ");
            Console.WriteLine("CITY ONLY PLS");
            philosopher.PlaceOfBirth = Console.ReadLine();

            Console.WriteLine("Enter date of death: ");
            Console.WriteLine("EX. 1999-10-21");
            philosopher.DateOfDeath = DateOnly.Parse(Console.ReadLine());

            Console.WriteLine("Enter date of death: ");
            Console.WriteLine("EX. 1999-10-21");
            philosopher.DateOfDeath = DateOnly.Parse(Console.ReadLine());

            Console.WriteLine("Couse of death: ");
            philosopher.CaouseOfDeath = Console.ReadLine();

            Console.WriteLine("Place of death: ");
            Console.WriteLine("CITY ONLY");
            philosopher.PlaceOfDeath = Console.ReadLine();

            Console.WriteLine("Life span: ");
            philosopher.LifeSpan = Convert.ToInt32(Console.ReadLine());

            context.Philosophers.Add(philosopher);
            context.SaveChanges();

            Console.WriteLine("Added the Philopher!");
        }

        public void EditPhilosopher()
        {
            using var context = new PhilosophersContext();

            EducationService education = new EducationService();
            education.ShowAllPhilosphers();

            Console.WriteLine("Enter the id of the philosppher whos things youd like to edit: ");
            int ID = Convert.ToInt32(Console.ReadLine());

            var philosophers = context.Philosophers.ToList();

            foreach (var philosopher in philosophers)
            {
                if (philosopher.PhilosopherId == ID)
                {
                    Console.WriteLine("Enter the first name of the philosopher: ");
                    philosopher.FirstName = Console.ReadLine();

                    Console.WriteLine("Enter the last name of the philosopher: ");
                    philosopher.LastName = Console.ReadLine();

                    Console.WriteLine("Enter place od birth: ");
                    Console.WriteLine("CITY ONLY PLS");
                    philosopher.PlaceOfBirth = Console.ReadLine();

                    Console.WriteLine("Enter date of death: ");
                    Console.WriteLine("EX. 1999-10-21");
                    philosopher.DateOfDeath = DateOnly.Parse(Console.ReadLine());

                    Console.WriteLine("Enter date of death: ");
                    Console.WriteLine("EX. 1999-10-21");
                    philosopher.DateOfDeath = DateOnly.Parse(Console.ReadLine());

                    Console.WriteLine("Couse of death: ");
                    philosopher.CaouseOfDeath = Console.ReadLine();

                    Console.WriteLine("Place of death: ");
                    Console.WriteLine("CITY ONLY");
                    philosopher.PlaceOfDeath = Console.ReadLine();

                    Console.WriteLine("Life span: ");
                    philosopher.LifeSpan = Convert.ToInt32(Console.ReadLine());

                    context.SaveChanges();

                    Console.WriteLine("Changed the philospohers thingys!");

                }
            }
        }

        //public void DeletePhilosopfer()
        //{
        //    using var context = new PhilosophersContext();

        //    EducationService education = new EducationService();
        //    education.ShowAllPhilosphers();

        //    Console.WriteLine("Enter the id of the philosppher whos things youd like to delete: ");
        //    int ID = Convert.ToInt32(Console.ReadLine());

        //    var philosophers = context.Philosophers.ToList();

        //    foreach (var philosopher in philosophers)
        //    {

        //    }
        //}
        //public void AddBooks()
        //{
        //    using var context = new PhilosophersContext();
        //    Book book = new Book();

        //    Console.WriteLine("Title: ");
        //    Book.Title = Console.ReadLine();

        //    Console.WriteLine("Publication Year: ");
        //    Book.PublicationYear = Console.ReadLine();

        //    context.Philosophers.Add(Book);
        //    context.SaveChanges();

        //    Console.WriteLine("Added the Book!");
        //}

    }   

}
