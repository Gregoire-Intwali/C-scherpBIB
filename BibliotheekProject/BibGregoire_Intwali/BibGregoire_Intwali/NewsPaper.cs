using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibGregoire_Intwali
{
    internal class NewsPaper : ReadingRoomItem
    {
        private DateTime date;

        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }

        public NewsPaper(string title, string publisher, DateTime date) : base(title, publisher)
        {
            Date = date;
        }

        public override string Identification
        {
            get
            {

                string[] titleParts = Title.Split(" ");
                string acronym = "";
                string date = "";

                for (int i = 0; i < titleParts.Length; i++)
                {
                    string letter = titleParts[i].Substring(0,1);
                    acronym += letter.ToUpper();
                }

                string datePart = Date.ToString("ddMMyyyy");

                return acronym + datePart;

            }
        }


        public override string Categorie => "NewsPaper";
        
    }
}
