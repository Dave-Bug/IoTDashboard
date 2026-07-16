using Microsoft.AspNetCore.Mvc;
using System.Net.NetworkInformation;

namespace IoT_Engineering_Dashboard.Controllers.PCpinger
{
    public class PCpingerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public class PingResult
        {
            public string Ip { get; set; }
            public string Status { get; set; }
            public string Latency { get; set; }
            public string Ttl { get; set; }
            public string PacketLoss { get; set; }
            public string LastChecked { get; set; }
        }
        [HttpPost]
        public async Task<IActionResult> PingDevices([FromBody] List<string> ips)
        {
            var tasks = ips.Select(async (string ip) =>
            {
                try
                {
                    using Ping ping = new Ping();
                    PingReply reply = await ping.SendPingAsync(ip, 500);

                    if (reply.Status == IPStatus.Success)
                    {
                        return new PingResult
                        {
                            Ip = ip,
                            Status = "online",
                            Latency = reply.RoundtripTime + " ms",
                            Ttl = (reply.Options?.Ttl ?? 0).ToString(),
                            PacketLoss = "0%",
                            LastChecked = DateTime.Now.ToString("HH:mm:ss")
                        };
                    }

                    return new PingResult
                    {
                        Ip = ip,
                        Status = "offline",
                        Latency = "-",
                        Ttl = "-",
                        PacketLoss = "100%",
                        LastChecked = DateTime.Now.ToString("HH:mm:ss")
                    };
                }
                catch
                {
                    return new PingResult
                    {
                        Ip = ip,
                        Status = "offline",
                        Latency = "-",
                        Ttl = "-",
                        PacketLoss = "100%",
                        LastChecked = DateTime.Now.ToString("HH:mm:ss")
                    };
                }
            });

            var results = await Task.WhenAll(tasks);

            return Json(results);
        }
    }
}