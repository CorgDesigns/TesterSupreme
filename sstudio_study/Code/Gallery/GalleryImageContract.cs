using System;

namespace SkinStudio.Gallery;

/// <summary>
/// Shared on-disk format and size bounds for locally saved Studio pictures.
/// </summary>
public static class GalleryImageContract
{
	public const string StorageType = "skinstudiophoto";
	public const string OriginalFileName = "picture.png";
	public const string ManifestFileName = "picture.json";
	public const string CompletionFileName = "complete.flag";
	public const string ExportDirectoryName = "gallery_exports";
	public const string FormatId = "skinstudio.picture";
	public const int SchemaVersion = 1;
	public const string StudioSource = "studio";
	public const string SceneSource = "scene";
	public const string StudioTitle = "Studio capture";
	public const int MaximumWidth = 1920;
	public const int MaximumHeight = 1080;
	public const long MaximumPixelCount = 1920L * 1080L;
	public const int MaximumPngBytes = 16 * 1024 * 1024;
	public const int ThumbnailMaximumEdge = 256;

	private static readonly byte[] PngSignature = { 137, 80, 78, 71, 13, 10, 26, 10 };

	public static bool IsWithinCaptureLimits( int width, int height )
	{
		return width > 0
			&& height > 0
			&& width <= MaximumWidth
			&& height <= MaximumHeight
			&& (long)width * height <= MaximumPixelCount;
	}

	public static bool TryGetPngDimensions( byte[] png, out int width, out int height )
	{
		width = 0;
		height = 0;

		if ( png is null || png.Length < 24 )
			return false;

		for ( var index = 0; index < PngSignature.Length; index++ )
		{
			if ( png[index] != PngSignature[index] )
				return false;
		}

		if ( ReadBigEndianInt32( png, 8 ) != 13
			|| png[12] != (byte)'I'
			|| png[13] != (byte)'H'
			|| png[14] != (byte)'D'
			|| png[15] != (byte)'R' )
			return false;

		width = ReadBigEndianInt32( png, 16 );
		height = ReadBigEndianInt32( png, 20 );
		return IsWithinCaptureLimits( width, height );
	}

	private static int ReadBigEndianInt32( byte[] bytes, int offset )
	{
		return (bytes[offset] << 24)
			| (bytes[offset + 1] << 16)
			| (bytes[offset + 2] << 8)
			| bytes[offset + 3];
	}
}
