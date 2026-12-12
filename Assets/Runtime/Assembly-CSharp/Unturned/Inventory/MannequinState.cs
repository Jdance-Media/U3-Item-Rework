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
	public sealed class MannequinState : IItemState
	{
		private CSteamID _owner;
		public CSteamID owner { get => _owner; set => _owner = value; }

		private CSteamID _group;
		public CSteamID group { get => _group; set => _group = value; }

		private int _cosmeticShirt;
		public int cosmeticShirt { get => _cosmeticShirt; set => _cosmeticShirt = value; }

		private int _cosmeticPants;
		public int cosmeticPants { get => _cosmeticPants; set => _cosmeticPants = value; }

		private int _cosmeticHat;
		public int cosmeticHat { get => _cosmeticHat; set => _cosmeticHat = value; }

		private int _cosmeticBackpack;
		public int cosmeticBackpack { get => _cosmeticBackpack; set => _cosmeticBackpack = value; }

		private int _cosmeticVest;
		public int cosmeticVest { get => _cosmeticVest; set => _cosmeticVest = value; }

		private int _cosmeticMask;
		public int cosmeticMask { get => _cosmeticMask; set => _cosmeticMask = value; }

		private int _cosmeticGlasses;
		public int cosmeticGlasses { get => _cosmeticGlasses; set => _cosmeticGlasses = value; }

		private AssetReference<ItemShirtAsset> _shirtRef;
		public AssetReference<ItemShirtAsset> shirtRef { get => _shirtRef; set => _shirtRef = value; }

		private AssetReference<ItemPantsAsset> _pantsRef;
		public AssetReference<ItemPantsAsset> pantsRef { get => _pantsRef; set => _pantsRef = value; }

		private AssetReference<ItemHatAsset> _hatRef;
		public AssetReference<ItemHatAsset> hatRef { get => _hatRef; set => _hatRef = value; }

		private AssetReference<ItemBackpackAsset> _backpackRef;
		public AssetReference<ItemBackpackAsset> backpackRef { get => _backpackRef; set => _backpackRef = value; }

		private AssetReference<ItemVestAsset> _vestRef;
		public AssetReference<ItemVestAsset> vestRef { get => _vestRef; set => _vestRef = value; }

		private AssetReference<ItemMaskAsset> _maskRef;
		public AssetReference<ItemMaskAsset> maskRef { get => _maskRef; set => _maskRef = value; }

		private AssetReference<ItemGlassesAsset> _glassesRef;
		public AssetReference<ItemGlassesAsset> glassesRef { get => _glassesRef; set => _glassesRef = value; }

		private GlassesState _glassesState = new GlassesState();
		public GlassesState glassesState { get => _glassesState; set => _glassesState = value; }

		private byte _shirtQuality;
		public byte shirtQuality { get => _shirtQuality; set => _shirtQuality = value; }

		private byte _pantsQuality;
		public byte pantsQuality { get => _pantsQuality; set => _pantsQuality = value; }

		private byte _hatQuality;
		public byte hatQuality { get => _hatQuality; set => _hatQuality = value; }

		private byte _backpackQuality;
		public byte backpackQuality { get => _backpackQuality; set => _backpackQuality = value; }

		private byte _vestQuality;
		public byte vestQuality { get => _vestQuality; set => _vestQuality = value; }

		private byte _maskQuality;
		public byte maskQuality { get => _maskQuality; set => _maskQuality = value; }

		private byte _glassesQuality;
		public byte glassesQuality { get => _glassesQuality; set => _glassesQuality = value; }

		private byte _pose;
		public byte pose { get => _pose; set => _pose = value; }

		public void Write(NetPakWriter writer)
		{
			writer.WriteSteamID(owner);
			writer.WriteSteamID(group);

			writer.WriteInt32(cosmeticShirt);
			writer.WriteInt32(cosmeticPants);
			writer.WriteInt32(cosmeticHat);
			writer.WriteInt32(cosmeticBackpack);
			writer.WriteInt32(cosmeticVest);
			writer.WriteInt32(cosmeticMask);
			writer.WriteInt32(cosmeticGlasses);

			writer.WriteAssetReference(shirtRef);
			writer.WriteAssetReference(pantsRef);
			writer.WriteAssetReference(hatRef);
			writer.WriteAssetReference(backpackRef);
			writer.WriteAssetReference(vestRef);
			writer.WriteAssetReference(maskRef);
			writer.WriteAssetReference(glassesRef);
			(glassesState ?? new GlassesState()).Write(writer);

			writer.WriteUInt8(shirtQuality);
			writer.WriteUInt8(pantsQuality);
			writer.WriteUInt8(hatQuality);
			writer.WriteUInt8(backpackQuality);
			writer.WriteUInt8(vestQuality);
			writer.WriteUInt8(maskQuality);
			writer.WriteUInt8(glassesQuality);
			writer.WriteUInt8(pose);
		}

		public bool Read(NetPakReader reader)
		{
			bool success = reader.ReadSteamID(out _owner);
			success &= reader.ReadSteamID(out _group);

			success &= reader.ReadInt32(out _cosmeticShirt);
			success &= reader.ReadInt32(out _cosmeticPants);
			success &= reader.ReadInt32(out _cosmeticHat);
			success &= reader.ReadInt32(out _cosmeticBackpack);
			success &= reader.ReadInt32(out _cosmeticVest);
			success &= reader.ReadInt32(out _cosmeticMask);
			success &= reader.ReadInt32(out _cosmeticGlasses);

			success &= reader.ReadAssetReference(out _shirtRef);
			success &= reader.ReadAssetReference(out _pantsRef);
			success &= reader.ReadAssetReference(out _hatRef);
			success &= reader.ReadAssetReference(out _backpackRef);
			success &= reader.ReadAssetReference(out _vestRef);
			success &= reader.ReadAssetReference(out _maskRef);
			success &= reader.ReadAssetReference(out _glassesRef);
			glassesState = new GlassesState();
			success &= glassesState.Read(reader);

			success &= reader.ReadUInt8(out _shirtQuality);
			success &= reader.ReadUInt8(out _pantsQuality);
			success &= reader.ReadUInt8(out _hatQuality);
			success &= reader.ReadUInt8(out _backpackQuality);
			success &= reader.ReadUInt8(out _vestQuality);
			success &= reader.ReadUInt8(out _maskQuality);
			success &= reader.ReadUInt8(out _glassesQuality);
			success &= reader.ReadUInt8(out _pose);

			return success;
		}

		private const byte SAVEDATA_VERSION_INITIAL = 1;
		private const byte SAVEDATA_VERSION_NEWEST = SAVEDATA_VERSION_INITIAL;

		public void Write(River river)
		{
			river.writeByte(SAVEDATA_VERSION_NEWEST);
			river.writeSteamID(owner);
			river.writeSteamID(group);

			river.writeInt32(cosmeticShirt);
			river.writeInt32(cosmeticPants);
			river.writeInt32(cosmeticHat);
			river.writeInt32(cosmeticBackpack);
			river.writeInt32(cosmeticVest);
			river.writeInt32(cosmeticMask);
			river.writeInt32(cosmeticGlasses);

			river.writeGUID(shirtRef.GUID);
			river.writeByte(shirtQuality);
			river.writeGUID(pantsRef.GUID);
			river.writeByte(pantsQuality);
			river.writeGUID(hatRef.GUID);
			river.writeByte(hatQuality);
			river.writeGUID(backpackRef.GUID);
			river.writeByte(backpackQuality);
			river.writeGUID(vestRef.GUID);
			river.writeByte(vestQuality);
			river.writeGUID(maskRef.GUID);
			river.writeByte(maskQuality);
			river.writeGUID(glassesRef.GUID);
			river.writeByte(glassesQuality);

			(glassesState ?? new GlassesState()).Write(river);
			river.writeByte(pose);
		}

		public void Read(River river)
		{
			byte version = river.readByte();
			owner = river.readSteamID();
			group = river.readSteamID();

			cosmeticShirt = river.readInt32();
			cosmeticPants = river.readInt32();
			cosmeticHat = river.readInt32();
			cosmeticBackpack = river.readInt32();
			cosmeticVest = river.readInt32();
			cosmeticMask = river.readInt32();
			cosmeticGlasses = river.readInt32();

			shirtRef = new AssetReference<ItemShirtAsset>(river.readGUID());
			shirtQuality = river.readByte();
			pantsRef = new AssetReference<ItemPantsAsset>(river.readGUID());
			pantsQuality = river.readByte();
			hatRef = new AssetReference<ItemHatAsset>(river.readGUID());
			hatQuality = river.readByte();
			backpackRef = new AssetReference<ItemBackpackAsset>(river.readGUID());
			backpackQuality = river.readByte();
			vestRef = new AssetReference<ItemVestAsset>(river.readGUID());
			vestQuality = river.readByte();
			maskRef = new AssetReference<ItemMaskAsset>(river.readGUID());
			maskQuality = river.readByte();
			glassesRef = new AssetReference<ItemGlassesAsset>(river.readGUID());
			glassesQuality = river.readByte();

			glassesState = new GlassesState();
			glassesState.Read(river);
			pose = river.readByte();
		}

		public byte[] ToLegacyState()
		{
			ItemGlassesAsset glassesAsset = glassesRef.Find();
			bool hasGlassesState = glassesAsset != null && glassesAsset.vision != ELightingVision.NONE;

			byte[] state = new byte[hasGlassesState ? 74 : 73];
			Span<byte> span = state;
			ItemStateLegacyUtil.WriteSteamID(span, owner);
			ItemStateLegacyUtil.WriteSteamID(span[8..], group);

			BinaryPrimitives.WriteInt32LittleEndian(span[16..], cosmeticShirt);
			BinaryPrimitives.WriteInt32LittleEndian(span[20..], cosmeticPants);
			BinaryPrimitives.WriteInt32LittleEndian(span[24..], cosmeticHat);
			BinaryPrimitives.WriteInt32LittleEndian(span[28..], cosmeticBackpack);
			BinaryPrimitives.WriteInt32LittleEndian(span[32..], cosmeticVest);
			BinaryPrimitives.WriteInt32LittleEndian(span[36..], cosmeticMask);
			BinaryPrimitives.WriteInt32LittleEndian(span[40..], cosmeticGlasses);

			ItemStateLegacyUtil.WriteItemId(span[44..], shirtRef);
			span[46] = shirtQuality;
			ItemStateLegacyUtil.WriteItemId(span[47..], pantsRef);
			span[49] = pantsQuality;
			ItemStateLegacyUtil.WriteItemId(span[50..], hatRef);
			span[52] = hatQuality;
			ItemStateLegacyUtil.WriteItemId(span[53..], backpackRef);
			span[55] = backpackQuality;
			ItemStateLegacyUtil.WriteItemId(span[56..], vestRef);
			span[58] = vestQuality;
			ItemStateLegacyUtil.WriteItemId(span[59..], maskRef);
			span[61] = maskQuality;
			ItemStateLegacyUtil.WriteItemId(span[62..], glassesRef);
			span[64] = glassesQuality;

			if (hasGlassesState)
			{
				span[71] = 1;
				span[72] = ItemStateLegacyUtil.ToByte(glassesState != null && glassesState.visionEnabled);
			}

			span[^1] = pose;
			return state;
		}

		public bool FromLegacyState(byte[] state)
		{
			ReadOnlySpan<byte> span = state;
			if (span.Length < 65)
			{
				return false;
			}

			owner = ItemStateLegacyUtil.ReadSteamID(span);
			group = ItemStateLegacyUtil.ReadSteamID(span[8..]);

			cosmeticShirt = BinaryPrimitives.ReadInt32LittleEndian(span[16..]);
			cosmeticPants = BinaryPrimitives.ReadInt32LittleEndian(span[20..]);
			cosmeticHat = BinaryPrimitives.ReadInt32LittleEndian(span[24..]);
			cosmeticBackpack = BinaryPrimitives.ReadInt32LittleEndian(span[28..]);
			cosmeticVest = BinaryPrimitives.ReadInt32LittleEndian(span[32..]);
			cosmeticMask = BinaryPrimitives.ReadInt32LittleEndian(span[36..]);
			cosmeticGlasses = BinaryPrimitives.ReadInt32LittleEndian(span[40..]);

			shirtRef = ItemStateLegacyUtil.ReadItemId<ItemShirtAsset>(span[44..]);
			shirtQuality = span[46];
			pantsRef = ItemStateLegacyUtil.ReadItemId<ItemPantsAsset>(span[47..]);
			pantsQuality = span[49];
			hatRef = ItemStateLegacyUtil.ReadItemId<ItemHatAsset>(span[50..]);
			hatQuality = span[52];
			backpackRef = ItemStateLegacyUtil.ReadItemId<ItemBackpackAsset>(span[53..]);
			backpackQuality = span[55];
			vestRef = ItemStateLegacyUtil.ReadItemId<ItemVestAsset>(span[56..]);
			vestQuality = span[58];
			maskRef = ItemStateLegacyUtil.ReadItemId<ItemMaskAsset>(span[59..]);
			maskQuality = span[61];
			glassesRef = ItemStateLegacyUtil.ReadItemId<ItemGlassesAsset>(span[62..]);
			glassesQuality = span[64];

			glassesState = new GlassesState();
			ReadOnlySpan<byte> remaining = span[65..];
			for (int index = 0; index < 7; ++index)
			{
				if (!ItemStateLegacyUtil.TryReadBytes(ref remaining, out ReadOnlySpan<byte> clothingState))
				{
					return false;
				}

				if (index == 6)
				{
					glassesState.FromLegacyState(clothingState.ToArray());
				}
			}

			if (remaining.IsEmpty)
			{
				return false;
			}

			pose = remaining[0];
			return true;
		}
	}
}
