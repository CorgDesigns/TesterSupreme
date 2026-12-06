using System.Collections.Generic;

namespace SkinStudio.Gallery;

/// <summary>
/// A sorted lightweight Gallery snapshot and the number of records that could not be listed.
/// </summary>
public sealed class GalleryListResult
{
	public IReadOnlyList<GalleryListItem> Items { get; }
	public int TotalRecordCount { get; }
	public int UnavailableCount { get; }

	public GalleryListResult( IReadOnlyList<GalleryListItem> items, int totalRecordCount, int unavailableCount )
	{
		Items = items ?? System.Array.Empty<GalleryListItem>();
		TotalRecordCount = totalRecordCount;
		UnavailableCount = unavailableCount;
	}
}
