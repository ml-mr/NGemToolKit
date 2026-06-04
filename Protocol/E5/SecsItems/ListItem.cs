using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace NGemToolKit.Protocol.E5
{
    /// <summary>
    /// 列表Item
    /// </summary>
    public sealed class ListItem : ISecsItem
    {
        public ListItem()
        {
            SecsItems = new List<ISecsItem>();
            RawDataBytes = new List<byte>();
        }

        private List<byte> RawDataBytes { get; set; }

        public FormatCode FmtCode => FormatCode.List;

        public IReadOnlyCollection<ISecsItem> ChilderItems => SecsItems.AsReadOnly();

        private List<ISecsItem> SecsItems { get; set; }

        public int ItemLength => SecsItems.Count;

        public void AddItem(ISecsItem item)
        {
            SecsItems.Add(item);
        }

        public IReadOnlyCollection<byte> GetRawBytes()
        {
            RawDataBytes.Add(BuildItemHeadByte());
            RawDataBytes.AddRange(BuildItemBodyByte());
            foreach (var item in SecsItems)
            {
                RawDataBytes.AddRange(item.GetRawBytes());
            }
            return RawDataBytes;
        }
        private byte BuildItemHeadByte()
        {
            if (ItemLength <= byte.MaxValue)
            {
                return (byte)((byte)FmtCode | 1);
            }
            else if (ItemLength <= ushort.MaxValue)
            {
                return (byte)((byte)FmtCode | 2);
            }
            else
            {
                return (byte)((byte)FmtCode | 3);
            }
        }
        private byte[] BuildItemBodyByte()
        {
            if (ItemLength <= byte.MaxValue)
            {
                return new byte[] { (byte)ItemLength };
            }
            else if (ItemLength <= ushort.MaxValue)
            {
                return new byte[] { (byte)(ItemLength >> 8), (byte)(ItemLength & 0xFF) };
            }
            else
            {
                return new byte[] { (byte)(ItemLength >> 16), (byte)((ItemLength >> 8) & 0xFF), (byte)(ItemLength & 0xFF) };
            }
        }
    }
}
