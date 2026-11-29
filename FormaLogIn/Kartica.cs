using System;
using System.Collections.Generic;
using System.Text;

namespace LogIn
{
    public class Kartica
    {
       
         public string Tekst { get; set; }
         public string Tip { get; set; }     
          public int Vrednost { get; set; }

         public Kartica(string tekst, string tip, int vrednost)
            {
                Tekst = tekst;
                Tip = tip;
                Vrednost = vrednost;
          }
       
    }
}
