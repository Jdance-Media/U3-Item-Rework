////////////////////////////////////////////////////////////////////////////////////////
// This file is part of the U3 SDK: https://github.com/smartlydressedgames/u3-sdk/    //
// Please refer to the included LICENSE.txt for copyright notice and license details. //
////////////////////////////////////////////////////////////////////////////////////////
using UnityEngine;

namespace SDG.Unturned
{
	/// <param name="handle">Matches handle returned by request, or -1 if cached.</param>
	public delegate void ItemIconReady(int handle, Texture2D texture);

	internal struct ItemIconCacheKey : System.IEquatable<ItemIconCacheKey>
	{
		public ItemAsset itemAsset;
		public SkinAsset skinAsset;
		public string tags;
		public string dynamicProps;
		public bool hasAppearance;
		public long appearance;

		public bool Equals(ItemIconCacheKey other)
		{
			return itemAsset == other.itemAsset
				&& skinAsset == other.skinAsset
				&& hasAppearance == other.hasAppearance
				&& appearance == other.appearance
				&& string.Equals(tags, other.tags)
				&& string.Equals(dynamicProps, other.dynamicProps);
		}

		public override bool Equals(object obj)
		{
			return obj is ItemIconCacheKey other && Equals(other);
		}

		public override int GetHashCode()
		{
			int hash = itemAsset != null ? itemAsset.GetHashCode() : 0;
			hash = (hash * 397) ^ (skinAsset != null ? skinAsset.GetHashCode() : 0);
			hash = (hash * 397) ^ appearance.GetHashCode();
			hash = (hash * 397) ^ (dynamicProps != null ? dynamicProps.GetHashCode() : 0);
			return hash;
		}
	}

	public class ItemIconInfo
	{
		[System.Obsolete("Removed in favor of itemAsset")]
		public ushort id;
		[System.Obsolete("Removed in favor of skinAsset")]
		public ushort skin;
		public byte quality;

		[System.Obsolete("Marked for removal. Use IItemState.")]
		public byte[] state;

		public IItemState itemState;
		public ItemAsset itemAsset;
		public SkinAsset skinAsset;
		public string tags;
		public string dynamic_props;
		public int x;
		public int y;
		public bool scale;
		public bool readableOnCPU;
		internal bool isEligibleForCaching;
		internal ItemIconCacheKey cacheKey;
		internal int handle;
		public ItemIconReady callback;
	}
}
