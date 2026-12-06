using IVSoftware.OnePage.Portable.Clickables.Events;
using System.Windows.Input;

namespace IVSoftware.OnePage.Maui.Clickables
{
    public partial class OPClickableStack
    {
        public static readonly BindableProperty CommandProperty =
            BindableProperty.Create(
                nameof(Command),
                typeof(ICommand),
                typeof(OPClickableStack));

        /// <summary>
        /// Handles descendant clickable events using their shared event arguments.
        /// </summary>
        public ICommand? Command
        {
            get => (ICommand?)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        private void OnDescendantClickableEvent(object? sender, ClickableEventArgs e)
        {
            var command = Command;
            if (command?.CanExecute(e) == true)
            {
                command.Execute(e);
            }
        }
    }
}
