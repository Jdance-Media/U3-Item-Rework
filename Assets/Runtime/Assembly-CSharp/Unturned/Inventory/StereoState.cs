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
	public sealed class StereoState : IItemState
	{
		private Guid _songGuid;
		public Guid songGuid { get => _songGuid; set => _songGuid = value; }

		private byte _volume;
		public byte volume { get => _volume; set => _volume = value; }

		public void Write(NetPakWriter writer)
		{
			writer.WriteGuid(songGuid);
			writer.WriteUInt8(volume);
		}

		public bool Read(NetPakReader reader)
		{
			bool success = reader.ReadGuid(out _songGuid);
			success &= reader.ReadUInt8(out _volume);
			return success;
		}

		private const byte SAVEDATA_VERSION_INITIAL = 1;
		private const byte SAVEDATA_VERSION_NEWEST = SAVEDATA_VERSION_INITIAL;

		public void Write(River river)
		{
			river.writeByte(SAVEDATA_VERSION_NEWEST);
			river.writeGUID(songGuid);
			river.writeByte(volume);
		}

		public void Read(River river)
		{
			byte version = river.readByte();
			songGuid = river.readGUID();
			volume = river.readByte();
		}

		public byte[] ToLegacyState()
		{
			byte[] state = new byte[17];
			songGuid.TryWriteBytes(state);
			state[16] = volume;
			return state;
		}

		public bool FromLegacyState(byte[] state)
		{
			ReadOnlySpan<byte> span = state;
			if (span.Length < 17)
			{
				return false;
			}

			songGuid = new Guid(span[..16]);
			volume = span[16];
			return true;
		}
	}
}
