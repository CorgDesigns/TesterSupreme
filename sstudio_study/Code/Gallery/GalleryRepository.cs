using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Sandbox;

namespace SkinStudio.Gallery;

/// <summary>
/// Writes complete, private Gallery image records to local S&Box Storage.
/// </summary>
public sealed class GalleryRepository
{
	private const string CompletionMarker = "SkinStudioGalleryRecordV1";

	/// <summary>
	/// Reads only the completion marker and manifest. Original PNG bytes and native thumbnails remain lazy.
	/// </summary>
	public GalleryListResult LoadCompleteItems()
	{
		var entries = Storage.GetAll( GalleryImageContract.StorageType ).ToArray();
		var items = new List<GalleryListItem>( entries.Length );
		var unavailableCount = 0;
		var completionMarker = Encoding.UTF8.GetBytes( CompletionMarker );

		foreach ( var entry in entries )
		{
			try
			{
				if ( entry is null || entry.Type != GalleryImageContract.StorageType || string.IsNullOrWhiteSpace( entry.Id ) )
				{
					unavailableCount++;
					continue;
				}

				var storedMarker = entry.Files.ReadAllBytes( GalleryImageContract.CompletionFileName );
				if ( storedMarker.Length != completionMarker.Length || !storedMarker.SequenceEqual( completionMarker ) )
				{
					unavailableCount++;
					continue;
				}

				var manifest = Json.Deserialize<GalleryImageManifest>( entry.Files.ReadAllText( GalleryImageContract.ManifestFileName ) );
				if ( manifest is null
					|| manifest.Format != GalleryImageContract.FormatId
					|| manifest.SchemaVersion != GalleryImageContract.SchemaVersion
					|| (manifest.Source != GalleryImageContract.StudioSource && manifest.Source != GalleryImageContract.SceneSource)
					|| !GalleryImageContract.IsWithinCaptureLimits( manifest.Width, manifest.Height )
					|| manifest.PngByteLength <= 0
					|| manifest.PngByteLength > GalleryImageContract.MaximumPngBytes
					|| !DateTimeOffset.TryParse( manifest.CreatedUtc, CultureInfo.InvariantCulture,
						DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var createdUtc ) )
				{
					unavailableCount++;
					continue;
				}

				items.Add( new GalleryListItem( entry, manifest, createdUtc ) );
			}
			catch
			{
				unavailableCount++;
			}
		}

		var sortedItems = items
			.OrderByDescending( item => item.CreatedUtc )
			.ThenBy( item => item.EntryId, StringComparer.Ordinal )
			.ToArray();

		return new GalleryListResult( sortedItems, entries.Length, unavailableCount );
	}

	/// <summary>
	/// Reads and validates the exact original PNG for an item selected for detail view.
	/// This must not be called while enumerating the Gallery list.
	/// </summary>
	public byte[] ReadOriginalPng( GalleryListItem item )
	{
		if ( item?.Entry is null
			|| item.Entry.Type != GalleryImageContract.StorageType
			|| string.IsNullOrWhiteSpace( item.EntryId )
			|| !string.Equals( item.Entry.Id, item.EntryId, StringComparison.Ordinal ) )
			throw new InvalidOperationException( "The selected Gallery record is unavailable." );

		var storedPng = item.Entry.Files.ReadAllBytes( GalleryImageContract.OriginalFileName );
		if ( storedPng.Length <= 0 || storedPng.Length > GalleryImageContract.MaximumPngBytes )
			throw new InvalidOperationException( "The saved PNG is empty or exceeds the Gallery image limit." );

		var png = storedPng.ToArray();
		if ( png.Length != item.PngByteLength
			|| !GalleryImageContract.TryGetPngDimensions( png, out var width, out var height )
			|| width != item.Width
			|| height != item.Height )
			throw new InvalidOperationException( "The saved PNG does not match its Gallery metadata." );

		return png;
	}

