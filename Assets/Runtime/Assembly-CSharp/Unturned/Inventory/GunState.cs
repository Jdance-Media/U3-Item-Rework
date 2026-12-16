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
using UnityEngine.UIElements;

namespace SDG.Unturned
{
	public sealed class GunState : IItemState, IItemStateAppearance
	{
		public long GetAppearanceKey()
		{
			long key = sightRef.GUID.GetHashCode();
			key = (key * 1000003) ^ tacticalRef.GUID.GetHashCode();
			key = (key * 1000003) ^ gripRef.GUID.GetHashCode();
			key = (key * 1000003) ^ barrelRef.GUID.GetHashCode();
			key = (key * 1000003) ^ magazineRef.GUID.GetHashCode();
			return key;
		}

		private AssetReference<ItemSightAsset> _sightRef;
		public AssetReference<ItemSightAsset> sightRef { get => _sightRef; set => _sightRef = value; }

		private AssetReference<ItemTacticalAsset> _tacticalRef;
		public AssetReference<ItemTacticalAsset> tacticalRef { get => _tacticalRef; set => _tacticalRef = value; }

		private AssetReference<ItemGripAsset> _gripRef;
		public AssetReference<ItemGripAsset> gripRef { get => _gripRef; set => _gripRef = value; }

		private AssetReference<ItemBarrelAsset> _barrelRef;
		public AssetReference<ItemBarrelAsset> barrelRef { get => _barrelRef; set => _barrelRef = value; }

		private AssetReference<ItemMagazineAsset> _magazineRef;
		public AssetReference<ItemMagazineAsset> magazineRef { get => _magazineRef; set => _magazineRef = value; }

		private byte _ammo;
		public byte ammo { get => _ammo; set => _ammo = value; }

		private EFiremode _firemode;
		public EFiremode firemode { get => _firemode; set => _firemode = value; }

		private bool _isTacticalActive;
		public bool isTacticalActive { get => _isTacticalActive; set => _isTacticalActive = value; }

		private byte _sightQuality;
		public byte sightQuality { get => _sightQuality; set => _sightQuality = value; }

		private byte _tacticalQuality;
		public byte tacticalQuality { get => _tacticalQuality; set => _tacticalQuality = value; }

		private byte _gripQuality;
		public byte gripQuality { get => _gripQuality; set => _gripQuality = value; }

		private byte _barrelQuality;
		public byte barrelQuality { get => _barrelQuality; set => _barrelQuality = value; }

		private byte _magazineQuality;
		public byte magazineQuality { get => _magazineQuality; set => _magazineQuality = value; }

		public void Write(NetPakWriter writer)
		{
			writer.WriteBit(sightRef.isValid);
			if (sightRef.isValid)
			{
				writer.WriteAssetReference(sightRef);
				writer.WriteUInt8(sightQuality);
			}

			writer.WriteBit(tacticalRef.isValid);
			if (tacticalRef.isValid)
			{
				writer.WriteAssetReference(tacticalRef);
				writer.WriteUInt8(tacticalQuality);
			}

			writer.WriteBit(gripRef.isValid);
			if (gripRef.isValid)
			{
				writer.WriteAssetReference(gripRef);
				writer.WriteUInt8(gripQuality);
			}

			writer.WriteBit(barrelRef.isValid);
			if (barrelRef.isValid)
			{
				writer.WriteAssetReference(barrelRef);
				writer.WriteUInt8(barrelQuality);
			}

			writer.WriteBit(magazineRef.isValid);
			if (magazineRef.isValid)
			{
				writer.WriteAssetReference(magazineRef);
				writer.WriteUInt8(magazineQuality);
			}

			writer.WriteUInt8(ammo);
			writer.WriteEnum(firemode);
			writer.WriteBit(isTacticalActive);
		}

