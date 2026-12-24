using Defement.Controls.Wpf.DialogControl;
using System.ComponentModel;
using System.Windows;

namespace Defement.Controls.Wpf.DialogWindow
{
    public partial class ConfirmationWindow : Window, IConfirmationControl
    {
        public ConfirmationWindow()
        {
            InitializeComponent();
            _rootControl.ResultReceived += ConfirmationControl_ResultReceived; ;
        }

        /// <inhetidoc/>
        [Browsable(true)]
        [Category("Appearance")]
        public string Caption
        {
            get => (string)_rootControl.GetValue(ConfirmationControl.CaptionProperty);
            set => _rootControl.SetValue(ConfirmationControl.CaptionProperty, value);
        }

        /// <inhetidoc/>
        [Browsable(true)]
        [Category("Appearance")]
        public string Question
        {
            get => (string)_rootControl.GetValue(ConfirmationControl.QuestionProperty);
            set => _rootControl.SetValue(ConfirmationControl.QuestionProperty, value);
        }

        /// <inhetidoc/>
        [Browsable(true)]
        [Category("Appearance")]
        public string YesButton
        {
            get => (string)_rootControl.GetValue(ConfirmationControl.YesButtonProperty);
            set => _rootControl.SetValue(ConfirmationControl.YesButtonProperty, value);
        }

        /// <inhetidoc/>
        [Browsable(true)]
        [Category("Appearance")]
        public string NoButton
        {
            get => (string)_rootControl.GetValue(ConfirmationControl.NoButtonProperty);
            set => _rootControl.SetValue(ConfirmationControl.NoButtonProperty, value);
        }

        /// <inhetidoc/>
        [Browsable(true)]
        [Category("Config")]
        public bool WithCancelButton
        {
            get => (bool)_rootControl.GetValue(ConfirmationControl.WithCancelButtonProperty);
            set => _rootControl.SetValue(ConfirmationControl.WithCancelButtonProperty, value);
        }

        /// <inhetidoc/>
        [Browsable(true)]
        [Category("Appearance")]
        public string CancelButton
        {
            get => (string)_rootControl.GetValue(ConfirmationControl.CancelButtonProperty);
            set => _rootControl.SetValue(ConfirmationControl.CancelButtonProperty, value);
        }

        /// <inhetidoc/>
        [Browsable(false)]
        [Category("Data")]
        [DefaultValue(ConfirmationStatus.Cancel)]
        public ConfirmationStatus Result => _rootControl.Result;

        /// <inhetidoc/>
        public event RoutedEventHandler ResultReceived;

        protected virtual void OnResultReceivedOverride(RoutedEventArgs e) { }

        protected void OnResultReceived(RoutedEventArgs e)
        {
            OnResultReceivedOverride(e);
            ResultReceived?.Invoke(this, e);
        }

        private void ConfirmationControl_ResultReceived(object sender, RoutedEventArgs e)
        {
            switch (Result)
            {
                case ConfirmationStatus.No:
                    DialogResult = false;
                    break;
                case ConfirmationStatus.Yes:
                    DialogResult = true;
                    break;
                default:
                    DialogResult = null;
                    break;
            }

            OnResultReceived(e);
            Close();
        }
    }
}