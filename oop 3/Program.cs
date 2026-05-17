using System;
namespace oop_3
{
    internal class Program
    {
        /*
         Part 01 : Theoretical Questions
Q1 : Identify Relationship Type
a) University has Departments. If university closed, departments no longer exist.

 Composition

b) Driver uses a Car. Driver does not own car.

 Association

c) Dog is an Animal.

    Inheritance

d) Team has Players. If team deleted, players still exist.

 Aggregation

e) Method receives Logger as parameter and uses it only inside method.

 Dependency

Q2
a)
protected field in parent class:

 Child class in different assembly can access it through inheritance.

 Outside code cannot access it through object instance.

b) protected internal vs private protected
protected internal:

Accessible from:

same assembly
OR derived classes in other assemblies
private protected:

Accessible only:

derived classes inside same assembly
c) sealed keyword
sealed class:

Cannot be inherited.

sealed method:

Stops overriding in child classes.

d) Can create object from sealed class?

 Yes
*/
        //  →   MyClass obj = new MyClass();

        //Only prevents inheritance, not object creation


        //part 2 
        #region part 2  
        class Ticket
        {
            private static int counter = 0;

            public int TicketId { get; }
            public string MovieName { get; set; }

            private decimal price;
            public decimal Price
            {
                get { return price; }
                set
                {
                    if (value > 0)
                        price = value;
                }
            }

            public decimal PriceAfterTax
            {
                get { return Price * 1.14m; }
            }

            public Ticket(string movieName, decimal price)
            {
                counter++;
                TicketId = counter;

                MovieName = movieName;
                Price = price;
            }

            public static int GetTotalTickets()
            {
                return counter;
            }

            public override string ToString()
            {
                return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP";
            }
        }

        class StandardTicket : Ticket
        {
            public string SeatNumber { get; set; }

            public StandardTicket(string movie, decimal price, string seat)
                : base(movie, price)
            {
                SeatNumber = seat;
            }

            public override string ToString()
            {
                return base.ToString() + $" | Seat: {SeatNumber}";
            }
        }

        class VIPTicket : Ticket
        {
            public bool LoungeAccess { get; set; }
            public decimal ServiceFee { get; set; } = 50;

            public VIPTicket(string movie, decimal price, bool lounge)
                : base(movie, price)
            {
                LoungeAccess = lounge;
            }

            public override string ToString()
            {
                return base.ToString() +
                $" | Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP";
            }
        }

        class IMAXTicket : Ticket
        {
            public bool Is3D { get; set; }

            public IMAXTicket(string movie, decimal price, bool is3D)
                : base(movie, is3D ? price + 30 : price)
            {
                Is3D = is3D;
            }

            public override string ToString()
            {
                return base.ToString() + $" | IMAX 3D: {(Is3D ? "Yes" : "No")}";
            }
        }

        sealed class Projector
        {
            public void Start()
            {
                Console.WriteLine("Projector started.");
            }

            public void Stop()
            {
                Console.WriteLine("Projector stopped.");
            }
        }

        class Cinema
        {
            public string CinemaName { get; set; }

            private Projector projector = new Projector();

            private Ticket[] tickets = new Ticket[20];

            public Cinema(string name)
            {
                CinemaName = name;
            }

            public void AddTicket(Ticket t)
            {
                for (int i = 0; i < tickets.Length; i++)
                {
                    if (tickets[i] == null)
                    {
                        tickets[i] = t;
                        return;
                    }
                }
            }

            public void PrintAllTickets()
            {
                foreach (Ticket t in tickets)
                {
                    if (t != null)
                        Console.WriteLine(t);
                }
            }

            public void OpenCinema()
            {
                Console.WriteLine("========== Cinema Opened ==========");
                projector.Start();
            }

            public void CloseCinema()
            {
                Console.WriteLine("\n========== Cinema Closed ==========");
                projector.Stop();
            }
        }

        static class BookingHelper
        {
            static int counter = 0;

            public static string GenerateBookingReference()
            {
                counter++;
                return "BK-" + counter;
            }

            public static decimal CalcGroupDiscount(int count, decimal price)
            {
                decimal total = count * price;

                if (count >= 5)
                    total *= 0.9m;

                return total;
            }
        }
        #endregion
        static void Main(string[] args)
        {
            
                Cinema c = new Cinema("VOX");

                c.OpenCinema();

                c.AddTicket(new StandardTicket("Inception", 120, "A-5"));
                c.AddTicket(new VIPTicket("Avengers", 200, true));
                c.AddTicket(new IMAXTicket("Dune", 180, false));

                Console.WriteLine("\n========== All Tickets ==========");
                c.PrintAllTickets();

                Console.WriteLine("\n========== Statistics ==========");
                Console.WriteLine("Total Tickets Created: " + Ticket.GetTotalTickets());

                Console.WriteLine("\nBooking Ref 1: " + BookingHelper.GenerateBookingReference());
                Console.WriteLine("Booking Ref 2: " + BookingHelper.GenerateBookingReference());

                Console.WriteLine("\nGroup Discount (5 x 100 EGP): " +
                BookingHelper.CalcGroupDiscount(5, 100) + " EGP (10% off)");

                c.CloseCinema();
            }
        }
    }
