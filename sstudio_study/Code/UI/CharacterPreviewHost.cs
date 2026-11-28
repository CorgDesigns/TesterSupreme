using System;
using Sandbox;

namespace Sandbox.UI;

/// <summary>
/// Owns the isolated preview scene embedded in the Studio shell.
/// </summary>
public sealed class CharacterPreviewHost : Panel
{
	private const string HumanModelPath = "models/citizen_human/human.vmdl";
	private const float PreviewDefaultCameraDistance = 200f;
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
		_cameraDistance = PreviewDefaultCameraDistance;
		_previewTargetPivot = _characterOrbitCenter;
		UpdateCameraOrbit();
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

		// Keep the camera's orbit path centered on the character even when zoom has
		// shifted the look target toward a feature under the pointer.
		var cameraPosition = _characterOrbitCenter + Rotation.FromYaw( _orbitYawDegrees ) * new Vector3( _cameraDistance, 0, 0 );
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
