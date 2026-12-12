////////////////////////////////////////////////////////////////////////////////////////
// This file is part of the U3 SDK: https://github.com/smartlydressedgames/u3-sdk/    //
// Please refer to the included LICENSE.txt for copyright notice and license details. //
////////////////////////////////////////////////////////////////////////////////////////
using SDG.NetPak;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Buffers.Binary;

namespace SDG.Unturned
{
	public sealed class FarmState : IItemState
	{
		private uint _plantedTime;
		public uint plantedTime { get => _plantedTime; set => _plantedTime = value; }

		public void Write(NetPakWriter writer)
		{
			writer.WriteUInt32(plantedTime);
		}

		public bool Read(NetPakReader reader)
		{
			return reader.ReadUInt32(out _plantedTime);
		}

		private const byte SAVEDATA_VERSION_INITIAL = 1;
		private const byte SAVEDATA_VERSION_NEWEST = SAVEDATA_VERSION_INITIAL;

		public void Write(River river)
		{
			river.writeByte(SAVEDATA_VERSION_NEWEST);
			river.writeUInt32(plantedTime);
		}

		public void Read(River river)
		{
			byte version = river.readByte();
			plantedTime = river.readUInt32();
		}

		public byte[] ToLegacyState()
		{
			byte[] state = new byte[4];
			BinaryPrimitives.WriteUInt32LittleEndian(state, plantedTime);
			return state;
		}

		public bool FromLegacyState(byte[] state)
		{
			ReadOnlySpan<byte> span = state;
			if (span.Length < 4)
			{
				return false;
			}

			plantedTime = BinaryPrimitives.ReadUInt32LittleEndian(span);
			return true;
		}
	}
}
