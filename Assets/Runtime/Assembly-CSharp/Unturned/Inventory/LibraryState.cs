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
using System.Buffers.Binary;

namespace SDG.Unturned
{
	public sealed class LibraryState : IItemState
	{
		private CSteamID _owner;
		public CSteamID owner { get => _owner; set => _owner = value; }

		private CSteamID _group;
		public CSteamID group { get => _group; set => _group = value; }

		private uint _storedExperience;
		public uint storedExperience { get => _storedExperience; set => _storedExperience = value; }

		public void Write(NetPakWriter writer)
		{
			writer.WriteSteamID(owner);
			writer.WriteSteamID(group);
			writer.WriteUInt32(storedExperience);
		}
		public bool Read(NetPakReader reader)
		{
			bool success = reader.ReadSteamID(out _owner);
			success &= reader.ReadSteamID(out _group);
			success &= reader.ReadUInt32(out _storedExperience);
			return success;
		}

		private const byte SAVEDATA_VERSION_INITIAL = 1;
		private const byte SAVEDATA_VERSION_NEWEST = SAVEDATA_VERSION_INITIAL;

		public void Write(River river)
		{
			river.writeByte(SAVEDATA_VERSION_NEWEST);
			river.writeSteamID(owner);
			river.writeSteamID(group);
			river.writeUInt32(storedExperience);
		}

		public void Read(River river)
		{
			byte version = river.readByte();
			owner = river.readSteamID();
			group = river.readSteamID();
			storedExperience = river.readUInt32();
		}

		public byte[] ToLegacyState()
		{
			byte[] state = new byte[20];
			Span<byte> span = state;
			ItemStateLegacyUtil.WriteSteamID(span, owner);
			ItemStateLegacyUtil.WriteSteamID(span[8..], group);
			BinaryPrimitives.WriteUInt32LittleEndian(span[16..], storedExperience);
			return state;
		}

		public bool FromLegacyState(byte[] state)
		{
			ReadOnlySpan<byte> span = state;
			if (span.Length < 20)
			{
				return false;
			}

			owner = ItemStateLegacyUtil.ReadSteamID(span);
			group = ItemStateLegacyUtil.ReadSteamID(span[8..]);
			storedExperience = BinaryPrimitives.ReadUInt32LittleEndian(span[16..]);
			return true;
		}
	}
}
