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
	public sealed class GeneratorState : IItemState
	{
		private bool _powerEnabled;
		public bool powerEnabled { get => _powerEnabled; set => _powerEnabled = value; }

		private ushort _fuelAmount;
		public ushort fuelAmount { get => _fuelAmount; set => _fuelAmount = value; }

		public void Write(NetPakWriter writer)
		{
			writer.WriteBit(powerEnabled);
			writer.WriteUInt16(fuelAmount);
		}

		public bool Read(NetPakReader reader)
		{
			bool success = reader.ReadBit(out _powerEnabled);
			success &= reader.ReadUInt16(out _fuelAmount);
			return success;
		}

		private const byte SAVEDATA_VERSION_INITIAL = 1;
		private const byte SAVEDATA_VERSION_NEWEST = SAVEDATA_VERSION_INITIAL;

		public void Write(River river)
		{
			river.writeByte(SAVEDATA_VERSION_NEWEST);
			river.writeBoolean(powerEnabled);
			river.writeUInt16(fuelAmount);
		}

		public void Read(River river)
		{
			byte version = river.readByte();
			powerEnabled = river.readBoolean();
			fuelAmount = river.readUInt16();
		}

		public byte[] ToLegacyState()
		{
			byte[] state = new byte[3];
			Span<byte> span = state;
			span[0] = ItemStateLegacyUtil.ToByte(powerEnabled);
			BinaryPrimitives.WriteUInt16LittleEndian(span[1..], fuelAmount);
			return state;
		}

		public bool FromLegacyState(byte[] state)
		{
			ReadOnlySpan<byte> span = state;
			if (span.Length < 3)
			{
				return false;
			}

			powerEnabled = span[0] == 1;
			fuelAmount = BinaryPrimitives.ReadUInt16LittleEndian(span[1..]);
			return true;
		}
	}
}
