using System.Collections.Generic;
using System.ComponentModel;

namespace ReforgerHotasConfig
{
    public class ActionItem : INotifyPropertyChanged
    {
        public string Name { get; set; } = "";
        public string FilterPreset { get; set; } = "";
        // Default hint from initialization (fallback)
        public string DefaultHint { get; set; } = "";
        public string Hardware { get; set; } = "";
        public string Importance { get; set; } = "";
        
        public List<string> Bindings { get; set; } = new List<string>();

        private System.Windows.Media.Brush _bindingBackground = System.Windows.Media.Brushes.Transparent;
        public System.Windows.Media.Brush BindingBackground
        {
            get => _bindingBackground;
            set
            {
                if (_bindingBackground != value)
                {
                    _bindingBackground = value;
                    OnPropertyChanged(nameof(BindingBackground));
                }
            }
        }

        private string _bindingDisplay = "-";
        public string BindingDisplay
        {
            get => _bindingDisplay;
            set
            {
                if (_bindingDisplay != value)
                {
                    _bindingDisplay = value;
                    OnPropertyChanged(nameof(BindingDisplay));
                    OnPropertyChanged(nameof(HasBinding));
                }
            }
        }

        public bool HasBinding => Bindings.Count > 0;
        
        public string DisplayName => Localization.Instance.GetActionInfo(Name).Name;
        public string Hint => Localization.Instance.GetActionInfo(Name).Hint;

        public event PropertyChangedEventHandler? PropertyChanged;

        public void RefreshLocalization()
        {
            OnPropertyChanged(nameof(DisplayName));
            OnPropertyChanged(nameof(Hint));
        }

        protected void OnPropertyChanged(string name)
        {
             PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
