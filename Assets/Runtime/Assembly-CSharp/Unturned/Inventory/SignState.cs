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
	public sealed class SignState : IItemState
	{
		private CSteamID _owner;
		public CSteamID owner { get => _owner; set => _owner = value; }

		private CSteamID _group;
		public CSteamID group { get => _group; set => _group = value; }

		private string _text;
		public string text { get => _text; set => _text = value; }


		public void Write(NetPakWriter writer)
		{
			writer.WriteSteamID(owner);
			writer.WriteSteamID(group);
			writer.WriteString(text, 8);
		}

		public bool Read(NetPakReader reader)
		{
			bool success = reader.ReadSteamID(out _owner);
			success &= reader.ReadSteamID(out _group);
			success &= reader.ReadString(out _text, 8);
			return success;
		}

		private const byte SAVEDATA_VERSION_INITIAL = 1;
		private const byte SAVEDATA_VERSION_NEWEST = SAVEDATA_VERSION_INITIAL;

		public void Write(River river)
		{
			river.writeByte(SAVEDATA_VERSION_NEWEST);
			river.writeSteamID(owner);
			river.writeSteamID(group);
			river.writeString(text);
		}

		public void Read(River river)
		{
			byte version = river.readByte();
			owner = river.readSteamID();
			group = river.readSteamID();
			text = river.readString();
		}

		public byte[] ToLegacyState()
		{
			byte[] textBytes = ItemStateLegacyUtil.GetStringBytes(text);
			byte[] state = new byte[17 + textBytes.Length];
			Span<byte> span = state;
			ItemStateLegacyUtil.WriteSteamID(span, owner);
			ItemStateLegacyUtil.WriteSteamID(span[8..], group);
			span = span[16..];
			ItemStateLegacyUtil.WriteBytes(ref span, textBytes);
			return state;
		}

		public bool FromLegacyState(byte[] state)
		{
			ReadOnlySpan<byte> span = state;
			if (span.Length < 17)
			{
				return false;
			}

			owner = ItemStateLegacyUtil.ReadSteamID(span);
			group = ItemStateLegacyUtil.ReadSteamID(span[8..]);

			ReadOnlySpan<byte> remaining = span[16..];
			if (!ItemStateLegacyUtil.TryReadBytes(ref remaining, out ReadOnlySpan<byte> textBytes))
			{
				return false;
			}

			text = ItemStateLegacyUtil.GetString(textBytes);
			return true;
		}
	}
}
