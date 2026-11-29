using System;
using System.Collections.Generic;
using Sandbox;

namespace SkinStudio.Wardrobe;

/// <summary>
/// Player-facing group for a native clothing category. All is a filter option;
/// it is never assigned to an individual clothing item.
/// </summary>
public enum WardrobeCategoryGroup
{
	All,
	Head,
	Tops,
	Bottoms,
	FullOutfit,
	Footwear,
	Accessories,
	Underwear,
	Other
}

/// <summary>
/// Maps native S&amp;Box categories into the approved SkinStudio browse groups.
/// New or unrecognized native values remain visible in Other.
/// </summary>
public static class WardrobeCategoryGrouping
{
	private static readonly IReadOnlyList<WardrobeCategoryGroup> _catalogGroups = Array.AsReadOnly( new[]
	{
		WardrobeCategoryGroup.Head,
		WardrobeCategoryGroup.Tops,
		WardrobeCategoryGroup.Bottoms,
		WardrobeCategoryGroup.FullOutfit,
		WardrobeCategoryGroup.Footwear,
		WardrobeCategoryGroup.Accessories,
		WardrobeCategoryGroup.Underwear,
		WardrobeCategoryGroup.Other
	} );

	private static readonly IReadOnlyList<WardrobeCategoryGroup> _filterOptions = Array.AsReadOnly( new[]
	{
		WardrobeCategoryGroup.All,
		WardrobeCategoryGroup.Head,
		WardrobeCategoryGroup.Tops,
		WardrobeCategoryGroup.Bottoms,
		WardrobeCategoryGroup.FullOutfit,
		WardrobeCategoryGroup.Footwear,
		WardrobeCategoryGroup.Accessories,
		WardrobeCategoryGroup.Underwear,
		WardrobeCategoryGroup.Other
	} );

	/// <summary>Groups assigned to candidates, excluding the All filter option.</summary>
	public static IReadOnlyList<WardrobeCategoryGroup> CatalogGroups => _catalogGroups;

	/// <summary>Player-facing filter options in the approved display order.</summary>
	public static IReadOnlyList<WardrobeCategoryGroup> FilterOptions => _filterOptions;

	public static string GetLabel( WardrobeCategoryGroup group ) => group switch
	{
		WardrobeCategoryGroup.All => "All",
		WardrobeCategoryGroup.Head => "Head",
		WardrobeCategoryGroup.Tops => "Tops",
		WardrobeCategoryGroup.Bottoms => "Bottoms",
		WardrobeCategoryGroup.FullOutfit => "Full outfit",
		WardrobeCategoryGroup.Footwear => "Footwear",
		WardrobeCategoryGroup.Accessories => "Accessories",
		WardrobeCategoryGroup.Underwear => "Underwear",
		_ => "Other"
	};

	public static WardrobeCategoryGroup GetGroup( Clothing.ClothingCategory category )
	{
		return category switch
		{
			Clothing.ClothingCategory.Hair or
			Clothing.ClothingCategory.HairLong or
			Clothing.ClothingCategory.HairMedium or
			Clothing.ClothingCategory.HairShort or
			Clothing.ClothingCategory.HairSpecial or
			Clothing.ClothingCategory.HairUpdo or
			Clothing.ClothingCategory.FacialHairBeard or
			Clothing.ClothingCategory.FacialHairGoatee or
			Clothing.ClothingCategory.FacialHairMustache or
			Clothing.ClothingCategory.FacialHairSideburns or
			Clothing.ClothingCategory.FacialHairStubble or
			Clothing.ClothingCategory.Eyebrows or
			Clothing.ClothingCategory.Eyelashes or
			Clothing.ClothingCategory.Eyes or
			Clothing.ClothingCategory.Facial or
			Clothing.ClothingCategory.Eyewear or
			Clothing.ClothingCategory.GlassesEye or
			Clothing.ClothingCategory.GlassesSpecial or
			Clothing.ClothingCategory.GlassesSun or
			Clothing.ClothingCategory.Hat or
			Clothing.ClothingCategory.HatBeanie or
			Clothing.ClothingCategory.HatCap or
			Clothing.ClothingCategory.HatCostume or
			Clothing.ClothingCategory.HatFormal or
			Clothing.ClothingCategory.HatSpecial or
			Clothing.ClothingCategory.HatUniform or
			Clothing.ClothingCategory.HeadBand or
			Clothing.ClothingCategory.HeadJewel or
			Clothing.ClothingCategory.HeadSpecial or
			Clothing.ClothingCategory.HeadTech or
			Clothing.ClothingCategory.Headwear => WardrobeCategoryGroup.Head,

			Clothing.ClothingCategory.Cardigan or
			Clothing.ClothingCategory.Coat or
			Clothing.ClothingCategory.Gilet or
			Clothing.ClothingCategory.Hoodie or
			Clothing.ClothingCategory.Jacket or
			Clothing.ClothingCategory.Knitwear or
			Clothing.ClothingCategory.Shirt or
			Clothing.ClothingCategory.Sweatshirt or
			Clothing.ClothingCategory.Tops or
			Clothing.ClothingCategory.TShirt or
			Clothing.ClothingCategory.Vest => WardrobeCategoryGroup.Tops,

			Clothing.ClothingCategory.Bottoms or
			Clothing.ClothingCategory.Jeans or
			Clothing.ClothingCategory.Shorts or
			Clothing.ClothingCategory.Skirt or
			Clothing.ClothingCategory.Trousers => WardrobeCategoryGroup.Bottoms,

			Clothing.ClothingCategory.Costume or
			Clothing.ClothingCategory.Dress or
			Clothing.ClothingCategory.Fullbody or
			Clothing.ClothingCategory.Suit or
			Clothing.ClothingCategory.Uniform => WardrobeCategoryGroup.FullOutfit,

			Clothing.ClothingCategory.Boots or
			Clothing.ClothingCategory.Footwear or
			Clothing.ClothingCategory.Heels or
			Clothing.ClothingCategory.Sandals or
			Clothing.ClothingCategory.Shoes or
			Clothing.ClothingCategory.Slippers or
			Clothing.ClothingCategory.Socks or
			Clothing.ClothingCategory.Trainers => WardrobeCategoryGroup.Footwear,

			Clothing.ClothingCategory.EarringDangle or
			Clothing.ClothingCategory.EarringSpecial or
			Clothing.ClothingCategory.EarringStud or
			Clothing.ClothingCategory.Gloves or
			Clothing.ClothingCategory.NecklaceChain or
			Clothing.ClothingCategory.NecklacePendant or
			Clothing.ClothingCategory.NecklaceSpecial or
			Clothing.ClothingCategory.PierceEyebrow or
			Clothing.ClothingCategory.PierceNose or
			Clothing.ClothingCategory.PierceSpecial or
			Clothing.ClothingCategory.Piercing or
			Clothing.ClothingCategory.Ring or
			Clothing.ClothingCategory.WristBand or
			Clothing.ClothingCategory.WristJewel or
			Clothing.ClothingCategory.WristSpecial or
			Clothing.ClothingCategory.WristWatch or
			Clothing.ClothingCategory.Wristwear => WardrobeCategoryGroup.Accessories,

			Clothing.ClothingCategory.Bra or
			Clothing.ClothingCategory.Underpants or
			Clothing.ClothingCategory.Underwear => WardrobeCategoryGroup.Underwear,

			_ => WardrobeCategoryGroup.Other
		};
	}
}
