using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingleResponce
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Reports reports = new Reports();
            reports.gettingReports();
            reports.printingReports();
            reports.MsWord();
            reports.BillingReports();
        }
    }
}
