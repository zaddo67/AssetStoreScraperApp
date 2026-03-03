using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace AssetStoreScraperApp.Utils
{
    public class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void RaisePropertyChangedEvent(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class DelegateCommand : ICommand
    {
        private readonly Action _action;

        public DelegateCommand(Action action)
        {
            _action = action;
        }

        public void Execute(object parameter) => _action();
        public bool CanExecute(object parameter) => true;

#pragma warning disable 67
        public event EventHandler CanExecuteChanged { add { } remove { } }
#pragma warning restore 67
    }

    public class MvvmMessageBoxEventArgs : EventArgs
    {
        public MvvmMessageBoxEventArgs(Action<MessageBoxResult> resultAction, string messageBoxText, string caption = "", MessageBoxButton button = MessageBoxButton.OK, MessageBoxImage icon = MessageBoxImage.None, MessageBoxResult defaultResult = MessageBoxResult.None, MessageBoxOptions options = MessageBoxOptions.None)
        {
            this.resultAction = resultAction;
            this.messageBoxText = messageBoxText;
            this.caption = caption;
            this.button = button;
            this.icon = icon;
            this.defaultResult = defaultResult;
            this.options = options;
        }

        Action<MessageBoxResult> resultAction;
        string messageBoxText;
        string caption;
        MessageBoxButton button;
        MessageBoxImage icon;
        MessageBoxResult defaultResult;
        MessageBoxOptions options;

        public void Show(Window owner)
        {
            MessageBoxResult messageBoxResult = MessageBox.Show(owner, messageBoxText, caption, button, icon, defaultResult, options);
            if (resultAction != null) resultAction(messageBoxResult);
        }

        public void Show()
        {
            MessageBoxResult messageBoxResult = MessageBox.Show(messageBoxText, caption, button, icon, defaultResult, options);
            if (resultAction != null) resultAction(messageBoxResult);
        }

        public String MessageText => messageBoxText;
        public String MessageCaption => caption;
    }

    public class GetDOMEventArgs : EventArgs
    {
        public GetDOMEventArgs(Action<String> resultAction)
        {
            this.resultAction = resultAction;
        }

        Action<String> resultAction;

        public void SendResults(string html)
        {
            if (resultAction != null) resultAction(html);
        }
    }

    public class SaveFileEventArgs : EventArgs
    {
        public SaveFileEventArgs(Action<String> resultAction)
        {
            this.resultAction = resultAction;
        }

        Action<String> resultAction;

        public void SendResults(string saveFile)
        {
            if (resultAction != null) resultAction(saveFile);
        }
    }
}
