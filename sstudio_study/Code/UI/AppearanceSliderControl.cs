using System;
using Sandbox.UI;

namespace Sandbox.UI;

public sealed class AppearanceSliderControl : SliderControl
{
    public override void OnButtonTyped( ButtonEvent e )
    {
        if ( e.Pressed )
        {
            var direction = e.Button?.ToLowerInvariant() switch
            {
                "left" or "a" => -1f,
                "right" or "d" => 1f,
                _ => 0f
            };

            if ( direction != 0f )
            {
                var range = Math.Max( 0f, Max - Min );
                var step = Step > 0f ? Step : range / 100f;
                var nextValue = Math.Clamp( Value + direction * step, Min, Max );
                if ( nextValue != Value )
                {
                    Value = nextValue;
                    OnValueChanged?.Invoke( nextValue );
                }

                e.StopPropagation = true;
                return;
            }
        }

        base.OnButtonTyped( e );
    }
}
