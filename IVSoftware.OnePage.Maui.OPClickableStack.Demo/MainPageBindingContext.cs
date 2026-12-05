using IVSoftware.OnePage.Maui.OPClickableStack.Demo.OnePage;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Clickables.Events;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace IVSoftware.OnePage.Maui.OPClickableStack.Demo
{
    /// <summary>
    /// Receives command clicks through the application's XML ancestry and publishes demo feedback.
    /// </summary>
    public class MainPageBindingContext : INotifyPropertyChanged, IOnePageClickableSink
    {
        public MainPageBindingContext()
        {
            Framework.Model.SetBoundAttributeValue(this, "app");
        }

        /// <summary>
        /// Describes the last command handled by this page's sink.
        /// </summary>
        public string Status
        {
            get => _status;
            private set
            {
                if (!Equals(_status, value))
                {
                    _status = value;
                    OnPropertyChanged();
                }
            }
        }
        string _status = "Click a command";
        int _clickCount;

        /// <summary>
        /// Relays each routed event once and handles ordinary demo command clicks.
        /// </summary>
        public void SinkClickableEvent(object sender, ClickableEventArgs e)
        {
            if (e.Visited.Add(this))
            {
                DescendantClickableEvent?.Invoke(this, e);
                if (!e.Handled && e.EventType == ClickableEventType.Clicked &&
                    sender is IOnePageButton { IsLongPress: false } button &&
                    button.OnePageId is AddEditDeleteMore command)
                {
                    Status = $"{command} clicked ({++_clickCount})";
                    e.Handled = true;
                }
            }
            else
            {
                this.ThrowHard<InvalidOperationException>("CRITICAL FAULT: Unexpected Reentry");
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler<ClickableEventArgs>? DescendantClickableEvent;
    }
}
