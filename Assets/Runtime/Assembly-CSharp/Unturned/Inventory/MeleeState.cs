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

namespace SDG.Unturned
{
	public sealed class MeleeState : IItemState
	{
		private bool _lightEnabled;
		public bool lightEnabled { get => _lightEnabled; set => _lightEnabled = value; }

		public void Write(NetPakWriter writer)
		{
			writer.WriteBit(lightEnabled);
		}
		public bool Read(NetPakReader reader)
		{
			return reader.ReadBit(out _lightEnabled);
		}

		private const byte SAVEDATA_VERSION_INITIAL = 1;
		private const byte SAVEDATA_VERSION_NEWEST = SAVEDATA_VERSION_INITIAL;

		public void Write(River river)
		{
			river.writeByte(SAVEDATA_VERSION_NEWEST);
			river.writeBoolean(lightEnabled);
		}

		public void Read(River river)
		{
			byte version = river.readByte();
			lightEnabled = river.readBoolean();
		}

		public byte[] ToLegacyState() => new byte[] { ItemStateLegacyUtil.ToByte(lightEnabled) };

		public bool FromLegacyState(byte[] state)
		{
			ReadOnlySpan<byte> span = state;
			if (span.IsEmpty)
			{
				return false;
			}

			lightEnabled = span[0] == 1;
			return true;
		}
	}
}
