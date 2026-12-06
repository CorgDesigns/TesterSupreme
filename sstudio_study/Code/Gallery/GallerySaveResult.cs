namespace SkinStudio.Gallery;

/// <summary>
/// Describes whether a local Gallery save committed and whether a partial entry needs recovery.
/// </summary>
public sealed class GallerySaveResult
{
	public bool Succeeded { get; }
	public string EntryId { get; }
	public string ErrorMessage { get; }
	public string RecoveryEntryId { get; }

	private GallerySaveResult( bool succeeded, string entryId, string errorMessage, string recoveryEntryId )
	{
		Succeeded = succeeded;
		EntryId = entryId ?? string.Empty;
		ErrorMessage = errorMessage ?? string.Empty;
		RecoveryEntryId = recoveryEntryId ?? string.Empty;
	}

	public static GallerySaveResult Success( string entryId )
		=> new( true, entryId, string.Empty, string.Empty );

	public static GallerySaveResult Failure( string message, string recoveryEntryId = null )
		=> new( false, string.Empty, message, recoveryEntryId );
}
