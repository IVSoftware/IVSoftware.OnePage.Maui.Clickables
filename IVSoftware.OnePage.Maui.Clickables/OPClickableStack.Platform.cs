namespace IVSoftware.OnePage.Maui.Clickables
{
    public partial class OPClickableStack
    {
        /// <summary>
        /// Announces each initialized native component to the attached portable peer and other listeners.
        /// </summary>
        public event EventHandler? PlatformComponentCreated;

        /// <summary>
        /// Publishes native creation after MAUI has applied the control's properties.
        /// </summary>
        protected override void OnHandlerChanged()
        {
            base.OnHandlerChanged();
            NotifyPlatformComponentCreated();
        }

        /// <summary>
        /// Completes native setup before notifying lifecycle observers.
        /// </summary>
        protected virtual void OnPlatformComponentCreated(EventArgs e)
        {
            PlatformComponentCreated?.Invoke(this, e);
        }

        private void NotifyPlatformComponentCreated()
        {
            if (Handler?.PlatformView is { } platformComponent)
            {
                if (_isPlatformComponentInitialized &&
                    !ReferenceEquals(_createdPlatformComponent, platformComponent))
                {
                    _createdPlatformComponent = platformComponent;
                    OnPlatformComponentCreated(EventArgs.Empty);
                }
            }
            else
            {
                // A retained peer can acquire another native lifetime after disconnection.
                _createdPlatformComponent = null;
            }
        }

        private bool _isPlatformComponentInitialized;
        private object? _createdPlatformComponent;
    }
}
