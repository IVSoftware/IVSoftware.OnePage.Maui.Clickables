using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Clickables.Events;
using System.Windows.Input;

namespace IVSoftware.OnePage.Maui.Clickables
{
    public partial class OPClickableStack
    {
        public static readonly BindableProperty ItemClickedCommandProperty =
            BindableProperty.Create(
                nameof(ItemClickedCommand),
                typeof(ICommand),
                typeof(OPClickableStack));

        /// <summary>
        /// Handles descendant clickable events using their portable command context.
        /// </summary>
        /// <remarks>
        /// Each event supplies one ClickableCommandContext to both CanExecute and Execute.
        /// All event types are forwarded; the command chooses which to handle and can
        /// update the original EventArgs.Handled or EventArgs.Result during dispatch.
        /// Handled input stops at this stack; unhandled input continues to ancestor sinks.
        /// </remarks>
        public ICommand? ItemClickedCommand
        {
            get => (ICommand?)GetValue(ItemClickedCommandProperty);
            set => SetValue(ItemClickedCommandProperty, value);
        }

        private void OnDescendantClickableEvent(object? sender, ClickableEventArgs e)
        {
            var command = ItemClickedCommand;
            var context = new ClickableCommandContext(sender, e);
            if (command?.CanExecute(context) == true)
            {
                command.Execute(context);
            }
        }
    }
}
