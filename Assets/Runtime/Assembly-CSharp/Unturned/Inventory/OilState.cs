////////////////////////////////////////////////////////////////////////////////////////
// This file is part of the U3 SDK: https://github.com/smartlydressedgames/u3-sdk/    //
// Please refer to the included LICENSE.txt for copyright notice and license details. //
////////////////////////////////////////////////////////////////////////////////////////
using SDG.NetPak;
using SDG.Unturned;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Buffers.Binary;

namespace SDG.Unturned
{
	public sealed class OilState : IItemState
	{
		private ushort _amount;
		public ushort amount { get => _amount; set => _amount = value; }

		public void Write(NetPakWriter writer)
		{
			writer.WriteUInt16(amount);
		}
		public bool Read(NetPakReader reader)
		{
			return reader.ReadUInt16(out _amount);
		}

		private const byte SAVEDATA_VERSION_INITIAL = 1;
		private const byte SAVEDATA_VERSION_NEWEST = SAVEDATA_VERSION_INITIAL;

		public void Write(River river)
		{
			river.writeByte(SAVEDATA_VERSION_NEWEST);
			river.writeUInt16(amount);
		}

		public void Read(River river)
		{
			byte version = river.readByte();
			amount = river.readUInt16();
		}

		public byte[] ToLegacyState()
		{
			byte[] state = new byte[2];
			BinaryPrimitives.WriteUInt16LittleEndian(state, amount);
			return state;
		}

		public bool FromLegacyState(byte[] state)
		{
			ReadOnlySpan<byte> span = state;
			if (span.Length < 2)
			{
				return false;
			}

			amount = BinaryPrimitives.ReadUInt16LittleEndian(span);
			return true;
		}
	}
}
