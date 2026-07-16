using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IoT_Engineering_Dashboard.Models.Winding
{

    [Table("tbl_SolderingMachine17")]
    public class SolderingMachine17
    {
        [Key]
        public int fldId { get; set; }   // NOT NULL

        public string? fldGeneratedId { get; set; }

        public bool? fldSolderCleanerFE { get; set; }
        public bool? fldSolderCleanerHP { get; set; }
        public bool? fldSolderCleanerUp { get; set; }
        public bool? fldSolderCleanerDown { get; set; }

        public bool? fldHVTestUp { get; set; }
        public bool? fldHVTestDown { get; set; }
        public bool? fldHVGroundFE { get; set; }
        public bool? fldHVGroundHP { get; set; }

        public bool? fldResistanceTestUp { get; set; }
        public bool? fldResistanceTestDown { get; set; }

        public bool? fldPressUp { get; set; }
        public bool? fldPressDown { get; set; }

        public bool? fldAxisIndexer { get; set; }
        public bool? fldAxisStopper { get; set; }
        public bool? fldAxisPress { get; set; }
        public bool? fldAxisFlux { get; set; }
        public bool? fldAxisSolder { get; set; }
        public bool? fldAxisStopperHVT { get; set; }
        public bool? fldAxisStopperRT { get; set; }
        public bool? fldAxisCleaner { get; set; }

        public string? fldProductType { get; set; }
        public string? fldShopOrder { get; set; }

        public string? fldPlannedQty { get; set; }  

        public double? fldActualQty { get; set; }   

        public string? fldPersonInCharge { get; set; }

        public double? fldFluxHeight { get; set; }
        public double? fldSolderHeight { get; set; }

        public double? fldIndexPos { get; set; }
        public double? fldPressStopperPos { get; set; }
        public double? fldPressPos { get; set; }
        public double? fldFluxPos { get; set; }
        public double? fldSolderPos { get; set; }
        public double? fldCleanerPos { get; set; }

        public double? fldHighVoltageStopper { get; set; }
        public double? fldResistanceStopper { get; set; }

        public bool? fldRedPatLight { get; set; }
        public bool? fldOrangePatLight { get; set; }
        public bool? fldGreenPatLight { get; set; }

        public DateTime? fldDateRegistered { get; set; }
    }
}
