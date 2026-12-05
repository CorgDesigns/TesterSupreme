using System;
using System.Threading.Tasks;
using Sandbox;
using SkinStudio.Wardrobe;

namespace Sandbox.UI;

/// <summary>
/// Owns the isolated preview scene embedded in the Studio shell.
/// </summary>
public sealed class CharacterPreviewHost : Panel
{
	private const string HumanModelPath = "models/citizen_human/human.vmdl";
	private const string HumanIdleParameterName = "special_idle_states";
	private const string StandardIdleState = "normal";
	private const string StudioIdleState = "avatar_menu";
	private const float PreviewDefaultCameraDistance = 200f;
	private const float PreviewFrameMinimumAspect = 1.1761f;
	private const float PreviewFrameIntermediateAspect = 1.24899f;
	private const float PreviewFrameMaximumAspect = 1.3817f;
	private const float PreviewFrameDistanceAtMinimumAspect = 125f;
	private const float PreviewFrameDistanceAtIntermediateAspect = 132.3f;
	private const float PreviewFrameDistanceAtMaximumAspect = 140f;
	private const float PreviewFrameTargetOffsetByModelHeight = 0.004f;
	private const float PreviewCameraVerticalFieldOfView = 25f;
	private const float OrbitDegreesPerPixel = 0.25f;
	private const float OrbitFullTurnDegrees = 360f;
	private const float PreviewWheelZoomStep = 0.12f;
	private const float PreviewMinimumDistanceByModelHeight = 0.26f;
	private const float PreviewMaximumDistanceByModelHeight = 5.1f;
	private const float PreviewZoomPanLimitByModelHeight = 0.65f;

	private readonly ScenePanel _scenePanel;
	private Panel _unavailableOverlay;
	private GameObject _humanObject;
	private SkinnedModelRenderer _humanRenderer;
	private ClothingContainer _outfitContainer;
	private Dresser _outfitDresser;
	private CameraComponent _previewCamera;
	private DirectionalLight _previewLight;
	private AmbientLight _previewAmbientLight;
	private Vector3 _characterOrbitCenter;
	private Vector3 _previewTargetPivot;
	private float _orbitYawDegrees;
	private float _cameraDistance = PreviewDefaultCameraDistance;
	private float _minimumCameraDistance = PreviewDefaultCameraDistance * 0.25f;
	private float _maximumCameraDistance = PreviewDefaultCameraDistance * 1.75f;
	private float _humanModelHeight = PreviewDefaultCameraDistance;
	private float _lastPointerX;
	private bool _isOrbiting;
	private string _appliedPreviewPoseState;
	private string _lastUnavailablePreviewPoseState;

	/// <summary>
	/// The scene owned by this host's ScenePanel. Preview objects belong here,
	/// never in the scene that contains the Studio UI.
	/// </summary>
	public Scene PreviewScene => _scenePanel.RenderScene;
	public SkinnedModelRenderer HumanRenderer => _humanRenderer;
	public CameraComponent PreviewCamera => _previewCamera;
	public DirectionalLight PreviewLight => _previewLight;
	public AmbientLight PreviewAmbientLight => _previewAmbientLight;

	/// <summary>
	/// Restores the approved default front-facing full-body preview framing.
	/// </summary>
	public void FrameCharacter()
	{
		_isOrbiting = false;
		_orbitYawDegrees = 0f;
		_cameraDistance = GetFrameCameraDistanceForCurrentAspect();
		_previewTargetPivot = _characterOrbitCenter
			- new Vector3( 0f, 0f, _humanModelHeight * PreviewFrameTargetOffsetByModelHeight );
		UpdateCameraOrbit();
	}

	/// <summary>
	/// Uses the preview host's current aspect to select the calibrated Frame distance.
	/// This is called only by FrameCharacter; it does not change startup or wheel zoom behavior.
	/// </summary>
	private float GetFrameCameraDistanceForCurrentAspect()
	{
		var previewRect = Box.Rect;
		if ( previewRect.Height <= 0f )
			return PreviewDefaultCameraDistance;

		var previewAspect = previewRect.Width / previewRect.Height;
		if ( !float.IsFinite( previewAspect ) || previewAspect <= 0f )
			return PreviewDefaultCameraDistance;

		float frameDistance;
		if ( previewAspect <= PreviewFrameIntermediateAspect )
		{
			var aspectRange = PreviewFrameIntermediateAspect - PreviewFrameMinimumAspect;
			var frameProgress = Math.Clamp(
				( previewAspect - PreviewFrameMinimumAspect ) / aspectRange,
				0f,
				1f );
			frameDistance = PreviewFrameDistanceAtMinimumAspect
				+ ( PreviewFrameDistanceAtIntermediateAspect - PreviewFrameDistanceAtMinimumAspect ) * frameProgress;
		}
		else
		{
			var aspectRange = PreviewFrameMaximumAspect - PreviewFrameIntermediateAspect;
			var frameProgress = Math.Clamp(
				( previewAspect - PreviewFrameIntermediateAspect ) / aspectRange,
				0f,
				1f );
			frameDistance = PreviewFrameDistanceAtIntermediateAspect
				+ ( PreviewFrameDistanceAtMaximumAspect - PreviewFrameDistanceAtIntermediateAspect ) * frameProgress;
		}

		return Math.Clamp( frameDistance, _minimumCameraDistance, _maximumCameraDistance );
	}

