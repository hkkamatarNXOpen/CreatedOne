using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NXOpen;

namespace ClassLibrary3
{
    public class Class1
    {
        public static void Main(string[] args)
        {
            NXOpen.Session theSession = NXOpen.Session.GetSession();
            NXOpen.Part workPart = theSession.Parts.Work;
            NXOpen.ListingWindow listingWindow = theSession.ListingWindow;
            listingWindow.Open();

            listingWindow.WriteLine("Hello, Madhushree I Love You!");
        }
        public static int GetUnloadOption() 
        {
            return (int)Session.LibraryUnloadOption.Immediately;
        }
    }
}
