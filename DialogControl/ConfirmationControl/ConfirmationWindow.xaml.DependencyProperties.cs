using System.Windows;

namespace Defement.Controls.Wpf.DialogControl
{
    public partial class ConfirmationControl
    {
        public static readonly DependencyProperty CaptionProperty =
            DependencyProperty.Register(
                nameof(Caption),
                typeof(string),
                typeof(ConfirmationControl),
                new PropertyMetadata("Confirmation is needed"));

        public static readonly DependencyProperty QuestionProperty =
            DependencyProperty.Register(
                nameof(Question),
                typeof(string),
                typeof(ConfirmationControl),
                new PropertyMetadata("Are you sure?"));

        public static readonly DependencyProperty YesButtonProperty =
            DependencyProperty.Register(
                nameof(YesButton),
                typeof(string),
                typeof(ConfirmationControl),
                new PropertyMetadata("Yes"));

        public static readonly DependencyProperty NoButtonProperty =
            DependencyProperty.Register(
                nameof(NoButton),
                typeof(string),
                typeof(ConfirmationControl),
                new PropertyMetadata("No"));

        public static readonly DependencyProperty WithCancelButtonProperty =
            DependencyProperty.Register(
                nameof(WithCancelButton),
                typeof(bool),
                typeof(ConfirmationControl),
                new PropertyMetadata(false));

        public static readonly DependencyProperty CancelButtonProperty =
            DependencyProperty.Register(
                nameof(CancelButton),
                typeof(string),
                typeof(ConfirmationControl),
                new PropertyMetadata("Cancel"));
    }
}
