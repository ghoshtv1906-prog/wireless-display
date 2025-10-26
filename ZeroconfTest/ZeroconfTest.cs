using System;
using System.Threading.Tasks;
using Zeroconf;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("🔍 Scanning for Google Cast devices...");
        try
        {
            var responses = await ZeroconfResolver.ResolveAsync("_googlecast._tcp.local.");
            if (responses.Count == 0)
            {
                Console.WriteLine("❌ কোনো Cast ডিভাইস পাওয়া যায়নি। নিশ্চিত হও, একই সাবনেটে আছো এবং UDP 5353 ব্লক করা নেই।");
                return;
            }

            foreach (var resp in responses)
            {
                Console.WriteLine($"Found: {resp.DisplayName} @ {resp.IPAddress}");
                foreach (var svc in resp.Services)
                {
                    Console.WriteLine($"  Service: {svc.Key} -> {svc.Value?.ToString()}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during Zeroconf discovery: " + ex.Message);
        }
    }
}
