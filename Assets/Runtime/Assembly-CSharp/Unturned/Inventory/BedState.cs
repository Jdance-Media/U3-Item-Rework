////////////////////////////////////////////////////////////////////////////////////////
// This file is part of the U3 SDK: https://github.com/smartlydressedgames/u3-sdk/    //
// Please refer to the included LICENSE.txt for copyright notice and license details. //
////////////////////////////////////////////////////////////////////////////////////////
using SDG.NetPak;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDG.Unturned
{
	public sealed class BedState : IItemState
	{
		private CSteamID _owner;
		public CSteamID owner { get => _owner; set => _owner = value; }

		public void Write(NetPakWriter writer)
		{
			writer.WriteSteamID(owner);
		}
		public bool Read(NetPakReader reader)
		{
			return reader.ReadSteamID(out _owner);
		}

		private const byte SAVEDATA_VERSION_INITIAL = 1;
		private const byte SAVEDATA_VERSION_NEWEST = SAVEDATA_VERSION_INITIAL;

		public void Write(River river)
		{
			river.writeByte(SAVEDATA_VERSION_NEWEST);
			river.writeSteamID(owner);
		}

		public void Read(River river)
		{
			byte version = river.readByte();
			owner = river.readSteamID();
		}

		public byte[] ToLegacyState()
		{
			byte[] state = new byte[8];
			ItemStateLegacyUtil.WriteSteamID(state, owner);
			return state;
		}

		public bool FromLegacyState(byte[] state)
		{
			ReadOnlySpan<byte> span = state;
			if (span.Length < 8)
			{
				return false;
			}

			owner = ItemStateLegacyUtil.ReadSteamID(span);
			return true;
		}
	}
}
