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
	public interface IItemState
	{
		bool Read(NetPakReader reader);
		void Write(NetPakWriter writer);
		void Read(River river);
		void Write(River river);
		byte[] ToLegacyState();
		bool FromLegacyState(byte[] state);
	}

	public interface IItemStateAppearance
	{
		long GetAppearanceKey();
	}
}
