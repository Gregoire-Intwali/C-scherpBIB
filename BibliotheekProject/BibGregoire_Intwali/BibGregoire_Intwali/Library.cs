namespace BibGregoire_Intwali
{
    internal class Library
    {
        public string Name;

        public List<Book> Books = new List<Book>();

        private Dictionary<DateTime, ReadingRoomItem> allReadingRoom = new Dictionary<DateTime, ReadingRoomItem>();  
        
        public Dictionary<DateTime, ReadingRoomItem> AllReadingRoom
        {
            get { return allReadingRoom; }
        }
      
        public void AddBook(Book book)
        {
            if (Books.Any(b => b.ISBN == book.ISBN))
            {
                throw new ArgumentException("Boek met deze ISBN bestaat al.");
            }
            else
            {
                Books.Add(book);
            }
                
        }
        public void DeleteBook(string isbn)
        {
           
            foreach (Book book in Books)
            {
                if (isbn == book.ISBN)
                {
                    Books.Remove(book);
                    Console.WriteLine("Boek verwijdert");
                    return;
                }
            }
            throw new WrongInputException("ISBN klopt niet");
        }
        public void FindBookAutorTitle(string title, string autor)
        {
            
            foreach (Book book in Books)
            {
                if ((book.Title).ToLower() == title && (book.Author).ToLower() == autor)
                {
                    book.BookInfo();
                    return;
                }
               
            }
            
            throw new WrongInputException("Vul een auteur of titel in die gekend is"); 
        }
        public void FindBookISBN(string isbn)
        {
            
            foreach (Book book in Books)
            {
                if (isbn == book.ISBN)
                {
                    book.BookInfo();
                    return;
                }
            }
            throw new WrongInputException("Uw ISBN code klopt niet");
        }
        public void AuthorBookList(string author)
        {
            
            foreach (Book book in Books)
            {
                if ((book.Author).ToLower() == author)
                {
                    book.BookInfo();
                    return;
                }                                                                  
            }
            throw new WrongInputException("We hebben geen boeken van deze auteur");
        }
        public void LevelBasedSearch(int avi)
        {
            bool found = false;

            foreach (Book book in Books)
            {
                if (book.AVI == avi)
                {
                    book.BookInfo();
                    found = true;
                }
            }

            if (!found)
            {
                throw new WrongInputException("We hebben geen boeken op dit leesniveau.");
            }
        }

        public void AddCSVBook(string fileLocation)
        {
            
            if (!File.Exists(fileLocation))
            {
                throw new EmptyException("Deze file zit niet in je bestanden :/");
            }
            else
            {
                string[] lines = File.ReadAllLines(fileLocation);
                foreach (string line in lines.Skip(1)) 
                {
                    string[] section = line.Split(",");

                    Book book = new Book(
                        section[0].Trim(),
                        Enum.Parse<Book.Genre>(section[1]),
                        section[2].Trim(),
                        section[3].Trim(),
                        Convert.ToInt32(section[4]),
                        section[5].Trim().ToLower() == "ja",
                        Convert.ToInt32(section[6]),
                        section[7].Trim()
                    );

                    AddBook(book);
                }
                Console.WriteLine("CSV ingelezen");
            }
        }

        public void DisplayAll()
        {
            Console.Clear();
            if (Books.Count == 0)
            {
                throw new EmptyException("De bibliotheek bevat momenteel geen boeken.");
                
            }
            
            foreach (Book book in Books)
            {
                book.BookInfo();
                Console.WriteLine();
            }
           
        }
      
      
        public void AddNewspaper()
        {
            Console.Clear();

            Console.WriteLine("Wat is de naam van de krant?");
            string paper = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(paper))
            {
                throw new EmptyException("De krantnaam moet ingevuld worden!");
                paper = Console.ReadLine();
            }

            Console.WriteLine("Wat is de datum van de krant? (dd/MM/yyyy)");
            string date = Console.ReadLine(); 
            
            Console.WriteLine("Wat is de uitgeverij van de krant?");          
            string publisher = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(publisher))
            {
                throw new EmptyException("Je moet een uitgeverij geven!");
                publisher = Console.ReadLine();
            }

            string[] dateSplit = date.Split("/");
            int day = Convert.ToInt32(dateSplit[0]);
            int month = Convert.ToInt32(dateSplit[1]);
            int year = Convert.ToInt32(dateSplit[2]);

            NewsPaper news = new NewsPaper(paper,publisher,new DateTime(year,month,day));
            allReadingRoom.Add(DateTime.Now,news);

            Console.Clear();

            Console.WriteLine($"{paper} is toegevoegd.");
        }
        public void AddMagazine()
        {
            Console.Clear();

            Console.WriteLine("Wat is de naam van het maandblad?");
            string title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
            {
                throw new EmptyException("De naam van het maandblad moet ingevuld worden!");
                title = Console.ReadLine();
            }

            Console.WriteLine("Wat is de maand van het maandblad? (in getal MM)");
            byte month = Convert.ToByte(Console.ReadLine());

            Console.WriteLine("Wat is het jaar van het maandblad?");
            uint year = Convert.ToUInt32(Console.ReadLine());

            Console.WriteLine("Wat is de uitgeverij van het maandblad?");
            string publish = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(publish))
            {
                throw new EmptyException("Je moet een uitgeverij geven!");
                publish = Console.ReadLine();
            }

            Magazine magazine = new Magazine(title, publish, year, month);
            AllReadingRoom.Add(DateTime.Now, magazine);

            Console.Clear();

            Console.WriteLine($"{title} is toegevoegd.");
        }
        public void ShowAllMagazine()
        {
            Console.Clear();

            List<Magazine> magazines = new();
            foreach (KeyValuePair<DateTime, ReadingRoomItem> keyvalue in
                AllReadingRoom) 
            {
                if (keyvalue.Value.GetType() == typeof(Magazine))
                {
                    magazines.Add((Magazine)keyvalue.Value);
                }
            }

            Console.WriteLine("Alle maandbladen uit de leeszaal:");
            foreach (var magazine in magazines)
            {
                Console.WriteLine($"{magazine.Title} van {magazine.Month}/{magazine.Year} van uitgeverij {magazine.Publisher}");
            }
        }
        public void ShowAllNewspapers()
        {
            Console.Clear();

            List<NewsPaper> newsPapers = new();
            foreach (KeyValuePair<DateTime, ReadingRoomItem> keyvalue in
               AllReadingRoom)
            {
                if (keyvalue.Value.GetType() == typeof(NewsPaper))
                {
                    newsPapers.Add((NewsPaper)keyvalue.Value);
                }
            }

            Console.WriteLine("De kranten in de leeszaal:");
            foreach (NewsPaper newsPaper in newsPapers)
            {
                Console.WriteLine($"{newsPaper.Title} van {newsPaper.Date.ToString("dd/MM/yyyy")} van uitgeverij {newsPaper.Publisher}");
            }
        }
        public void AcquisitionsReadingRoomToday()
        {
            Console.Clear();

            Console.WriteLine($"Aanwinsten in de leeszaal van {DateTime.Today.ToString("dd/MM/yyyy")}");

            foreach (var readings in AllReadingRoom)
            {
                Console.WriteLine($"{readings.Value.Title} met id {readings.Value.Identification}");
            }
        }
        public void BorrowBook()
        {
            
            Console.WriteLine("Welke boek wil je lenen?");
            string title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
            {
                throw new WrongInputException("Je moet een boektitel invullen");
            }

            Book borrowedBook = null;
            
            foreach (Book book in Books)
            {
                if (book.Title.ToLower() == title.ToLower())
                {
                    borrowedBook = book;
                    break;
                }
            }

            if (borrowedBook == null)
            {
                throw new Exception("Geen boek gevonden met die titel.");
            }

            borrowedBook.Borrow();
            
        }
        public void ReturnBook()
        {
            
            Console.WriteLine("Welke boek wil je terug brengen?");
            string title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
            {
                throw new WrongInputException("Je moet een titel geven.");
            }

            Book borrowedBook = null;

            foreach (Book book in Books)
            {
                if (book.Title.ToLower() == title.ToLower())
                {
                    borrowedBook = book;
                    break;
                }
            }

            if (borrowedBook == null)
            {
                Console.Clear();
                throw new Exception("Geen boek gevonden met die titel.");
            }

            Console.Clear();

            borrowedBook.Return();
        }
    }
}