	/// <summary>
	/// Attaches this preview's Manual Dresser to the session-owned native outfit list.
	/// A replacement preview host can therefore render the same outfit without retaining old scene objects.
	/// </summary>
	public bool AttachOutfitContainer( ClothingContainer container )
	{
		if ( container is null || _humanRenderer is null || !_humanRenderer.IsValid
			|| _outfitDresser is null || !_outfitDresser.IsValid )
			return false;

		if ( ReferenceEquals( _outfitContainer, container )
			&& ReferenceEquals( _outfitDresser.Clothing, container.Clothing ) )
			return true;

		_outfitDresser.Clothing = container.Clothing;
		if ( !ReferenceEquals( _outfitDresser.Clothing, container.Clothing ) )
			return false;

		_outfitContainer = container;
		if ( !RefreshAppearance() )
		{
			_outfitContainer = null;
			return false;
		}

		if ( container.Clothing.Count > 0 )
			_outfitDresser.Apply( container );

		return true;
	}

	/// <summary>
	/// Applies the session container's appearance values to the existing Human and clothing renderers.
	/// This updates appearance only; outfit membership and clothing renderers are not rebuilt.
	/// </summary>
	public bool RefreshAppearance()
	{
		if ( _humanRenderer is null || !_humanRenderer.IsValid
			|| _outfitDresser is null || !_outfitDresser.IsValid
			|| _outfitContainer is null || _outfitContainer.Clothing is null
			|| !ReferenceEquals( _outfitDresser.Clothing, _outfitContainer.Clothing ) )
			return false;

		try
		{
			_outfitDresser.UpdateAppearance( _outfitContainer );
			return true;
		}
		catch ( Exception exception )
		{
			Log.Warning( $"SkinStudio could not update preview appearance: {exception}" );
			return false;
		}
	}

	/// <summary>
	/// Selects one of the idle-state IDs declared by the installed Human animation graph.
	/// Returns false when the renderer or parameter is unavailable.
	/// </summary>
	public bool TrySetPreviewPose( string state )
	{
		if ( _humanRenderer is null || !_humanRenderer.IsValid
			|| ( state != StandardIdleState && state != StudioIdleState ) )
			return false;

		if ( string.Equals( _appliedPreviewPoseState, state, StringComparison.Ordinal ) )
			return true;

		try
		{
			var animation = _humanRenderer.Animation;
			if ( animation.IsValid )
			{
				if ( !animation.Parameters.TrySet( HumanIdleParameterName, state ) )
				{
					if ( !string.Equals( _lastUnavailablePreviewPoseState, state, StringComparison.Ordinal ) )
						Log.Warning( $"SkinStudio could not select Human preview idle state '{state}'." );

					_lastUnavailablePreviewPoseState = state;
					return false;
				}
			}
			else
			{
				// The installed Human uses a legacy graph which is exposed only through SceneModel.AnimationGraph.
				// The AnimationAccessor remains invalid for this graph, so keep this deprecated API use narrowly scoped.
#pragma warning disable CS0618
				var legacyGraph = _humanRenderer.SceneModel?.AnimationGraph;
#pragma warning restore CS0618
				if ( legacyGraph is null || legacyGraph.IsError
					|| legacyGraph.GetParameterType( HumanIdleParameterName ) != typeof( byte ) )
				{
					if ( !string.Equals( _lastUnavailablePreviewPoseState, state, StringComparison.Ordinal ) )
						Log.Warning( $"SkinStudio could not select Human preview idle state '{state}'." );

					_lastUnavailablePreviewPoseState = state;
					return false;
				}

#pragma warning disable CS0618
				_humanRenderer.Set( HumanIdleParameterName, state );
#pragma warning restore CS0618
			}

			_appliedPreviewPoseState = state;
			_lastUnavailablePreviewPoseState = null;
			return true;
		}
		catch ( Exception exception )
		{
			if ( !string.Equals( _lastUnavailablePreviewPoseState, state, StringComparison.Ordinal ) )
				Log.Warning( $"SkinStudio could not select Human preview idle state '{state}': {exception}" );

			_lastUnavailablePreviewPoseState = state;
			return false;
		}
	}

