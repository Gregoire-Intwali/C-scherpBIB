using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BibGregoire_Intwali
{
    internal class Magazine: ReadingRoomItem
    {
		private byte month;

		public byte Month
		{
			get { return month; }
			set 
			{
				if (value <= 12)
				{
					month = value;
				}
				else
				{
                    throw new LimitException("Het aantal maanden is maximaal 12");
				}
				
			}
		}
		private uint year;

        public Magazine(string title, string publisher,uint year,byte month) : base(title, publisher)
        {
			Year = year;
			Month = month;
        }

        public uint Year
		{
			get { return year; }
			set
			{
				if (value>2500)
				{
                    throw new LimitException("Het jaartal is maximaal 2500");
				}
				else
				{
					year = value;
				}
				
			}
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
                    string letter = titleParts[i].Substring(0, 1);
                    acronym += letter.ToUpper();
                }

				string yearPart = year.ToString();

				string monthPart = month.ToString("");

				date = monthPart + yearPart;

                return acronym + date;

            }
        }

        public override string Categorie => "Maandblad";
    }
}
