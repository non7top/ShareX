#region License Information (GPL v3)

/*
    ShareX - A program that allows you to take screenshots and share any file type
    Copyright (c) 2007-2026 ShareX Team

    This program is free software; you can redistribute it and/or
    modify it under the terms of the GNU General Public License
    as published by the Free Software Foundation; either version 2
    of the License, or (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program; if not, write to the Free Software
    Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA.

    Optionally you can also view the license at <http://www.gnu.org/licenses/>.
*/

#endregion License Information (GPL v3)

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using ShareX.ImageEditor.Core.Annotations;

namespace ShareX.ImageEditor.Presentation.Controls;

/// <summary>
/// Arrow path that can carry a length label. <see cref="Avalonia.Controls.Shapes.Shape.Render"/> is sealed, so the label is a visual child.
/// </summary>
public sealed class ArrowPath : Avalonia.Controls.Shapes.Path
{
    private const double MinLabelFontSize = 12;

    private TextBlock? _label;

    public void UpdateLengthLabel()
    {
        if (Tag is not ArrowAnnotation { ShowLength: true } arrow)
        {
            RemoveLabel();
            return;
        }

        if (_label == null)
        {
            _label = new TextBlock
            {
                FontWeight = FontWeight.Bold,
                IsHitTestVisible = false
            };

            VisualChildren.Add(_label);
        }

        _label.Text = arrow.GetLengthText();
        _label.Foreground = Stroke;
        _label.FontSize = Math.Max(MinLabelFontSize, arrow.StrokeWidth * 3 + 6);
        InvalidateMeasure();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        Size size = base.MeasureOverride(availableSize);
        _label?.Measure(Size.Infinity);
        return size;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        Size size = base.ArrangeOverride(finalSize);

        if (_label != null)
        {
            ArrowAnnotation.ArrowLengthLabelPlacement? placement = (Tag as ArrowAnnotation)?.ComputeLengthLabelPlacement(_label.DesiredSize.Height);

            _label.IsVisible = placement != null;

            if (placement is { } p)
            {
                Size labelSize = _label.DesiredSize;
                _label.RenderTransform = new RotateTransform(p.AngleDegrees);
                _label.Arrange(new Rect(p.Center.X - labelSize.Width / 2, p.Center.Y - labelSize.Height / 2, labelSize.Width, labelSize.Height));
            }
        }

        return size;
    }

    private void RemoveLabel()
    {
        if (_label != null)
        {
            VisualChildren.Remove(_label);
            _label = null;
            InvalidateMeasure();
        }
    }
}
