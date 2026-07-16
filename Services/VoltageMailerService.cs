using System.Data;
using Microsoft.Data.SqlClient;
using System.Text;

namespace IoT_Engineering_Dashboard.Services;

public sealed class VoltageMailerService : BackgroundService
{
    private readonly IConfiguration _cfg;
    private readonly ILogger<VoltageMailerService> _log;
    
    // 1. CHANGED INTERVAL TO 3 SECONDS
    private readonly TimeSpan _checkInterval = TimeSpan.FromSeconds(3);

    public VoltageMailerService(IConfiguration cfg, ILogger<VoltageMailerService> log)
    {
        _cfg = cfg;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        _log.LogInformation("Voltage Mailer Service started (3s interval). Initializing building master list...");
        
        List<Building> buildings;
        try
        {
            buildings = GetBuildings();
        }
        catch (Exception ex)
        {
            _log.LogCritical(ex, "Failed to initialize master building list from database.");
            return;
        }

        while (!ct.IsCancellationRequested)
        {
            try
            {
                foreach (var br in buildings)
                {
                    var latest = GetLatestReading(br.PQTableName);
                    if (latest == null) continue;

                    var (low, high) = br.VoltageClass switch
                    {
                        "HV" => (360.0, 440.0),
                        "MV" => (198.0, 242.0),
                        _    => (180.0, 220.0)
                    };

                    bool bad = latest.A < low || latest.A > high ||
                               latest.B < low || latest.B > high ||
                               latest.C < low || latest.C > high;

                    // 2. CHANGED TRACKING KEY TO INCLUDE SECONDS (ss) FOR 3-SECOND SPEED
                    string badKey = $"{br.Id}_{latest.Time:yyyyMMddHHmmss}";

                    if (bad)
                    {
                        // Only process if this is a brand new reading entry in the database
                        if (badKey != br.LastBadKey)
                        {
                            br.LastBadKey = badKey;
                            br.BadReadingCount++;
                            
                            _log.LogInformation("Building {Building} phase out of range. Consecutive count: {Count}/3", br.Name, br.BadReadingCount);

                            // Trigger email ONLY when hitting exactly 3 consecutive bad entries
                            if (br.BadReadingCount == 3)
                            {
                                QueueAlertEmail(latest, br, low, high);
                            }
                        }
                    }
                    else
                    {
                        // Reset the consecutive streak completely if a reading comes back healthy
                        if (br.BadReadingCount > 0)
                        {
                            _log.LogInformation("Building {Building} voltage recovered to normal range. Resetting counter.", br.Name);
                        }
                        br.LastBadKey = null!;
                        br.BadReadingCount = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "An error occurred during the voltage data tracking processing loop.");
            }

            await Task.Delay(_checkInterval, ct);
        }
    }

    /* -------------------- DTOs -------------------- */
    private record Reading(double A, double B, double C, DateTime Time);
    
    private sealed class Building
    {
        public int Id { get; init; }
        public string Name { get; init; } = null!;
        public string PQTableName { get; init; } = null!;
        public string EmailTo { get; init; } = null!;
        public string EmailCC { get; init; } = null!;
        public string VoltageClass { get; init; } = null!;
        public string LastBadKey { get; set; } = null!;
        public int BadReadingCount { get; set; } 

        public Building(int id, string name, string pqTableName, string emailTo, string emailCC, string voltageClass)
        {
            Id = id;
            Name = name;
            PQTableName = pqTableName;
            EmailTo = emailTo;
            EmailCC = emailCC;
            VoltageClass = voltageClass;
            BadReadingCount = 0; 
        }
    }

    /* -------------------- DATA ACCESS -------------------- */
    private List<Building> GetBuildings()
    {
        using var con = new SqlConnection(_cfg.GetConnectionString("ExpMSConnection"));
        con.Open();
        using var cmd = new SqlCommand(
            "SELECT fldId, fldName, fldPQTableName, fldEmailTo, fldEmailCC, fldVoltageClass FROM tblBuilding", con);
        using var rd = cmd.ExecuteReader();
        var list = new List<Building>();
        while (rd.Read())
        {
            list.Add(new Building(
                rd.GetInt32(0),
                rd.GetString(1),
                rd.GetString(2),
                rd.GetString(3),
                rd.IsDBNull(4) ? null! : rd.GetString(4),
                rd.IsDBNull(5) ? "Dynamic LV" : rd.GetString(5)));
        }
        return list;
    }

    private Reading? GetLatestReading(string tableName)
    {
        using var con = new SqlConnection(_cfg.GetConnectionString("PowerMonitoringConnection"));
        con.Open();
        using var cmd = new SqlCommand(
            $"SELECT TOP 1 fldVoltageA, fldVoltageB, fldVoltageC, fldDateRegistered " +
            $"FROM [{tableName}] ORDER BY fldDateRegistered DESC", con);
            
        using var rd = cmd.ExecuteReader();
        if (!rd.Read()) return null;
        return new Reading(rd.GetDouble(0), rd.GetDouble(1), rd.GetDouble(2), rd.GetDateTime(3));
    }

    /* -------------------- MAIL -------------------- */
    private void QueueAlertEmail(Reading r, Building br, double low, double high)
    {
        string small = $@"
            <p style='margin:0;'><strong>Alarm Notification</strong></p>
            <p style='margin:0;'><strong>Building:</strong> {br.Name}</p>
            <p style='margin:0;'><strong>Status:</strong> Outside Voltage Allowed Range (3 Consecutive Readings)</p>
            <p style='margin:0;'><strong>Threshold:</strong> {low}V - {high}V</p>
            <p style='margin:0;'><strong>Timestamp:</strong> {r.Time:F}</p>
            <p style='margin:0;'><strong>Current Voltage:</strong></p>
            <br>";

        string medium = new StringBuilder()
            .Append("<table style='border-collapse: collapse; width: 100%; text-align: center;'>")
            .Append("<tr><th style='border:1px solid #000;'>Phase</th><th style='border:1px solid #000;'>Voltage (V)</th></tr>")
            .Append($"<tr><td style='border:1px solid #000;'>A</td><td style='border:1px solid #000;'>{r.A:F1}</td></tr>")
            .Append($"<tr><td style='border:1px solid #000;'>B</td><td style='border:1px solid #000;'>{r.B:F1}</td></tr>")
            .Append($"<tr><td style='border:1px solid #000;'>C</td><td style='border:1px solid #000;'>{r.C:F1}</td></tr>")
            .Append("</table>")
            .ToString();

        string large = @"
            <p><strong>Action Required:</strong> Immediate inspection is necessary. This alert was sent because the threshold was breached for 3 consecutive readings.</p>
            <p><i>Automated message from <strong>IoT Power Monitoring</strong>. Do not reply.</i></p>";

        string htmlBody = $"<html><body>{small}{medium}{large}</body></html>";
        string subject = $"[{br.Name}] CRITICAL: 3 Consecutive Voltage Violations";
        string process = $"Voltage Limit Alert – {br.Name}";

        using (var conMail = new SqlConnection(_cfg.GetConnectionString("ExpMSConnection")))
        {
            conMail.Open();
            const string sqlMailer = @"INSERT INTO tblMailer
            ([status],[dept],[sect],[process],[emailto],[emailcc],[emailsubject],[emailbody],[datetime])
            VALUES
            (@status,@dept,@sect,@process,@emailto,@emailcc,@emailsubject,@emailbody,@datetime)";
            using var cmd = new SqlCommand(sqlMailer, conMail);
            cmd.Parameters.AddWithValue("@status", "Pending");
            cmd.Parameters.AddWithValue("@dept", "PE");
            cmd.Parameters.AddWithValue("@sect", "PI");
            cmd.Parameters.AddWithValue("@process", process);
            cmd.Parameters.AddWithValue("@emailto", br.EmailTo);
            cmd.Parameters.AddWithValue("@emailcc", br.EmailCC ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@emailsubject", subject);
            cmd.Parameters.AddWithValue("@emailbody", htmlBody);
            cmd.Parameters.AddWithValue("@datetime", DateTime.Now);
            cmd.ExecuteNonQuery();
        }

        using (var conHead = new SqlConnection(_cfg.GetConnectionString("PowerMonitoringConnection")))
        {
            conHead.Open();
            const string sqlHeader = @"INSERT INTO tblAlertHeader ([fldTitle],[fldSubject],[fldTimestamp])
                                       VALUES (@title, @subject, @timestamp)";
            using var cmd = new SqlCommand(sqlHeader, conHead);
            cmd.Parameters.AddWithValue("@title", process);
            cmd.Parameters.AddWithValue("@subject", subject);
            cmd.Parameters.AddWithValue("@timestamp", DateTime.Now);
            cmd.ExecuteNonQuery();
        }

        _log.LogWarning("CRITICAL: 3 consecutive failures reached. Voltage alert mail queued for {Building} at {Time}", br.Name, r.Time);
    }
}