using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TestSpotComWS
{
    class Program
    {
        static void Main(string[] args)
        {
            ServiceReference1.Service1SoapClient service = new TestSpotComWS.ServiceReference1.Service1SoapClient();
//            service.Endpoint.Address = new System.ServiceModel.EndpointAddress(args[0]);
//            service.Upload("johan", 57, 12, new byte[] { 1, 2, 3, 4, 5 }, "ALL");
            var ret = service.GetPhotos(5, 12, 10000000000, 10);
            foreach (string line in ret)
            {
                Console.WriteLine(line);
            }
        }
    }
}