	/// <summary>
	/// Reports membership from the shared Studio session outfit container.
	/// Candidates come from the already-loaded, eligible wardrobe projection.
	/// </summary>
	public bool IsWearing( WardrobeBrowseCandidate candidate )
	{
		return TryGetValidClothing( candidate, out var clothing ) && _outfitContainer.Has( clothing );
	}

	/// <summary>
	/// Adds and applies one already-loaded eligible wardrobe candidate.
	/// Returns false when the candidate is invalid or is already in the outfit.
	/// </summary>
	public bool TryWear( WardrobeBrowseCandidate candidate )
	{
		if ( !TryGetValidClothing( candidate, out var clothing ) || _outfitContainer.Has( clothing ) )
			return false;

		_outfitContainer.Add( clothing );
		_outfitDresser.Apply( _outfitContainer );
		return true;
	}

	/// <summary>
	/// Removes and reapplies one candidate only when it is currently worn.
	/// </summary>
	public bool TryRemove( WardrobeBrowseCandidate candidate )
	{
		if ( !TryGetValidClothing( candidate, out var clothing ) || !_outfitContainer.Has( clothing ) )
			return false;

		_outfitContainer.Toggle( clothing );
		_outfitDresser.Apply( _outfitContainer );
		return true;
	}

	/// <summary>
	/// Clears native membership and reapplies the base preview appearance.
	/// </summary>
	public async Task ResetOutfitAsync()
	{
		if ( _outfitContainer is null || _outfitDresser is null || !_outfitDresser.IsValid )
			return;

		_outfitContainer.Clothing.Clear();
		_outfitDresser.Clear();
		await _outfitDresser.Apply();
	}

	private bool TryGetValidClothing( WardrobeBrowseCandidate candidate, out Clothing clothing )
	{
		clothing = null;

		if ( candidate is null || string.IsNullOrWhiteSpace( candidate.Path ) || _outfitContainer is null
			|| _outfitDresser is null || !_outfitDresser.IsValid )
			return false;

		var nativeClothing = candidate.NativeClothing;
		if ( nativeClothing is null || !nativeClothing.IsValid || nativeClothing.IsError )
			return false;

		clothing = nativeClothing;
		return true;
	}

