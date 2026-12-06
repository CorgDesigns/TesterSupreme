using System;
using System.Linq;

namespace Sandbox.UI;

public sealed class ModalDialogActionButton : Button
{
	public ModalDialogActionButton()
	{
		// Ensure the modal choices qualify as targets for programmatic focus restoration.
		AcceptsFocus = true;
	}

	public override void OnButtonTyped( ButtonEvent e )
	{
		if ( !string.Equals( e.Button, "tab", StringComparison.OrdinalIgnoreCase ) )
		{
			base.OnButtonTyped( e );
			return;
		}

		var dialog = Ancestors.FirstOrDefault( ancestor => ancestor.HasClass( "capture-discard-dialog" ) );
		if ( dialog is null )
		{
			base.OnButtonTyped( e );
			return;
		}

		// Consume both key-down and key-up so RootPanel cannot move focus into the page behind the modal.
		e.StopPropagation = true;
		if ( !e.Pressed )
			return;

		var actionButtons = dialog.Descendants
			.OfType<Button>()
			.Where( button => button.AcceptsFocus && button.IsVisible && !button.IsDeleting )
			.ToArray();
		var currentIndex = Array.FindIndex( actionButtons, button => ReferenceEquals( button, this ) );
		if ( actionButtons.Length == 0 || currentIndex < 0 )
			return;

		var direction = e.HasShift ? -1 : 1;
		var nextIndex = ( currentIndex + direction + actionButtons.Length ) % actionButtons.Length;
		actionButtons[nextIndex].Focus();
	}
}
