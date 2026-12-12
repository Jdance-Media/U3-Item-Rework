using SDG.NetPak;
using System;
////////////////////////////////////////////////////////////////////////////////////////
// This file is part of the U3 SDK: https://github.com/smartlydressedgames/u3-sdk/    //
// Please refer to the included LICENSE.txt for copyright notice and license details. //
////////////////////////////////////////////////////////////////////////////////////////
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDG.Unturned
{
	public sealed class RefillState : IItemState
	{
		private ERefillWaterType _waterType;
		public ERefillWaterType waterType { get => _waterType; set => _waterType = value; }

		public void Write(NetPakWriter writer)
		{
			writer.WriteEnum(waterType);
		}

		public bool Read(NetPakReader reader)
		{
			return reader.ReadEnum(out _waterType);
		}

		private const byte SAVEDATA_VERSION_INITIAL = 1;
		private const byte SAVEDATA_VERSION_NEWEST = SAVEDATA_VERSION_INITIAL;

		public void Write(River river)
		{
			river.writeByte(SAVEDATA_VERSION_NEWEST);
			river.writeByte((byte) waterType);
		}

		public void Read(River river)
		{
			byte version = river.readByte();
			waterType = (ERefillWaterType) river.readByte();
		}

		public byte[] ToLegacyState() => new byte[] { (byte) waterType };

		public bool FromLegacyState(byte[] state)
		{
			ReadOnlySpan<byte> span = state;
			if (span.IsEmpty)
			{
				return false;
			}

			waterType = (ERefillWaterType) span[0];
			return true;
		}
	}
}
