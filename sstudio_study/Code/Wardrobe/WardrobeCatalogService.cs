using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Sandbox;

namespace SkinStudio.Wardrobe;

public sealed class WardrobeCatalogResource
{
	public string Path { get; }
	public Clothing Clothing { get; }

	internal WardrobeCatalogResource( string path, Clothing clothing )
	{
		Path = path;
		Clothing = clothing;
	}
}

public sealed class WardrobeCatalogFailure
{
	public string Path { get; }
	public string Reason { get; }

	internal WardrobeCatalogFailure( string path, string reason )
	{
		Path = path;
		Reason = reason;
	}
}

public sealed class WardrobeCatalogLoadResult
{
	public int EnumeratedPathCount { get; }
	public int InvalidPathCount { get; }
	public int DuplicatePathCount { get; }
	public int CanonicalPathCount { get; }
	public int LoadFailureCount { get; }
	public IReadOnlyList<WardrobeCatalogResource> LoadedResources { get; }
	public IReadOnlyList<WardrobeCatalogFailure> Failures { get; }
	public long ElapsedMilliseconds { get; }

	internal WardrobeCatalogLoadResult(
		int enumeratedPathCount,
		int invalidPathCount,
		int duplicatePathCount,
		int canonicalPathCount,
		int loadFailureCount,
		List<WardrobeCatalogResource> loadedResources,
		List<WardrobeCatalogFailure> failures,
		long elapsedMilliseconds )
	{
		EnumeratedPathCount = enumeratedPathCount;
		InvalidPathCount = invalidPathCount;
		DuplicatePathCount = duplicatePathCount;
		CanonicalPathCount = canonicalPathCount;
		LoadFailureCount = loadFailureCount;
		LoadedResources = loadedResources.AsReadOnly();
		Failures = failures.AsReadOnly();
		ElapsedMilliseconds = elapsedMilliseconds;
	}
}

/// <summary>
/// Discovers native Citizen clothing resources and loads them one at a time.
/// This type has no UI or scene ownership.
/// </summary>
public sealed class WardrobeCatalogService
{
	public const string SearchRoot = "models/citizen_clothes";

	public async Task<WardrobeCatalogLoadResult> LoadAsync( CancellationToken cancellationToken = default )
	{
		cancellationToken.ThrowIfCancellationRequested();

		var stopwatch = Stopwatch.StartNew();
		var loadedResources = new List<WardrobeCatalogResource>();
		var failures = new List<WardrobeCatalogFailure>();
		var paths = new List<string>();
		var seenPaths = new HashSet<string>( StringComparer.OrdinalIgnoreCase );
		var enumeratedPathCount = 0;
		var invalidPathCount = 0;
		var duplicatePathCount = 0;
		var loadFailureCount = 0;

		foreach ( var relativePath in FileSystem.Mounted.FindFile( SearchRoot, "*.clothing", true ) )
		{
			cancellationToken.ThrowIfCancellationRequested();
			enumeratedPathCount++;

			if ( !TryCreateFullPath( relativePath, out var fullPath ) )
			{
				invalidPathCount++;
				failures.Add( new WardrobeCatalogFailure( relativePath ?? string.Empty, "Path was empty or escaped the mounted search root." ) );
				continue;
			}

			if ( seenPaths.Add( fullPath ) )
				paths.Add( fullPath );
			else
				duplicatePathCount++;
		}

		paths.Sort( ComparePaths );
		var canonicalPathCount = paths.Count;
		cancellationToken.ThrowIfCancellationRequested();

		foreach ( var path in paths )
		{
			cancellationToken.ThrowIfCancellationRequested();

			try
			{
				var clothing = await ResourceLibrary.LoadAsync<Clothing>( path );
				cancellationToken.ThrowIfCancellationRequested();

				if ( clothing is null )
				{
					loadFailureCount++;
					failures.Add( new WardrobeCatalogFailure( path, "ResourceLibrary returned null." ) );
					continue;
				}

				loadedResources.Add( new WardrobeCatalogResource( path, clothing ) );
			}
			catch ( OperationCanceledException ) when ( cancellationToken.IsCancellationRequested )
			{
				throw;
			}
			catch ( Exception exception )
			{
				cancellationToken.ThrowIfCancellationRequested();
				loadFailureCount++;
				failures.Add( new WardrobeCatalogFailure( path, exception.GetType().Name ) );
			}
		}

		cancellationToken.ThrowIfCancellationRequested();
		stopwatch.Stop();
		return new WardrobeCatalogLoadResult(
			enumeratedPathCount,
			invalidPathCount,
			duplicatePathCount,
			canonicalPathCount,
			loadFailureCount,
			loadedResources,
			failures,
			stopwatch.ElapsedMilliseconds );
	}

	private static bool TryCreateFullPath( string relativePath, out string fullPath )
	{
		fullPath = null;
		if ( string.IsNullOrWhiteSpace( relativePath ) )
			return false;

		var normalized = relativePath.Replace( '\\', '/' ).Trim();
		while ( normalized.StartsWith( "/", StringComparison.Ordinal ) )
			normalized = normalized.Substring( 1 );

		var segments = normalized.Split( '/' );
		if ( segments.Length == 0 || segments.Any( segment => string.IsNullOrWhiteSpace( segment ) || segment == "." || segment == ".." ) )
			return false;

		fullPath = $"{SearchRoot}/{normalized}";
		return fullPath.StartsWith( SearchRoot + "/", StringComparison.OrdinalIgnoreCase );
	}

	private static int ComparePaths( string left, string right )
	{
		var comparison = StringComparer.OrdinalIgnoreCase.Compare( left, right );
		return comparison != 0 ? comparison : StringComparer.Ordinal.Compare( left, right );
	}
}
