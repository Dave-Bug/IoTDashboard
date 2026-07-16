using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using IoT_Engineering_Dashboard.Models.Circuit;
using IoT_Engineering_Dashboard.Models.Harness;
using IoT_Engineering_Dashboard.Models.Molding;
using IoT_Engineering_Dashboard.Models.OilProof;
using IoT_Engineering_Dashboard.Models.PowerMonitoring;
using IoT_Engineering_Dashboard.Models.PowerMonitoring.PQAnalysisPU;
using IoT_Engineering_Dashboard.Models.PowerMonitoring.VoltageSummary;
using IoT_Engineering_Dashboard.Models.Press;
using IoT_Engineering_Dashboard.Models.Temperature;
using IoT_Engineering_Dashboard.Models.Temperature;
using Microsoft.EntityFrameworkCore;

namespace IoT_Engineering_Dashboard.Data
{
    //public class DbContextParameters : DbContext
    //{
    //    public DbContextParameters(DbContextOptions options) : base(options)
    //    {
    //    }

    //    public DbSet<MachineMonitoring> RPI_OilProofMonitoring { get; set; }
    //    public DbSet<ControlLimit> RPI_ControlLimit { get; set; }

    //}

    // Oil Proof DB Connection
    public class DbContextParameters : DbContext
    {
        public DbContextParameters(DbContextOptions<DbContextParameters> options) : base(options)
        {
        }

        public DbSet<MachineMonitoring> RPI_OilProofMonitoring { get; set; }
        public DbSet<ControlLimit> RPI_ControlLimit { get; set; }

    }

    // EMS DB Connection
    public class EMSDbContextParameters : DbContext
    {
        public EMSDbContextParameters(DbContextOptions<EMSDbContextParameters> options) : base(options)
        {
        }

        public DbSet<MachineList> EMS_MachineMasterlist { get; set; }

        public DbSet<MachineList> MachineList { get; set; }

    }

    // Press DB Connection
    public class PressDbContextParameters : DbContext
    {
        public PressDbContextParameters(DbContextOptions<PressDbContextParameters> options) : base(options)
        {
        }
        public DbSet<PressErrorLog> tbl_ErrorLog { get; set; }

    }

    // Molding DB Connection
    public class MoldingDbContextParameters : DbContext
    {
        public MoldingDbContextParameters(DbContextOptions<MoldingDbContextParameters> options) : base(options)
        {
        }

        public DbSet<NissieMolding> IoT_Nissei { get; set; }
        public DbSet<Tempzones> TempZones { get; set; }
        public DbSet<CodeStorage> CodeStorage { get; set; }

    }

    // Circuit DB Connection
    public class CircuitDbContextParameters : DbContext
    {
        public CircuitDbContextParameters(DbContextOptions<CircuitDbContextParameters> options) : base(options)
        {
        }
        public DbSet<CircuitErrorLog> IoT_ErrorLogs { get; set; }
        public DbSet<CircuitCurrentRunning> IoT_CurrentRunningProgram { get; set; }
    }

    // Power Monitoring DB Connection
    public class PowerMonitoringDbContextParameters : DbContext
    {

        public PowerMonitoringDbContextParameters(DbContextOptions<PowerMonitoringDbContextParameters> options) : base(options)
        {

        }

        // dinagdag
        public DbSet<PQAnalysis> PQ_ANALYSIS { get; set; }
        public DbSet<PQAnalysisU> PQ_ANALYSIS_U { get; set; }
        public DbSet<PQAnalysisB1> PQ_ANALYSIS_B1 { get; set; }
        public DbSet<PQAnalysisB2> PQ_ANALYSIS_B2 { get; set; }
        public DbSet<PQAnalysisB3> PQ_ANALYSIS_B3 { get; set; }
        public DbSet<PQAnalysisB3E> PQ_ANALYSIS_B3E { get; set; }
        public DbSet<PQAnalysisTC> PQ_ANALYSIS_TC { get; set; }
        public DbSet<AlertHeaderData> AlertData { get; set; }
        //old
    }

    public class TemperatureandHumidityMonitoringDbContextParameters : DbContext
    {
        public TemperatureandHumidityMonitoringDbContextParameters(DbContextOptions<TemperatureandHumidityMonitoringDbContextParameters> options) : base(options)
        {
        }
        public DbSet<TempMonitoring> TempMonitor { get; set; }
        public DbSet<ACU_Relay> AcuRelay { get; set; }
        public DbSet<Acu_Cur_Temp_Hum> AcuCurTempHum { get; set; }
        //old
        public DbSet<ACURegistration> ACURegistrations { get; set; }
        public DbSet<Acu_ranges> ACURanges { get; set; }

        public DbSet<DeviceMessage> DeviceMessages { get; set; }
    }


    
    public class HarnessDbContextParameters : DbContext
    {
        public HarnessDbContextParameters(DbContextOptions<HarnessDbContextParameters> options) : base(options)
        {
        }

        public DbSet<IoT_Engineering_Dashboard.Models.Harness.Machine> Machines { get; set; }

    }

    public class WindingDbContextParameters : DbContext
    {
        public WindingDbContextParameters(DbContextOptions<WindingDbContextParameters> options) : base(options)
        {
        }

        public DbSet<IoT_Engineering_Dashboard.Models.Winding.SolderingMachine17> SolderMachine17 { get; set; }

    }

    public class WhatsNewDbContextParameters : DbContext
    {
        public WhatsNewDbContextParameters(DbContextOptions<WhatsNewDbContextParameters> options) : base(options)
        {
        }
        public DbSet<IoT_Engineering_Dashboard.Models.WhatsNew.WhatsNewModel> WhatsNew { get; set; }
        public DbSet<IoT_Engineering_Dashboard.Models.WhatsNew.WhatsNewDetailModel> WhatsNewDetails { get; set; }

    }
}