	/// <summary>
	/// Permanently deletes the exact selected local Gallery record.
	/// </summary>
	public void Delete( GalleryListItem item )
	{
		if ( item?.Entry is null
			|| string.IsNullOrWhiteSpace( item.EntryId )
			|| item.Entry.Type != GalleryImageContract.StorageType
			|| !string.Equals( item.Entry.Id, item.EntryId, StringComparison.Ordinal ) )
			throw new InvalidOperationException( "The selected Gallery record is unavailable." );

		var entry = Storage.GetAll( GalleryImageContract.StorageType )
			.FirstOrDefault( candidate => candidate is not null
				&& candidate.Type == GalleryImageContract.StorageType
				&& string.Equals( candidate.Id, item.EntryId, StringComparison.Ordinal ) );

		if ( entry is null )
			throw new InvalidOperationException( "The selected Gallery record no longer exists." );

		entry.Delete();

		if ( Storage.GetAll( GalleryImageContract.StorageType ).Any( candidate => candidate is not null
			&& candidate.Type == GalleryImageContract.StorageType
			&& string.Equals( candidate.Id, item.EntryId, StringComparison.Ordinal ) ) )
			throw new InvalidOperationException( "The selected Gallery record could not be confirmed deleted." );
	}

	/// <summary>
	/// Copies the validated stored original to a new, collision-safe file in FileSystem.Data.
	/// Existing exports are never opened for overwrite.
	/// </summary>
	public GalleryExportResult ExportOriginalPng( GalleryListItem item )
	{
		byte[] originalPng;
		try
		{
			originalPng = ReadOriginalPng( item );
		}
		catch
		{
			return GalleryExportResult.Failure( "The saved Gallery picture could not be read for export." );
		}

		Bitmap decodedBitmap = null;
		try
		{
			decodedBitmap = Bitmap.CreateFromBytes( originalPng );
			if ( decodedBitmap is null || !decodedBitmap.IsValid
				|| decodedBitmap.Width != item.Width || decodedBitmap.Height != item.Height )
				return GalleryExportResult.Failure( "The saved Gallery picture could not be decoded for export." );
		}
		catch
		{
			return GalleryExportResult.Failure( "The saved Gallery picture could not be decoded for export." );
		}
		finally
		{
			decodedBitmap?.Dispose();
		}

		var data = FileSystem.Data;
		if ( data is null || !data.IsValid )
			return GalleryExportResult.Failure( "The game-data filesystem is unavailable. The saved Gallery picture remains intact." );

		if ( data.IsReadOnly )
			return GalleryExportResult.Failure( "The game-data folder is read-only. The saved Gallery picture remains intact." );

		var exportPath = string.Empty;
		Stream exportStream = null;
		var ownsExportPath = false;
		try
		{
			data.CreateDirectory( GalleryImageContract.ExportDirectoryName );
			if ( !data.DirectoryExists( GalleryImageContract.ExportDirectoryName ) )
				throw new IOException( "The Gallery export directory could not be created." );

			var timestamp = item.CreatedUtc.ToUniversalTime().ToString( "yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture );
			var baseName = $"SkinStudio_{timestamp}_{Guid.NewGuid():N}";
			for ( var collision = 0; collision < 1000; collision++ )
			{
				var suffix = collision == 0 ? string.Empty : $"_{collision + 1}";
				var candidate = $"{GalleryImageContract.ExportDirectoryName}/{baseName}{suffix}.png";
				if ( data.FileExists( candidate ) )
					continue;

				try
				{
					exportStream = data.OpenWrite( candidate, FileMode.CreateNew );
				}
				catch ( IOException ) when ( data.FileExists( candidate ) )
				{
					continue;
				}

				if ( exportStream is null )
					throw new IOException( "The Gallery export file could not be opened." );

				exportPath = candidate;
				ownsExportPath = true;
				break;
			}

			if ( !ownsExportPath || exportStream is null )
				throw new IOException( "A unique Gallery export filename could not be reserved." );

			using ( exportStream )
			{
				exportStream.Write( originalPng, 0, originalPng.Length );
				exportStream.Flush();
			}
			exportStream = null;

			if ( !data.FileExists( exportPath ) )
				throw new IOException( "The exported PNG was not found after writing." );

			var exportedPng = data.ReadAllBytes( exportPath );
			if ( exportedPng.Length != originalPng.Length || !exportedPng.SequenceEqual( originalPng ) )
				throw new IOException( "The exported PNG failed exact byte verification." );

			var physicalPath = data.GetFullPath( exportPath );
			if ( string.IsNullOrWhiteSpace( physicalPath ) )
				throw new IOException( "The exported PNG physical path could not be resolved." );

			return GalleryExportResult.Success( exportPath, physicalPath, exportedPng.Length );
		}
		catch ( Exception exception )
		{
			try
			{
				exportStream?.Dispose();
			}
			catch
			{
			}

			var partialFileRemains = false;
			if ( ownsExportPath && !string.IsNullOrWhiteSpace( exportPath ) )
			{
				try
				{
					if ( data.FileExists( exportPath ) )
						data.DeleteFile( exportPath );
				}
				catch
				{
					partialFileRemains = true;
				}
			}

			var message = partialFileRemains
				? $"The PNG export failed and a partial file may remain at {data.GetFullPath( exportPath ) ?? exportPath}. The saved Gallery picture remains intact."
				: $"The PNG export could not be completed ({exception.GetType().Name}). The saved Gallery picture remains intact.";
			return GalleryExportResult.Failure( message );
		}
	}

	public GallerySaveResult SaveStudioCapture( byte[] png, int expectedWidth, int expectedHeight )
	{
		if ( png is null || png.Length == 0 )
			return GallerySaveResult.Failure( "The captured PNG is empty." );

		if ( png.Length > GalleryImageContract.MaximumPngBytes )
			return GallerySaveResult.Failure( "The captured PNG exceeds the 16 MiB image limit." );

		if ( !GalleryImageContract.TryGetPngDimensions( png, out var pngWidth, out var pngHeight ) )
			return GallerySaveResult.Failure( "The captured image is not a supported PNG within the Gallery size limits." );

		if ( pngWidth != expectedWidth || pngHeight != expectedHeight )
			return GallerySaveResult.Failure( "The captured PNG dimensions do not match the displayed capture." );

		Bitmap sourceBitmap = null;
		Bitmap thumbnailBitmap = null;
		Storage.Entry createdEntry = null;

		try
		{
			sourceBitmap = Bitmap.CreateFromBytes( png );
			if ( sourceBitmap is null || !sourceBitmap.IsValid )
				return GallerySaveResult.Failure( "The captured PNG could not be decoded." );

			if ( sourceBitmap.Width != pngWidth || sourceBitmap.Height != pngHeight )
				return GallerySaveResult.Failure( "The decoded PNG dimensions do not match its header." );

			var longestEdge = Math.Max( pngWidth, pngHeight );
			if ( longestEdge > GalleryImageContract.ThumbnailMaximumEdge )
			{
				var scale = (double)GalleryImageContract.ThumbnailMaximumEdge / longestEdge;
				var thumbnailWidth = Math.Max( 1, (int)Math.Round( pngWidth * scale ) );
				var thumbnailHeight = Math.Max( 1, (int)Math.Round( pngHeight * scale ) );
				thumbnailBitmap = sourceBitmap.Resize( thumbnailWidth, thumbnailHeight, true );
			}
			else
			{
				thumbnailBitmap = sourceBitmap;
			}

			if ( thumbnailBitmap is null || !thumbnailBitmap.IsValid )
				return GallerySaveResult.Failure( "The Gallery thumbnail could not be generated." );

			if ( thumbnailBitmap.Width > GalleryImageContract.ThumbnailMaximumEdge
				|| thumbnailBitmap.Height > GalleryImageContract.ThumbnailMaximumEdge )
				return GallerySaveResult.Failure( "The generated thumbnail exceeds its size limit." );

			createdEntry = Storage.CreateEntry( GalleryImageContract.StorageType );
			if ( createdEntry is null )
				return GallerySaveResult.Failure( "Local Gallery storage did not create an entry." );

			if ( string.IsNullOrWhiteSpace( createdEntry.Id ) )
				return CleanupAndFail( createdEntry, "Local Gallery storage created an entry without an ID." );

			if ( createdEntry.Files.IsReadOnly )
				return CleanupAndFail( createdEntry, "Local Gallery storage is read-only." );

			var manifest = new GalleryImageManifest
			{
				CreatedUtc = DateTimeOffset.UtcNow.ToString( "O", CultureInfo.InvariantCulture ),
				Width = pngWidth,
				Height = pngHeight,
				PngByteLength = png.Length
			};
			var manifestBytes = Encoding.UTF8.GetBytes( Json.Serialize( manifest ) );
			var markerBytes = Encoding.UTF8.GetBytes( CompletionMarker );

			createdEntry.Files.WriteAllBytes( GalleryImageContract.OriginalFileName, png );
			createdEntry.Files.WriteAllBytes( GalleryImageContract.ManifestFileName, manifestBytes );
			createdEntry.SetThumbnail( thumbnailBitmap );

			var storedPng = createdEntry.Files.ReadAllBytes( GalleryImageContract.OriginalFileName );
			if ( storedPng.Length != png.Length || !storedPng.SequenceEqual( png ) )
				throw new InvalidOperationException( "The saved PNG did not pass exact byte readback." );

			var storedManifestText = createdEntry.Files.ReadAllText( GalleryImageContract.ManifestFileName );
			var storedManifest = Json.Deserialize<GalleryImageManifest>( storedManifestText );
			if ( storedManifest is null
				|| storedManifest.Format != GalleryImageContract.FormatId
				|| storedManifest.SchemaVersion != GalleryImageContract.SchemaVersion
				|| storedManifest.Source != GalleryImageContract.StudioSource
				|| storedManifest.Width != pngWidth
				|| storedManifest.Height != pngHeight
				|| storedManifest.PngByteLength != png.Length )
				throw new InvalidOperationException( "The saved Gallery manifest failed validation." );

			var storedThumbnail = createdEntry.Thumbnail;
			if ( storedThumbnail is null || !storedThumbnail.IsValid
				|| storedThumbnail.Width > GalleryImageContract.ThumbnailMaximumEdge
				|| storedThumbnail.Height > GalleryImageContract.ThumbnailMaximumEdge )
				throw new InvalidOperationException( "The saved Gallery thumbnail failed validation." );

			createdEntry.Files.WriteAllBytes( GalleryImageContract.CompletionFileName, markerBytes );
			var storedMarker = createdEntry.Files.ReadAllBytes( GalleryImageContract.CompletionFileName );
			if ( storedMarker.Length != markerBytes.Length || !storedMarker.SequenceEqual( markerBytes ) )
				throw new InvalidOperationException( "The Gallery completion marker failed readback." );

			var entryId = createdEntry.Id;
			createdEntry = null;
			return GallerySaveResult.Success( entryId );
		}
		catch ( Exception exception )
		{
			var entryId = createdEntry?.Id ?? string.Empty;
			if ( createdEntry is not null )
			{
				try
				{
					createdEntry.Delete();
					createdEntry = null;
				}
				catch ( Exception cleanupException )
				{
					return GallerySaveResult.Failure(
						$"The Gallery save failed and its partial entry could not be removed ({cleanupException.GetType().Name}).",
						entryId );
				}
			}

			return GallerySaveResult.Failure( $"The Gallery save failed ({exception.GetType().Name})." );
		}
		finally
		{
			if ( thumbnailBitmap is not null && !ReferenceEquals( thumbnailBitmap, sourceBitmap ) )
				thumbnailBitmap.Dispose();
			sourceBitmap?.Dispose();
		}
	}

	private static GallerySaveResult CleanupAndFail( Storage.Entry entry, string message )
	{
		try
		{
			entry.Delete();
			return GallerySaveResult.Failure( message );
		}
		catch ( Exception cleanupException )
		{
			return GallerySaveResult.Failure(
				$"{message} The empty Gallery entry could not be removed ({cleanupException.GetType().Name}).",
				entry.Id );
		}
	}
}