	public CharacterPreviewHost()
	{
		Style.Position = PositionMode.Absolute;
		Style.Left = Length.Percent( 0 );
		Style.Top = Length.Percent( 0 );
		Style.Width = Length.Percent( 100 );
		Style.Height = Length.Percent( 100 );

		_scenePanel = AddChild<ScenePanel>();
		_scenePanel.RenderOnce = false;
		_scenePanel.Style.PointerEvents = PointerEvents.None;
		_scenePanel.Style.Position = PositionMode.Absolute;
		_scenePanel.Style.Left = Length.Percent( 0 );
		_scenePanel.Style.Top = Length.Percent( 0 );
		_scenePanel.Style.Width = Length.Percent( 100 );
		_scenePanel.Style.Height = Length.Percent( 100 );

		Model humanModel;
		try
		{
			humanModel = Model.Load( HumanModelPath );
		}
		catch ( Exception )
		{
			ShowUnavailableState();
			return;
		}

		// Model.Load returns a valid error model for missing assets, so validate
		// both flags before using Bounds or creating preview objects.
		if ( humanModel is null || !humanModel.IsValid || humanModel.IsError )
		{
			ShowUnavailableState();
			return;
		}

		try
		{
			_humanObject = PreviewScene.CreateObject();
			_humanObject.Name = "SkinStudioPreviewHuman";
			_humanRenderer = _humanObject.Components.Create<SkinnedModelRenderer>();
			_humanRenderer.Model = humanModel;

			if ( !_humanRenderer.IsValid || _humanRenderer.Model is null || !_humanRenderer.Model.IsValid || _humanRenderer.Model.IsError )
			{
				_humanObject.Destroy();
				_humanObject = null;
				_humanRenderer = null;
				ShowUnavailableState();
				return;
			}
		}
		catch ( Exception )
		{
			if ( _humanObject?.IsValid == true )
				_humanObject.Destroy();

			_humanObject = null;
			_humanRenderer = null;
			ShowUnavailableState();
			return;
		}

		try
		{
			_outfitDresser = Dresser.GetOrCreate( _humanRenderer );
			_outfitDresser.Source = Dresser.ClothingSource.Manual;
			_outfitDresser.ApplyHeightScale = true;
		}
		catch ( Exception )
		{
			if ( _humanObject?.IsValid == true )
				_humanObject.Destroy();

			_humanObject = null;
			_humanRenderer = null;
			_outfitContainer = null;
			_outfitDresser = null;
			ShowUnavailableState();
			return;
		}

		var humanBounds = humanModel.Bounds;
		_characterOrbitCenter = humanBounds.Center;
		_previewTargetPivot = _characterOrbitCenter;
		var humanHeight = humanBounds.Size.z;
		if ( float.IsFinite( humanHeight ) && humanHeight > 0f )
		{
			_humanModelHeight = humanHeight;
			_minimumCameraDistance = MathF.Max( 1f, humanHeight * PreviewMinimumDistanceByModelHeight );
			_maximumCameraDistance = MathF.Max( PreviewDefaultCameraDistance, humanHeight * PreviewMaximumDistanceByModelHeight );
		}

		var modelCenter = _characterOrbitCenter;
		var cameraObject = PreviewScene.CreateObject();
		cameraObject.Name = "SkinStudioPreviewCamera";
		cameraObject.WorldPosition = modelCenter + new Vector3( _cameraDistance, 0, 0 );
		cameraObject.WorldRotation = Rotation.LookAt( _previewTargetPivot - cameraObject.WorldPosition );

		_previewCamera = cameraObject.Components.Create<CameraComponent>();
		_previewCamera.IsMainCamera = true;
		// Vertical FOV keeps the default framing stable as the preview aspect ratio changes.
		_previewCamera.FovAxis = CameraComponent.Axis.Vertical;
		_previewCamera.FieldOfView = PreviewCameraVerticalFieldOfView;
		_previewCamera.ClearFlags = ClearFlags.All;
		_previewCamera.BackgroundColor = Color.FromRgb( 0x242d32 );
		_previewCamera.EnablePostProcessing = false;

		var lightObject = PreviewScene.CreateObject();
		lightObject.Name = "SkinStudioPreviewKeyLight";
		lightObject.WorldRotation = Rotation.LookAt( new Vector3( -1, 0, 0.25f ) );
		_previewLight = lightObject.Components.Create<DirectionalLight>();
		_previewLight.LightColor = new Color( 0.94f, 0.98f, 1.0f, 1.0f );
		_previewLight.Intensity = 1.0f;
		_previewLight.Shadows = false;

		var ambientObject = PreviewScene.CreateObject();
		ambientObject.Name = "SkinStudioPreviewAmbientLight";
		_previewAmbientLight = ambientObject.Components.Create<AmbientLight>();
		_previewAmbientLight.Color = new Color( 0.18f, 0.20f, 0.22f, 1.0f );
	}

	public override void OnDeleted()
	{
		if ( _outfitDresser is not null && _outfitDresser.IsValid )
			_outfitDresser.Clear();

		_outfitContainer = null;
		_outfitDresser = null;

		base.OnDeleted();
	}

	protected override void OnMouseDown( MousePanelEvent e )
	{
		base.OnMouseDown( e );

		if ( e.MouseButton != MouseButtons.Left || _previewCamera is null || !_previewCamera.IsValid )
			return;

		_isOrbiting = true;
		_lastPointerX = MousePosition.x;
	}

	protected override void OnMouseMove( MousePanelEvent e )
	{
		base.OnMouseMove( e );

		if ( !_isOrbiting || _previewCamera is null || !_previewCamera.IsValid )
			return;

		var pointerX = MousePosition.x;
		var horizontalDelta = pointerX - _lastPointerX;
		_lastPointerX = pointerX;

		if ( MathF.Abs( horizontalDelta ) < 0.01f )
			return;

		_orbitYawDegrees = ( _orbitYawDegrees - horizontalDelta * OrbitDegreesPerPixel ) % OrbitFullTurnDegrees;
		if ( _orbitYawDegrees < 0f )
			_orbitYawDegrees += OrbitFullTurnDegrees;

		UpdateCameraOrbit();
	}

	protected override void OnMouseUp( MousePanelEvent e )
	{
		if ( e.MouseButton == MouseButtons.Left )
			_isOrbiting = false;

		base.OnMouseUp( e );
	}

