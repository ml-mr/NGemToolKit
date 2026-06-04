using NGemToolKit.Protocol.E30;
using System;
using System.Collections.Generic;
using System.Text;

namespace NGemToolKit.Protocol.E87
{
    public class CarrierAttribute
    {
        /// <summary>
        /// CarrierID当前状态
        /// </summary>
        public EnumCarrierIDStatus CarrierIDStatus { get; set; }

        /// <summary>
        /// CarrierID旧状态
        /// </summary>
        internal EnumCarrierIDStatus CarrierIDPrevStatus { get; set; }
        /// <summary>
        /// Carrier访问状态
        /// </summary>
        public EnumCarrierAccessingStatus AccessingStatus { get; set; }

        /// <summary>
        /// Carrier访问旧状态
        /// </summary>
        internal EnumCarrierAccessingStatus AccessingPrevStatus { get; set; }
        /// <summary>
        /// 一盒Carrier装的Wafer最大数量 一般为25
        /// </summary>
        public uint Capacity { get; set; } = 25;

        /// <summary>
        /// CarrierID
        /// </summary>
        public string CarrierID { get; set; }

        /// <summary>
        /// 一个Carrier里存在的Wafer数量
        /// </summary>
        public uint SubstrateCount { get; set; } = 25;

        /// <summary>
        /// Load PortID
        /// </summary>
        public EnumLoadPort LoadPortID { get; set; }

        public string LocationID { get; set; }
        /// <summary>
        /// Carrier类型
        /// </summary>
        public string ObjType { get; }

        /// <summary>
        /// Wafer ID 
        /// </summary>
        public List<ContentMap> ContentMapList { get; set; }

        /// <summary>
        /// Wafer Map状态
        /// </summary>
        public List<SlotMap> SlotMapList { get; set; }

        /// <summary>
        /// Carriermap状态
        /// </summary>
        public EnumSlotMapStatus SlotMapStatus { get; set; }

        /// <summary>
        /// Carriermap旧状态
        /// </summary>
        internal EnumSlotMapStatus SlotMapPrevStatus { get; set; }
        /// <summary>
        /// 执行动作
        /// </summary>
        public EnumCarrierAction CarrierAction { get; set; }

        /// <summary>
        /// Carrier传输状态
        /// </summary>
        public EnumTransferState TransferState { get; set; }

        /// <summary>
        /// Carrier传输旧状态
        /// </summary>
        internal EnumTransferState PrevTransferState { get; set; }

        public string Usage { get; set; }
        public CarrierAttribute()
        {
            ObjType = "Carrier";
            ContentMapList = new List<ContentMap>();
            SlotMapList = new List<SlotMap>();
            TransferState = EnumTransferState.NoState;
            PrevTransferState = EnumTransferState.NoState;
        }
    }
    /// <summary>
    /// Wafer ID
    /// </summary>
    public class ContentMap
    {
        /// <summary>
        /// Lot id
        /// </summary>
        public string LotID { get; set; }

        /// <summary>
        /// Wafer ID
        /// </summary>
        public string WaferID { get; set; }
        public ContentMap()
        {

        }
    }
    /// <summary>
    /// Wafer Mapping
    /// </summary>
    public class SlotMap
    {
        /// <summary>
        /// Slot 编号
        /// </summary>
        public int SlotNumber { get; set; }

        /// <summary>
        /// Wafer Mapping状态
        /// </summary>
        public EnumWaferStatus WaferStatus { get; set; }

        public SlotMap()
        {

        }
    }
    /// <summary>
    /// 发送给Host
    /// </summary>
    public class SendSlotMap
    {
        public List<uint> SlotStatus { get; set; }
        public SendSlotMap()
        {
            SlotStatus = new List<uint>();
        }
    }
}
