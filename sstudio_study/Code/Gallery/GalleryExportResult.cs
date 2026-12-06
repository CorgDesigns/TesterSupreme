namespace SkinStudio.Gallery;

/// <summary>
/// Describes a verified copy of a saved Gallery PNG in the local game-data filesystem.
/// </summary>
public sealed class GalleryExportResult
{
	public bool Succeeded { get; }
	public string RelativePath { get; }
	public string PhysicalPath { get; }
	public int ByteLength { get; }
	public string ErrorMessage { get; }

	private GalleryExportResult( bool succeeded, string relativePath, string physicalPath, int byteLength, string errorMessage )
	{
		Succeeded = succeeded;
		RelativePath = relativePath ?? string.Empty;
		PhysicalPath = physicalPath ?? string.Empty;
		ByteLength = byteLength;
		ErrorMessage = errorMessage ?? string.Empty;
	}

	public static GalleryExportResult Success( string relativePath, string physicalPath, int byteLength )
		=> new( true, relativePath, physicalPath, byteLength, string.Empty );

	public static GalleryExportResult Failure( string message )
		=> new( false, string.Empty, string.Empty, 0, message );
}
