using NGemToolKit.Protocol.E30;
using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E90
{
    public class SubStrateAttribute
    {
        public string SubstrateID { get; set; }

        public string LotID { get; set; }

        public string AcquiredID { get; set; }

        public string BatchLocID { get; set; }

        public byte MaterialStatus { get; set; }

        public string ObjType { get; private set; }

        public string SubstDestination { get; set; }

        public EnumSubstIDStatus SubstIDStatus { get; set; }

        public string SubstLocID { get; set; }

        public string SubstPosInBatch { get; set; }

        public EnumSubstProcState SubstProcState { get; set; }
        internal EnumSubstProcState SubstPrevProcState { get; set; }

        public string SubstSource { get; set; }

        public EnumSubSTType SubstType { get; private set; }

        public EnumUsage Usage { get; private set; }
        public SubStrateAttribute()
        {
            Usage = EnumUsage.Product;
            SubstType = EnumSubSTType.Wafer;
            SubstPrevProcState = EnumSubstProcState.NoState;
            SubstProcState = EnumSubstProcState.NoState;
            SubstIDStatus = EnumSubstIDStatus.NotConfirmed;
            ObjType = "Substrate";
        }
    }
}