	protected override void OnBlur( PanelEvent e )
	{
		// If the UI loses input focus while the button is held, do not leave orbit active.
		_isOrbiting = false;
		base.OnBlur( e );
	}

	protected override void OnMouseOut( MousePanelEvent e )
	{
		// Without mouse capture, leaving the preview ends the gesture cleanly.
		_isOrbiting = false;
		base.OnMouseOut( e );
	}

	public override void OnMouseWheel( Vector2 value )
	{
		if ( _previewCamera is null || !_previewCamera.IsValid || !float.IsFinite( value.y ) || MathF.Abs( value.y ) < 0.001f )
		{
			base.OnMouseWheel( value );
			return;
		}

		// Match the installed CitizenPreview's 0.12 wheel step, but apply it to
		// this stage's model-derived camera-distance range.
		var wheelDelta = Math.Clamp( value.y, -4f, 4f );
		var zoomScale = MathF.Pow( 1f - PreviewWheelZoomStep, wheelDelta );
		var previousDistance = _cameraDistance;
		var nextDistance = Math.Clamp( previousDistance * zoomScale, _minimumCameraDistance, _maximumCameraDistance );
		if ( MathF.Abs( nextDistance - previousDistance ) < 0.001f )
			return;

		ShiftPreviewTargetForZoom( previousDistance, nextDistance );
		_cameraDistance = nextDistance;
		UpdateCameraOrbit();
	}

	private void ShiftPreviewTargetForZoom( float previousDistance, float nextDistance )
	{
		var width = MathF.Max( Box.Rect.Width, 1f );
		var height = MathF.Max( Box.Rect.Height, 1f );
		var pointerFromCenter = MousePosition - new Vector2( width * 0.5f, height * 0.5f );
		var distanceChange = previousDistance - nextDistance;
		var worldUnitsPerPixelAtUnitDistance = 2f * MathF.Tan( PreviewCameraVerticalFieldOfView * MathF.PI / 360f ) / height;
		var cameraRotation = _previewCamera.GameObject.WorldRotation;
		var targetOffset = _previewTargetPivot - _characterOrbitCenter
			+ cameraRotation.Right * ( pointerFromCenter.x * distanceChange * worldUnitsPerPixelAtUnitDistance )
			+ cameraRotation.Up * ( -pointerFromCenter.y * distanceChange * worldUnitsPerPixelAtUnitDistance );

		// Keep pointer-anchored zoom from panning the Human completely out of view
		// when the cursor is near a stage edge.
		var maximumTargetOffset = _humanModelHeight * PreviewZoomPanLimitByModelHeight;
		var targetOffsetLength = targetOffset.Length;
		if ( targetOffsetLength > maximumTargetOffset && targetOffsetLength > 0.001f )
			targetOffset *= maximumTargetOffset / targetOffsetLength;

		_previewTargetPivot = _characterOrbitCenter + targetOffset;
	}

	private void UpdateCameraOrbit()
	{
		if ( _previewCamera is null || !_previewCamera.IsValid )
			return;

		// Follow the zoom target vertically so face close-ups stay near a frontal angle.
		// Keep horizontal orbit centered on the character independently of target offset.
		var targetVerticalOffset = _previewTargetPivot.z - _characterOrbitCenter.z;
		var cameraPosition = _characterOrbitCenter
			+ Rotation.FromYaw( _orbitYawDegrees ) * new Vector3( _cameraDistance, 0, 0 )
			+ new Vector3( 0, 0, targetVerticalOffset );
		var cameraObject = _previewCamera.GameObject;
		cameraObject.WorldPosition = cameraPosition;
		cameraObject.WorldRotation = Rotation.LookAt( _previewTargetPivot - cameraPosition );
	}

	private void ShowUnavailableState()
	{
		_scenePanel.Style.Display = DisplayMode.None;

		_unavailableOverlay = AddChild<Panel>();
		_unavailableOverlay.AddClass( "preview-unavailable" );

		var card = _unavailableOverlay.AddChild<Panel>();
		card.AddClass( "preview-unavailable__card" );

		var eyebrow = card.AddChild<Label>();
		eyebrow.AddClass( "preview-unavailable__eyebrow" );
		eyebrow.Text = "CHARACTER PREVIEW";

		var title = card.AddChild<Label>();
		title.AddClass( "preview-unavailable__title" );
		title.Text = "Preview unavailable";

		var description = card.AddChild<Label>();
		description.AddClass( "preview-unavailable__description" );
		description.Text = "A character preview could not be created. The rest of the Studio is still available.";
	}
}
