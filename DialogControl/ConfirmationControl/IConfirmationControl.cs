using System.Windows;

namespace Defement.Controls.Wpf.DialogControl
{
    public interface IConfirmationControl
    {
        string Caption { get; set; }
        string Question { get; set; }
        string YesButton { get; set; }
        string NoButton { get; set; }
        bool WithCancelButton { get; set; }
        string CancelButton { get; set; }
        ConfirmationStatus Result { get; }
        event RoutedEventHandler ResultReceived;
    }
}
