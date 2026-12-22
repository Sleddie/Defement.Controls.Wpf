using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Defement.Controls.Wpf.DialogControl
{
    public partial class ConfirmationControl : UserControl, IConfirmationControl
    {
        public ConfirmationControl()
        {
            InitializeComponent();
        }

        /// <inhetidoc/>
        [Browsable(true)]
        [Category("Appearance")]
        public string Caption
        {
            get => (string)GetValue(CaptionProperty);
            set => SetValue(CaptionProperty, value);
        }

        /// <inhetidoc/>
        [Browsable(true)]
        [Category("Appearance")]
        public string Question
        {
            get => (string)GetValue(QuestionProperty);
            set => SetValue(QuestionProperty, value);
        }

        /// <inhetidoc/>
        [Browsable(true)]
        [Category("Appearance")]
        public string YesButton
        {
            get => (string)GetValue(YesButtonProperty);
            set => SetValue(YesButtonProperty, value);
        }

        /// <inhetidoc/>
        [Browsable(true)]
        [Category("Appearance")]
        public string NoButton
        {
            get => (string)GetValue(NoButtonProperty);
            set => SetValue(NoButtonProperty, value);
        }

        /// <inhetidoc/>
        [Browsable(true)]
        [Category("Config")]
        public bool WithCancelButton
        {
            get => (bool)GetValue(WithCancelButtonProperty);
            set => SetValue(WithCancelButtonProperty, value);
        }

        /// <inhetidoc/>
        [Browsable(true)]
        [Category("Appearance")]
        public string CancelButton
        {
            get => (string)GetValue(CancelButtonProperty);
            set => SetValue(CancelButtonProperty, value);
        }

        /// <inhetidoc/>
        [Browsable(false)]
        [Category("Data")]
        [DefaultValue(ConfirmationStatus.Cancel)]
        public ConfirmationStatus Result { get; private set; }

        protected virtual void CloseWithResult(ConfirmationStatus resultStatus)
        {
            Result = resultStatus;
            OnResultReceived(new RoutedEventArgs());
        }

        /// <inhetidoc/>
        public event RoutedEventHandler ResultReceived;

        protected virtual void OnResultReceivedOverride(RoutedEventArgs e) { }

        protected void OnResultReceived(RoutedEventArgs e)
        {
            OnResultReceivedOverride(e);
            ResultReceived?.Invoke(this, e);
        }

        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            CloseWithResult(ConfirmationStatus.Yes);
        }

        private void NoButton_Click(object sender, RoutedEventArgs e)
        {
            CloseWithResult(ConfirmationStatus.No);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            CloseWithResult(ConfirmationStatus.Cancel);
        }
    }
}
