using System.Collections.Generic;
using Sandbox;

namespace SkinStudio.Wardrobe;

/// <summary>
/// A browse-only view of one loaded native clothing resource. The native object
/// remains available for later detail presentation; this projection never wears it.
/// </summary>
public sealed class WardrobeBrowseCandidate
{
	public string Path { get; }
	public string Title { get; }
	public Clothing.ClothingCategory Category { get; }
	public WardrobeCategoryGroup CategoryGroup { get; }
	public string IconPath { get; }
	public Clothing NativeClothing { get; }

	internal WardrobeBrowseCandidate( WardrobeCatalogResource resource )
	{
		Path = resource.Path;
		NativeClothing = resource.Clothing;
		Title = resource.Clothing.Title ?? string.Empty;
		Category = resource.Clothing.Category;
		CategoryGroup = WardrobeCategoryGrouping.GetGroup( Category );
		IconPath = resource.Clothing.Icon.Path ?? string.Empty;
	}
}

/// <summary>
/// Applies the approved Build 3 browse eligibility boundary to loaded native resources.
/// Per-reason counts overlap when an item fails more than one rule.
/// </summary>
public sealed class WardrobeCatalogProjectionResult
{
	public IReadOnlyList<WardrobeBrowseCandidate> EligibleItems { get; }
	public int LoadedResourceCount { get; }
	public int EligibleCount => EligibleItems.Count;
	public int ExcludedResourceCount { get; }
	public int NotClothingTypeCount { get; }
	public int MissingHumanModelCount { get; }
	public int SteamInventoryResourceCount { get; }
	public int PermissionDeniedCount { get; }
	public int PermissionCheckFailureCount { get; }
	public int EnumeratedPathCount { get; }
	public int InvalidPathCount { get; }
	public int DuplicatePathCount { get; }
	public int LoadFailureCount { get; }

	internal WardrobeCatalogProjectionResult(
		List<WardrobeBrowseCandidate> eligibleItems,
		int loadedResourceCount,
		int excludedResourceCount,
		int notClothingTypeCount,
		int missingHumanModelCount,
		int steamInventoryResourceCount,
		int permissionDeniedCount,
		int permissionCheckFailureCount,
		WardrobeCatalogLoadResult loadResult )
	{
		EligibleItems = eligibleItems.AsReadOnly();
		LoadedResourceCount = loadedResourceCount;
		ExcludedResourceCount = excludedResourceCount;
		NotClothingTypeCount = notClothingTypeCount;
		MissingHumanModelCount = missingHumanModelCount;
		SteamInventoryResourceCount = steamInventoryResourceCount;
		PermissionDeniedCount = permissionDeniedCount;
		PermissionCheckFailureCount = permissionCheckFailureCount;
		EnumeratedPathCount = loadResult.EnumeratedPathCount;
		InvalidPathCount = loadResult.InvalidPathCount;
		DuplicatePathCount = loadResult.DuplicatePathCount;
		LoadFailureCount = loadResult.LoadFailureCount;
	}
}

public static class WardrobeCatalogProjector
{
	/// <summary>
	/// Includes only native garment resources with a Human model, no Steam inventory
	/// definition, and a successful current-user permission check. Reason counts are
	/// independent and may overlap; ExcludedResourceCount counts each excluded resource once.
	/// </summary>
	public static WardrobeCatalogProjectionResult Project( WardrobeCatalogLoadResult loadResult )
	{
		var eligibleItems = new List<WardrobeBrowseCandidate>();
		var excludedResourceCount = 0;
		var notClothingTypeCount = 0;
		var missingHumanModelCount = 0;
		var steamInventoryResourceCount = 0;
		var permissionDeniedCount = 0;
		var permissionCheckFailureCount = 0;

		foreach ( var resource in loadResult.LoadedResources )
		{
			var clothing = resource.Clothing;
			var excluded = false;

			if ( clothing.Type != Clothing.ClothingType.Clothing )
			{
				notClothingTypeCount++;
				excluded = true;
			}

			if ( clothing.HumanAltModel is null && clothing.HumanAltFemaleModel is null )
			{
				missingHumanModelCount++;
				excluded = true;
			}

			if ( HasNonDefaultValue( clothing.SteamItemDefinitionId ) )
			{
				steamInventoryResourceCount++;
				excluded = true;
			}

			try
			{
				if ( !clothing.HasPermissions() )
				{
					permissionDeniedCount++;
					excluded = true;
				}
			}
			catch ( System.Exception )
			{
				permissionCheckFailureCount++;
				excluded = true;
			}

			if ( excluded )
			{
				excludedResourceCount++;
				continue;
			}

			eligibleItems.Add( new WardrobeBrowseCandidate( resource ) );
		}

		return new WardrobeCatalogProjectionResult(
			eligibleItems,
			loadResult.LoadedResources.Count,
			excludedResourceCount,
			notClothingTypeCount,
			missingHumanModelCount,
			steamInventoryResourceCount,
			permissionDeniedCount,
			permissionCheckFailureCount,
			loadResult );
	}

	private static bool HasNonDefaultValue<TValue>( TValue value )
		=> !EqualityComparer<TValue>.Default.Equals( value, default );
}
