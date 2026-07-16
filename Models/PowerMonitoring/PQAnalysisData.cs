
using IoT_Engineering_Dashboard.Models.PowerMonitoring.PQAnalysisPU;

namespace IoT_Engineering_Dashboard.Models.PowerMonitoring
{
    public class PQAnalysisData
    {

        public PQAnalysis PQAnalysis { get; set; } = new();
        public PQAnalysisU PQAnalysisU { get; set; } = new();
        public PQAnalysisB1 PQAnalysisB1 { get; set; } = new();
        public PQAnalysisB2 PQAnalysisB2 { get; set; } = new();
        public PQAnalysisB3 PQAnalysisB3 { get; set; } = new();
        public PQAnalysisB3E PQAnalysisB3E { get; set; } = new();
        public PQAnalysisB3E PQAnalysisTC { get; set; } = new();
    }

}
