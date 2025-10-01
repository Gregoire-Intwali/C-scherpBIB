using static BibGregoire_Intwali.Book;
using System.Runtime.Intrinsics.X86;
using static System.Reflection.Metadata.BlobBuilder;

namespace BibGregoire_Intwali
{
    internal class Program
    {
        
        static void Main(string[] args)
        {

            Library library = new Library();
            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("\x1b[3J"); //Ik heb dit van het internet gehaald want ik snapte niet waarom mijn console.clear niet clearde

                try 
                {
                    Console.Clear();   
                    
                    Console.WriteLine("Bibliotheek Menu");
                    Console.WriteLine("1. Boek toevoegen");
                    Console.WriteLine("2. Boek gegevens invullen");
                    Console.WriteLine("3. Boek zoeken (geef de titel en auteur)");
                    Console.WriteLine("4. Boek zoeken (geef de ISBN-code)");
                    Console.WriteLine("5. Alle boeken tonen op basis van uw leesniveau (AVI)");
                    Console.WriteLine("6. Alle boeken tonen van een auteur");
                    Console.WriteLine("7. Boek verwijderen (geef de ISBN-code)");
                    Console.WriteLine("8. Alle boeken tonen in de bibliotheek");
                    Console.WriteLine("9. CSV pad inlezen");
                    Console.WriteLine("10. Krant toevoegen");
                    Console.WriteLine("11. Maandblad toevoegen");
                    Console.WriteLine("12. Alle maandbladen tonen");
                    Console.WriteLine("13. Alle kranten tonen");
                    Console.WriteLine("14. Aanwinsten van de leeszaal vragen");
                    Console.WriteLine("15. Boek uitlenen");
                    Console.WriteLine("16. Boek terugbrengen");
                    Console.WriteLine("17. Afsluiten");
                    int choice = Convert.ToInt32(Console.ReadLine());                
                    switch (choice)
                    {
                        case 1:
                            Console.Clear(); 
                            
                            Console.Write("Geef de titel: ");
                            string title = Console.ReadLine();  
                            
                            Console.WriteLine();

                            Console.Write("Geef de auteur: ");
                            string author = Console.ReadLine();  
                            
                            Console.WriteLine();

                            Console.Write("Geef de ISBN-code (10 cijfers): ");
                            string isbn = Console.ReadLine();

                            Console.WriteLine();

                            Console.Write("Geef de genre: ");

                            Console.WriteLine();

                            Console.WriteLine("Kies tussen: ");
                            Console.WriteLine("Historisch | Selfhelp | Actie | Drama | Comedie | Romanntiek | Schoolboek");
                            Book.Genre genre = Enum.Parse<Book.Genre>(Console.ReadLine().ToLower());

                            Console.WriteLine();

                            Console.Write("Hoeveel pagina's is het boek: ");
                            int pages = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine();

                            Console.Write("Is dit een hardcover (ja of nee): ");
                            string answer = Console.ReadLine();

                            bool hardcover = true;

                            if (answer.ToLower() != "ja")
                            {
                                hardcover = false;
                            }

                            Console.WriteLine();

                            Console.Write("Wat is het AVI leesniveau: ");
                            int avi = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine();

                            Console.Write("Laat zeker een review achter: ");
                            string review = Console.ReadLine();

                            library.AddBook(new Book(isbn, genre, title, author, pages, hardcover, avi, review));

                            Console.WriteLine("Boek is toegevoegd!");

                            Console.WriteLine("\nDruk op een toets om verder te gaan...");
                            Console.ReadKey();

                            Console.Clear();
                            break;                       
                        case 2:
                            Console.Clear();

                            library.DisplayAll();

                            Console.WriteLine("Welke boek wil je aanvullen aan info?");

                            Console.WriteLine();

                            Console.Write("Titel: ");

                            title = Console.ReadLine().ToLower();

                            Console.WriteLine();

                            Console.Write("Auteur: ");
                            author = Console.ReadLine().ToLower();

                            Console.WriteLine("Vul nu de nieuwe gegevens aan");

                            Console.WriteLine();

                            bool updated = false;

                            for (int i = 0; i < library.Books.Count; i++)
                            {
                                Book book = library.Books[i];

                                if (book.Title.ToLower() == title && book.Author.ToLower() == author)
                                {
                                    Console.Write("Geef de ISBN-code (10 cijfers): ");
                                    isbn = Console.ReadLine();

                                    Console.WriteLine();

                                    Console.Write("Geef de genre: ");
                                    genre = Enum.Parse<Book.Genre>(Console.ReadLine().ToLower());
                                    Console.WriteLine("Kies tussen: Historisch | Selfhelp | Actie | Drama | Comedie | Romanntiek | Schoolboek");

                                    Console.WriteLine();

                                    Console.Write("Hoeveel pagina's is het boek: ");
                                    pages = Convert.ToInt32(Console.ReadLine());

                                    Console.WriteLine();

                                    Console.Write("Is dit een hardcover: ");
                                    answer = Console.ReadLine();
                                    hardcover = answer.ToLower() == "ja";

                                    Console.WriteLine();

                                    Console.Write("Wat is het AVI leesniveau: ");
                                    avi = Convert.ToInt32(Console.ReadLine());

                                    Console.WriteLine();

                                    Console.Write("Laat zeker een review achter: ");
                                    review = Console.ReadLine();

                                    library.Books.RemoveAt(i);
                                    library.AddBook(new Book(isbn, genre, title, author, pages, hardcover, avi, review));

                                    updated = true;
                                    break;
                                }
                            }

                            if (!updated)
                            {
                                throw new EmptyException("Die boek zit niet in de lijst.");
                            }

                            Console.WriteLine("\nBoek is bijgewerkt. Druk op een toets om verder te gaan...");
                            Console.ReadKey();
                            break;
                        case 3:
                            Console.Clear();  
                            
                            Console.WriteLine("Welke boek wil je vinden? (Geef de titel en de auteur)");

                            Console.WriteLine();

                            Console.Write("Titel: ");
                            title = Console.ReadLine().ToLower();

                            Console.WriteLine();

                            Console.Write("Auteur: ");
                            author = Console.ReadLine().ToLower();

                            Console.Clear();

                            library.FindBookAutorTitle(title, author);

                            Console.WriteLine("\nDruk op een toets om verder te gaan...");
                            Console.ReadKey();
                            break;
                        case 4:
                            Console.Clear();       
                            
                            Console.WriteLine("Welke boek wil je vinden? (Geef de ISBN)");
                            isbn = Console.ReadLine();

                            Console.WriteLine();

                            library.FindBookISBN(isbn);

                            Console.WriteLine("\nDruk op een toets om verder te gaan...");
                            Console.ReadKey();
                            break;
                        case 5:
                            Console.Clear();          
                            
                            Console.WriteLine("Welke AVI niveau wil je vandaag terug vinden?");
                            avi = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine();

                            library.LevelBasedSearch(avi);

                            Console.WriteLine("\nDruk op een toets om verder te gaan...");
                            Console.ReadKey();
                            break;
                        case 6:
                            Console.Clear();       
                            
                            Console.WriteLine("Van wie wil je zijn/haar boeken krijgen? (Geef de naam van de auteur)");
                            author = Console.ReadLine().ToLower();

                            Console.WriteLine();

                            library.AuthorBookList(author);

                            Console.WriteLine("\nDruk op een toets om verder te gaan...");
                            Console.ReadKey();
                            break;
                        case 7:
                            Console.Clear();

                            library.DisplayAll();

                            Console.WriteLine("Welke boek wil je verwijderen uit de bibliotheek? (isbn)");
                            isbn = Console.ReadLine();
                            library.DeleteBook(isbn);

                            Console.WriteLine("\nDruk op een toets om verder te gaan...");
                            Console.ReadKey();

                            Console.Clear();
                            break;
                        case 8:
                            Console.Clear();

                            library.DisplayAll(); 
                            
                            Console.WriteLine("\nDruk op een toets om verder te gaan...");
                            Console.ReadKey();

                            Console.Clear();
                            break;
                        case 9:
                            Console.Clear();

                            Console.Write("Geef het CSV pad: ");
                            library.AddCSVBook(Console.ReadLine());

                            Console.WriteLine("\nDruk op een toets om verder te gaan...");
                            Console.ReadKey();
                            break;
                        case 10:
                            library.AddNewspaper();

                            Console.WriteLine("\nDruk op een toets om verder te gaan...");
                            Console.ReadKey();
                            break;
                        case 11:
                            library.AddMagazine();

                            Console.WriteLine("\nDruk op een toets om verder te gaan...");
                            Console.ReadKey();
                            break;
                        case 12:
                            library.ShowAllMagazine();

                            Console.WriteLine("\nDruk op een toets om verder te gaan...");
                            Console.ReadKey();
                            break;
                        case 13:
                            library.ShowAllNewspapers();

                            Console.WriteLine("\nDruk op een toets om verder te gaan...");
                            Console.ReadKey();
                            break;
                        case 14:
                            library.AcquisitionsReadingRoomToday();

                            Console.WriteLine("\nDruk op een toets om verder te gaan...");
                            Console.ReadKey();
                            break;
                        case 15:
                            Console.Clear();

                            library.DisplayAll();

                            library.BorrowBook();

                            Console.WriteLine("\nDruk op een toets om verder te gaan...");
                            Console.ReadKey();
                            break;
                        case 16:
                            Console.Clear();      
                            
                            library.ReturnBook();

                            Console.WriteLine("\nDruk op een toets om verder te gaan...");
                            Console.ReadKey();
                            break;
                        case 17:
                            Console.Clear();

                            Console.WriteLine("Bedankt om de bibliotheek te gebruiken. Tot ziens!");
                            running = false;
                            break;
                        default:
                            break;

                    }
                }
                catch(Exception e)
                {
                    Console.Clear();

                    Console.WriteLine(e.Message);
                    Console.WriteLine("Probeer opnieuw");
                    Console.WriteLine("\nDruk op een toets om verder te gaan...");
                    Console.ReadKey();
                }
            }   
                
               
        }
       
        
    }
}
