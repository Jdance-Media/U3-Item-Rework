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
	public sealed class GlassesState : IItemState
	{
		private bool _visionEnabled;
		public bool visionEnabled { get => _visionEnabled; set => _visionEnabled = value; }

		public void Write(NetPakWriter writer)
		{
			writer.WriteBit(visionEnabled);
		}

		public bool Read(NetPakReader reader)
		{
			return reader.ReadBit(out _visionEnabled);
		}

		private const byte SAVEDATA_VERSION_INITIAL = 1;
		private const byte SAVEDATA_VERSION_NEWEST = SAVEDATA_VERSION_INITIAL;

		public void Write(River river)
		{
			river.writeByte(SAVEDATA_VERSION_NEWEST);
			river.writeBoolean(visionEnabled);
		}

		public void Read(River river)
		{
			byte version = river.readByte();
			visionEnabled = river.readBoolean();
		}

		public byte[] ToLegacyState() => new byte[] { ItemStateLegacyUtil.ToByte(visionEnabled) };

		public bool FromLegacyState(byte[] state)
		{
			ReadOnlySpan<byte> span = state;
			if (span.IsEmpty)
			{
				return false;
			}

			visionEnabled = span[0] != 0;
			return true;
		}
	}
}
