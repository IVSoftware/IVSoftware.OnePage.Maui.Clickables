using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System.ComponentModel;

namespace IVSoftware.OnePage.Maui.Clickables
{
    public partial class OPClickableStack
    {
        /// <summary>
        /// Follows the owning page's content viewport when this stack is reparented.
        /// </summary>
        protected override void OnParentSet()
        {
            base.OnParentSet();
            if (_portableContext is not null)
            {
                ObserveViewport();
            }
        }

        private void OnViewportLoaded(object? sender, EventArgs e) => ObserveViewport();

        private void OnViewportUnloaded(object? sender, EventArgs e)
        {
            DetachViewport();
            PortableContext.UpdateViewportHeight(0);
        }

        /// <summary>
        /// Measures the page content surface before its command rows consume space.
        /// </summary>
        private void ObserveViewport()
        {
            ContentPage? page = null;
            for (Element? ancestor = Parent; ancestor is not null; ancestor = ancestor.Parent)
            {
                if (ancestor is ContentPage contentPage)
                {
                    page = contentPage;
                    break;
                }
            }

            // The root ScrollView is a viewport; its scrolling content and this row are not.
            var viewport = page?.Content;
            if (ReferenceEquals(viewport, this))
            {
                viewport = null;
            }
            if (!ReferenceEquals(_viewportPage, page) || !ReferenceEquals(_viewport, viewport))
            {
                DetachViewport();
                _viewportPage = page;
                _viewport = viewport;
                if (_viewportPage is not null)
                {
                    _viewportPage.PropertyChanged += OnViewportPagePropertyChanged;
                }
                if (_viewport is not null)
                {
                    _viewport.SizeChanged += OnViewportSizeChanged;
                }
            }
            UpdateViewportHeight();
        }

        private void OnViewportPagePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ContentPage.Content))
            {
                ObserveViewport();
            }
        }

        private void OnViewportSizeChanged(object? sender, EventArgs e) => UpdateViewportHeight();

        private void UpdateViewportHeight() => PortableContext.UpdateViewportHeight(_viewport?.Height ?? 0);

        private void DetachViewport()
        {
            if (_viewport is not null)
            {
                _viewport.SizeChanged -= OnViewportSizeChanged;
            }
            if (_viewportPage is not null)
            {
                _viewportPage.PropertyChanged -= OnViewportPagePropertyChanged;
            }
            _viewport = null;
            _viewportPage = null;
        }

        private ContentPage? _viewportPage;
        private View? _viewport;
    }
}
