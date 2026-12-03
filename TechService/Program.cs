using System.Runtime.InteropServices.Marshalling;
using System.Text;
using TechService.Data;
using TechService.Data.Models;

namespace TechService
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            var ctx = new TechServiceDbContext();
            GetAllCustomersAndDevices(ctx);
        }

        public static void GetAllCustomersAndDevices(TechServiceDbContext ctx)
        {
            var customerResult = ctx.Customers
                .Select(c => new { c.Id, c.Name, c.Devices})
                .ToList();
            
            int i = 0;
            foreach (var c in customerResult)
            {
                var devices = ctx.Devices
                    .Where(d => d.CustomerId == customerResult[i].Id)
                    .Select(d => d.Model).ToList();
                Console.WriteLine($"Id: {c.Id} ; Name: {c.Name} ; Device: {devices[0]}");
                i++;
            }
        }

        public static void GetAllUnfinishedRepairOrders(TechServiceDbContext ctx)
        {
            var repairOrderResult = ctx.RepairOrders
                .Where(r => r.IsCompleted == false)
                .Select(r => new { r.Id, r.ReportedProblem, r.DeviceId, r.Device.Model })
                .ToList();

            int i = 0;
            foreach (var r in repairOrderResult)
            {
                var devices = ctx.Devices
                    .Where(d => d.Id == repairOrderResult[i].DeviceId)
                    .Select(d => new { d.CustomerId, d.Customer.Name })
                    .ToList();

                Console.WriteLine($"Id: {r.Id} ; Reported Problem: {r.ReportedProblem} ; Device: {devices[0]}");
                i++;
            }
        }
    }
}