		public bool Read(NetPakReader reader)
		{
			bool success = reader.ReadBit(out bool sightValid);
			if (sightValid)
			{
				success &= reader.ReadAssetReference<ItemSightAsset>(out _sightRef);
				success &= reader.ReadUInt8(out _sightQuality);
			}

			success &= reader.ReadBit(out bool tacticalValid);
			if (tacticalValid)
			{
				success &= reader.ReadAssetReference<ItemTacticalAsset>(out _tacticalRef);
				success &= reader.ReadUInt8(out _tacticalQuality);
			}

			success &= reader.ReadBit(out bool gripValid);
			if (gripValid)
			{
				success &= reader.ReadAssetReference<ItemGripAsset>(out _gripRef);
				success &= reader.ReadUInt8(out _gripQuality);
			}

			success &= reader.ReadBit(out bool barrelValid);
			if (barrelValid)
			{
				success &= reader.ReadAssetReference<ItemBarrelAsset>(out _barrelRef);
				success &= reader.ReadUInt8(out _barrelQuality);
			}

			success &= reader.ReadBit(out bool magazineValid);
			if (magazineValid)
			{
				success &= reader.ReadAssetReference<ItemMagazineAsset>(out _magazineRef);
				success &= reader.ReadUInt8(out _magazineQuality);
			}

			success &= reader.ReadUInt8(out _ammo);
			success &= reader.ReadEnum(out _firemode);
			success &= reader.ReadBit(out _isTacticalActive);
			return success;
		}

		private const byte SAVEDATA_VERSION_INITIAL = 1;
		private const byte SAVEDATA_VERSION_NEWEST = SAVEDATA_VERSION_INITIAL;

		public void Write(River river)
		{
			river.writeByte(SAVEDATA_VERSION_NEWEST);
			river.writeGUID(sightRef.GUID);
			river.writeByte(sightQuality);
			river.writeGUID(tacticalRef.GUID);
			river.writeByte(tacticalQuality);
			river.writeGUID(gripRef.GUID);
			river.writeByte(gripQuality);
			river.writeGUID(barrelRef.GUID);
			river.writeByte(barrelQuality);
			river.writeGUID(magazineRef.GUID);
			river.writeByte(magazineQuality);
			river.writeByte(ammo);
			river.writeByte((byte) firemode);
			river.writeBoolean(isTacticalActive);
		}

		public void Read(River river)
		{
			byte version = river.readByte();
			sightRef = new AssetReference<ItemSightAsset>(river.readGUID());
			sightQuality = river.readByte();
			tacticalRef = new AssetReference<ItemTacticalAsset>(river.readGUID());
			tacticalQuality = river.readByte();
			gripRef = new AssetReference<ItemGripAsset>(river.readGUID());
			gripQuality = river.readByte();
			barrelRef = new AssetReference<ItemBarrelAsset>(river.readGUID());
			barrelQuality = river.readByte();
			magazineRef = new AssetReference<ItemMagazineAsset>(river.readGUID());
			magazineQuality = river.readByte();
			ammo = river.readByte();
			firemode = (EFiremode) river.readByte();
			isTacticalActive = river.readBoolean();
		}

		public byte[] ToLegacyState()
		{
			byte[] state = new byte[18];
			Span<byte> span = state;
			ItemStateLegacyUtil.WriteItemId(span, sightRef);
			ItemStateLegacyUtil.WriteItemId(span[2..], tacticalRef);
			ItemStateLegacyUtil.WriteItemId(span[4..], gripRef);
			ItemStateLegacyUtil.WriteItemId(span[6..], barrelRef);
			ItemStateLegacyUtil.WriteItemId(span[8..], magazineRef);
			span[10] = ammo;
			span[11] = (byte) firemode;
			span[12] = ItemStateLegacyUtil.ToByte(isTacticalActive);
			span[13] = sightQuality;
			span[14] = tacticalQuality;
			span[15] = gripQuality;
			span[16] = barrelQuality;
			span[17] = magazineQuality;
			return state;
		}

		public bool FromLegacyState(byte[] state)
		{
			ReadOnlySpan<byte> span = state;
			if (span.Length < 18)
			{
				return false;
			}

			sightRef = ItemStateLegacyUtil.ReadItemId<ItemSightAsset>(span);
			tacticalRef = ItemStateLegacyUtil.ReadItemId<ItemTacticalAsset>(span[2..]);
			gripRef = ItemStateLegacyUtil.ReadItemId<ItemGripAsset>(span[4..]);
			barrelRef = ItemStateLegacyUtil.ReadItemId<ItemBarrelAsset>(span[6..]);
			magazineRef = ItemStateLegacyUtil.ReadItemId<ItemMagazineAsset>(span[8..]);
			ammo = span[10];
			firemode = (EFiremode) span[11];
			isTacticalActive = span[12] == 1;
			sightQuality = span[13];
			tacticalQuality = span[14];
			gripQuality = span[15];
			barrelQuality = span[16];
			magazineQuality = span[17];
			return true;
		}
	}
}
