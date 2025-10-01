using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibGregoire_Intwali
{
    internal class Book: ILendable
    {
        private byte seniority;

        public byte Seniority
        {
            get { return seniority; }
            set 
            { seniority = value; }
        }
        private string isbn;

        public string ISBN
        {
            get { return isbn; }
            set 
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 10)
                {
                    throw new WrongInputException($"ISBN moet minstens 10 karakters bevatten. Je gaf er {value?.Length ?? 0}.");
                    
                }
                isbn = value; 
            }
        }
        public enum Genre {historisch,selfhelp,actie,drama,comedie,romantiek,schoolboek};
        public Genre BookGenre { get; set; }
        private string title;
        public string Title
        {
            get { return title; }
            set 
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new EmptyException("Je boek heeft een titel nodig!");
                    
                }
                else
                {
                    title = value;

                }
            }
        }
        private string author;
        public string Author
        {
            get { return author; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new EmptyException("Auteur mag niet leeg zijn.");
                    
                }
                author = value;
            }
        }
        private int pages;
        public int Pages
        {
            get { return pages; }
            set 
            {
                if (value <= 0)
                {
                    throw new WrongInputException("Aantal pagina's moet positief zijn.");
                    
                }
                pages = value;
            }
        }     
        private bool hardcover;
        public bool Hardcover
        {
            get { return hardcover; }
            set { hardcover = value; }
        }

        
        private int avi;
        public int AVI
        {
            get { return avi; }
            set 
            {
                if (value<0)
                {
                    throw new WrongInputException("Je AVI moet een positief getal zijn");
                    
                }
                avi = value;
            }
        }    
        private string review;
        public string Review
        {
            get { return review; }
            set { review = value; }
        }
        private bool isavailable;
        public bool IsAvailable 
        {
            get { return isavailable; }
            set
            {
                isavailable = value;
            }
        }
        private DateTime borrowingdate;
        public DateTime BorrowingDate
        {
            get { return borrowingdate; }
            set 
            {
                borrowingdate = DateTime.Today;
                value = borrowingdate; 
            }
        }
        private int borrowdays;
        public int BorrowDays 
        {
            get { return borrowdays; }
            set
            {
                if (BookGenre == Genre.schoolboek)
                {
                    borrowdays = 10;
                    value = borrowdays;
                }
                else
                {
                    borrowdays = 20;
                    value = borrowdays;
                }
            }
         }

        public Book(string isbn, Genre genre, string title, string author, int pages, bool hardcover, int avi, string review)
        {
           ISBN = isbn;
           Title = title;
           BookGenre =  genre;
           Author = author;
           Pages = pages;
           Hardcover = hardcover;
           AVI = avi;
           Review = review;
           isavailable = true;
        }
        public void BookInfo()
        {
            Console.WriteLine("Dit is je boek: ");
            Console.WriteLine($"Titel: {Title}");
            Console.WriteLine($"Auter: {Author}");
            Console.WriteLine($"Aantal pagina's: {Pages}");

            if (Hardcover)
            {
                Console.WriteLine($"Hardcovered versie");
            }
            else
            {
                Console.WriteLine($"Hardcover is niet beschikbaar");
            }

            Console.WriteLine($"Genre: {BookGenre}");
            Console.WriteLine($"Review: {Review}");
            Console.WriteLine($"AVI: {AVI}");
            Console.WriteLine($"ISBN: {ISBN}");
        }

        public void Borrow()
        {
            if (IsAvailable)
            {
                IsAvailable = false;

                BorrowingDate = DateTime.Today;

                if (BookGenre == Genre.schoolboek)
                {
                    BorrowDays = 10;
                }
                else
                {
                    BorrowDays = 20;
                }

                Console.WriteLine();

                Console.WriteLine($"{Title} is succesvol uitgeleend.");
                Console.WriteLine($"Breng hem terug op {BorrowingDate.AddDays(BorrowDays).ToString("dd/MM/yyyy")}.");
            }
            else
            {
                Console.Clear();
                throw new EmptyException("Deze boek is niet meer beschikbaar.");
            }
        }

        public void Return()
        {
            if (IsAvailable == false)
            {
                IsAvailable = true;

                if (BookGenre == Genre.schoolboek)
                {
                    if (BorrowDays > 10)
                    {
                        Console.WriteLine($"Je hebt de schoolboek {Title} met {BorrowDays - 10} dagen te laat binnen gebracht, foei foei!");
                    }
                    else
                    {
                        Console.WriteLine($"Goed optijd! {Title} is nu terug in het systeem");
                    }
                }

                else
                {
                    if (BorrowDays > 20)
                    {
                        Console.WriteLine($"Je hebt de boek {Title} met {BorrowDays - 20} dagen te laat binnen gebracht, foei foei!");
                    }
                    else
                    {
                        Console.WriteLine($"Goed optijd! {Title} is nu terug in het systeem");
                    }
                }
            }
            else
            {
                throw new WrongInputException("Je hebt die boek niet bij ons uitgeleend.");
            }
        }
    }
}
