using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using System.IO;
using SharpDX.DirectInput;
using System.Collections.Generic;
using System.ComponentModel;

namespace ReforgerHotasConfig
{
    public partial class MainWindow : Window
    {
        private DirectInput directInput;
        private Joystick? currentJoystick;
        private DispatcherTimer pollTimer;
        
        private ActionItem? actionToBind = null;
        private bool isListening = false;
        private JoystickState? baselineState = null;

        public ObservableCollection<AxisViewModel> Axes { get; set; } = new ObservableCollection<AxisViewModel>();
        public ObservableCollection<ButtonViewModel> Buttons { get; set; } = new ObservableCollection<ButtonViewModel>();
        public ObservableCollection<PovViewModel> Povs { get; set; } = new ObservableCollection<PovViewModel>();
        public ObservableCollection<ActionItem> Actions { get; set; } = new ObservableCollection<ActionItem>(ActionList.AllActions);
        
        // Use ViewModel for Devices to ensure proper display binding
        public class DeviceViewModel {
            public string Name { get; set; } = "";
            public Guid InstanceGuid { get; set; }
        }

        public MainWindow()
        {
            InitializeComponent();
            
            AxesList.ItemsSource = Axes;
            ButtonsList.ItemsSource = Buttons;
            PovList.ItemsSource = Povs;
            ActionsListView.ItemsSource = Actions;
            
            // Language Init
            LanguageCombo.ItemsSource = Localization.Instance.AvailableLanguages;
            LanguageCombo.SelectedItem = "English";

            directInput = new DirectInput();
            RefreshDevices();

            pollTimer = new DispatcherTimer();
            pollTimer.Interval = TimeSpan.FromMilliseconds(20);
            pollTimer.Tick += PollTimer_Tick;
            pollTimer.Start();
        }

        private void LanguageCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LanguageCombo.SelectedItem is string lang)
            {
                Localization.Instance.CurrentLanguage = lang;
                foreach(var action in Actions) action.RefreshLocalization();
            }
        }

        private void RefreshDevices()
        {
            try 
            {
                StatusText.Text = Localization.Instance["StatusScanning"];
                var inputDevices = directInput.GetDevices(DeviceClass.GameControl, DeviceEnumerationFlags.AttachedOnly);
                
                // Wrap in ViewModel
                var deviceViewModels = inputDevices.Select(d => new DeviceViewModel { 
                    Name = d.InstanceName.TrimEnd('\0'), // Clean up null terminators if any 
                    InstanceGuid = d.InstanceGuid 
                }).ToList();

                DeviceCombo.ItemsSource = deviceViewModels;
                
                if (deviceViewModels.Count > 0)
                {
                    DeviceCombo.SelectedIndex = 0;
                    StatusText.Text = Localization.Instance.Get("StatusFound", deviceViewModels.Count, deviceViewModels[0].Name);
                }
                else
                {
                    StatusText.Text = Localization.Instance["StatusNoDevices"];
                    Axes.Clear();
                    Buttons.Clear();
                    Povs.Clear();
                    currentJoystick = null;
                }
            }
            catch(Exception ex)
            {
                 StatusText.Text = Localization.Instance.Get("StatusError", ex.Message);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            RefreshDevices();
        }

        private void DeviceCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DeviceCombo.SelectedItem is DeviceViewModel instance)
            {
                if (currentJoystick != null)
                {
                    currentJoystick.Unacquire();
                    currentJoystick.Dispose();
                }

                currentJoystick = new Joystick(directInput, instance.InstanceGuid);
                currentJoystick.Properties.BufferSize = 128;
                
                try 
                {
                    currentJoystick.Acquire();
                    StatusText.Text = Localization.Instance.Get("StatusFound", 1, instance.Name);
                    InitializeVisuals();
                }
                catch (Exception ex)
                {
                    StatusText.Text = Localization.Instance.Get("StatusError", ex.Message);
                }
            }
        }

        private void InitializeVisuals()
        {
            Axes.Clear();
            Buttons.Clear();
            Povs.Clear();

            string[] axisNames = { "X", "Y", "Z", "RX", "RY", "RZ", "Slider 0", "Slider 1" };
            foreach(var name in axisNames)
            {
                Axes.Add(new AxisViewModel { Name = name, Value = 32768 });
            }

            for (int i = 0; i < 128; i++)
            {
                Buttons.Add(new ButtonViewModel { Index = i, Pressed = false });
            }
            
            for(int i=0; i<4; i++)
            {
                Povs.Add(new PovViewModel { Name = $"POV {i}", Value = -1 });
            }
        }

        private void PollTimer_Tick(object? sender, EventArgs e)
        {
            if (currentJoystick == null) return;

            try
            {
                currentJoystick.Poll();
                var state = currentJoystick.GetCurrentState();

                UpdateVisuals(state);

                if (isListening && actionToBind != null && baselineState != null)
                {
                    DetectBindingInput(state);
                }
            }
            catch (Exception) { }
        }

        private void UpdateVisuals(JoystickState state)
        {
            UpdateAxis(0, state.X);
            UpdateAxis(1, state.Y);
            UpdateAxis(2, state.Z);
            UpdateAxis(3, state.RotationX);
            UpdateAxis(4, state.RotationY);
            UpdateAxis(5, state.RotationZ);
            UpdateAxis(6, state.Sliders.Length > 0 ? state.Sliders[0] : 0);
            UpdateAxis(7, state.Sliders.Length > 1 ? state.Sliders[1] : 0);

            bool[] pressed = state.Buttons;
            for (int i = 0; i < 128 && i < pressed.Length; i++)
            {
                if (Buttons.Count > i) Buttons[i].Pressed = pressed[i];
            }
            
            int[] povs = state.PointOfViewControllers;
            for(int i=0; i<4 && i < povs.Length; i++)
            {
                 if(Povs.Count > i) Povs[i].Value = povs[i];
            }
        }

        private void UpdateAxis(int index, int value)
        {
            if (index < Axes.Count) Axes[index].Value = value;
        }

        private void DetectBindingInput(JoystickState currentState)
        {
            if (baselineState == null) return;

            bool[] currentButtons = currentState.Buttons;
            for (int i = 0; i < 128 && i < currentButtons.Length; i++)
            {
                if (currentButtons[i] && !baselineState.Buttons[i])
                {
                    AssignBinding($"joystick0:button{i}");
                    return;
                }
            }

            int[] currentPovs = currentState.PointOfViewControllers;
            int[] baselinePovs = baselineState.PointOfViewControllers;
            for (int i = 0; i < currentPovs.Length; i++)
            {
                if (currentPovs[i] != -1 && currentPovs[i] != baselinePovs[i])
                {
                     string direction = "";
                     int val = currentPovs[i];
                     if (val == 0) direction = "up";
                     else if (val == 9000) direction = "right";
                     else if (val == 18000) direction = "down";
                     else if (val == 27000) direction = "left";
                     
                     if (!string.IsNullOrEmpty(direction))
                     {
                         // Arma format: joystick0:pov_up (for POV 0)
                         // For other POVs (if any), we try generic format or assume POV 0 is primary.
                         if (i == 0)
                            AssignBinding($"joystick0:pov_{direction}"); 
                         else
                            AssignBinding($"joystick0:pov{i}_{direction}");
                         return;
                     }
                }
            }
            
            if (Math.Abs(currentState.X - baselineState.X) > 15000) { AssignBinding(currentState.X > baselineState.X ? "joystick0:axis0+" : "joystick0:axis0-"); return; }
            if (Math.Abs(currentState.Y - baselineState.Y) > 15000) { AssignBinding(currentState.Y > baselineState.Y ? "joystick0:axis1+" : "joystick0:axis1-"); return; }
            if (Math.Abs(currentState.Z - baselineState.Z) > 15000) { AssignBinding(currentState.Z > baselineState.Z ? "joystick0:axis2+" : "joystick0:axis2-"); return; }
            if (Math.Abs(currentState.RotationX - baselineState.RotationX) > 15000) { AssignBinding(currentState.RotationX > baselineState.RotationX ? "joystick0:axis3+" : "joystick0:axis3-"); return; }
            if (Math.Abs(currentState.RotationY - baselineState.RotationY) > 15000) { AssignBinding(currentState.RotationY > baselineState.RotationY ? "joystick0:axis4+" : "joystick0:axis4-"); return; }
            if (Math.Abs(currentState.RotationZ - baselineState.RotationZ) > 15000) { AssignBinding(currentState.RotationZ > baselineState.RotationZ ? "joystick0:axis5+" : "joystick0:axis5-"); return; }
        }

        private void AssignBinding(string key)
        {
            if (actionToBind == null) return;
            
            if (!actionToBind.Bindings.Contains(key))
            {
                actionToBind.Bindings.Add(key);
                actionToBind.BindingDisplay = string.Join(", ", actionToBind.Bindings); 
            }
            
            isListening = false;
            actionToBind = null;
            BindingStatusText.Text = Localization.Instance.Get("DetailsBound", key);
            baselineState = null;
            
            UpdateBindingColors();
        }
        
        private void UpdateBindingColors()
        {
            // Reset all first
            foreach (var action in Actions)
            {
                action.BindingBackground = Brushes.Transparent;
            }

            // Find duplicates
            var bindingGroups = Actions
                .SelectMany(a => a.Bindings.Select(b => new { Action = a, Binding = b }))
                .GroupBy(x => x.Binding)
                .Where(g => g.Count() > 1)
                .ToList();

            if (bindingGroups.Count == 0) return;

            // Assign colors
            // Simple palette generator or hash-based
            int colorIndex = 0;
            var palette = new Brush[] {
                new SolidColorBrush(Color.FromArgb(100, 255, 0, 0)),    // Red
                new SolidColorBrush(Color.FromArgb(100, 0, 0, 255)),    // Blue
                new SolidColorBrush(Color.FromArgb(100, 255, 165, 0)),  // Orange
                new SolidColorBrush(Color.FromArgb(100, 128, 0, 128)),  // Purple
                new SolidColorBrush(Color.FromArgb(100, 0, 128, 128)),  // Teal
                new SolidColorBrush(Color.FromArgb(100, 165, 42, 42)),  // Brown
                new SolidColorBrush(Color.FromArgb(100, 255, 20, 147)), // Pink
                new SolidColorBrush(Color.FromArgb(100, 75, 0, 130)),   // Indigo
                new SolidColorBrush(Color.FromArgb(100, 128, 128, 0)),  // Olive
                new SolidColorBrush(Color.FromArgb(100, 46, 139, 87))   // SeaGreen
            };

            foreach (var group in bindingGroups)
            {
                var brush = palette[colorIndex % palette.Length];
                colorIndex++;

                foreach (var item in group)
                {
                    // If an action has multiple duplicate bindings, it might get overwritten, 
                    // but usually we care about the fact it IS duplicated. 
                    // Or we could have a gradient? Keep it simple: last duplicate color wins or mix?
                    // Let's just assign the color of the duplicate group.
                    item.Action.BindingBackground = brush;
                }
            }
        }

        private void BindAction_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is ActionItem action)
            {
                if (currentJoystick == null)
                {
                    MessageBox.Show(Localization.Instance["ErrorSelectDevice"]);
                    return;
                }

                actionToBind = action;
                isListening = true;
                BindingStatusText.Text = Localization.Instance.Get("DetailsListening", action.Name);
                
                try {
                    currentJoystick.Poll();
                    baselineState = currentJoystick.GetCurrentState();
                } catch { 
                    isListening = false; 
                    BindingStatusText.Text = "Error reading device state"; 
                }
            }
        }

        private void ClearAction_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is ActionItem action)
            {
                action.Bindings.Clear();
                action.BindingDisplay = "-";
                UpdateBindingColors();
            }
        }
        
        private void ActionsListView_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void LoadConfig_Click(object sender, RoutedEventArgs e)
        {
            var ofd = new Microsoft.Win32.OpenFileDialog();
            ofd.Filter = "Arma Reforger Config (.conf)|*.conf|All Files|*.*";
            
            if (ofd.ShowDialog() == true)
            {
                try
                {
                    string content = File.ReadAllText(ofd.FileName);
                    ParseConfig(content);
                    StatusText.Text = Localization.Instance.Get("FileLoaded", ofd.FileName);
                    UpdateBindingColors();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(Localization.Instance.Get("ErrorLoad", ex.Message));
                }
            }
        }

        private void ParseConfig(string content)
        {
            // Simple robust parser
            // 1. Clear existing
            foreach(var a in Actions) 
            {
                a.Bindings.Clear();
                a.BindingDisplay = "-";
            }

            // 2. Find Action blocks
            // Format: Action ActionName { ... Input "binding" ... }
            
            // We'll iterate through lines to find Action blocks and then their Inputs
            var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            ActionItem? currentAction = null;
            
            foreach(var line in lines)
            {
                string trim = line.Trim();
                
                if (trim.StartsWith("Action "))
                {
                    // Action ActionName {
                    var parts = trim.Split(' ');
                    if (parts.Length >= 2)
                    {
                        string name = parts[1];
                        currentAction = Actions.FirstOrDefault(a => a.Name == name);
                    }
                }
                else if (trim.StartsWith("Input ") && currentAction != null)
                {
                    // Input "joystick0:button1"
                    int firstQuote = trim.IndexOf('"');
                    int lastQuote = trim.LastIndexOf('"');
                    if (firstQuote > 0 && lastQuote > firstQuote)
                    {
                        string binding = trim.Substring(firstQuote + 1, lastQuote - firstQuote - 1);
                        if (!currentAction.Bindings.Contains(binding))
                        {
                            currentAction.Bindings.Add(binding);
                            currentAction.BindingDisplay = string.Join(", ", currentAction.Bindings); // Trigger UI update
                        }
                    }
                }
            }
        }

        private void SaveConfig_Click(object sender, RoutedEventArgs e)
        {
            var sfd = new Microsoft.Win32.SaveFileDialog();
            sfd.FileName = "customInputConfig.conf";
            sfd.Filter = "Arma Reforger Config (.conf)|*.conf";
            
            if (sfd.ShowDialog() == true)
            {
                try
                {
                    string config = GenerateConfig();
                    File.WriteAllText(sfd.FileName, config);
                    MessageBox.Show(Localization.Instance.Get("FileSaved", sfd.FileName));
                }
                catch(Exception ex)
                {
                    MessageBox.Show($"Error saving: {ex.Message}");
                }
            }
        }

        private string GenerateConfig()
        {
           System.Text.StringBuilder sb = new System.Text.StringBuilder();
           sb.AppendLine("ActionManager {");
           sb.AppendLine(" Actions {");
           
           foreach(var action in Actions)
           {
               if(action.Bindings.Count > 0)
               {
                   string inputSourceGUID = Guid.NewGuid().ToString("N").Substring(0, 16).ToUpper();
                   sb.AppendLine($"  Action {action.Name} {{");
                   sb.AppendLine($"   InputSource InputSourceSum \"{{{inputSourceGUID}}}\" {{");
                   sb.AppendLine($"    Sources {{");
                   
                   foreach(var binding in action.Bindings)
                   {
                        string valGUID = Guid.NewGuid().ToString("N").Substring(0, 16).ToUpper();
                        sb.AppendLine($"     InputSourceValue \"{{{valGUID}}}\" {{");
                        sb.AppendLine($"      FilterPreset \"{action.FilterPreset}\"");
                        sb.AppendLine($"      Input \"{binding}\"");

                        // Logic ported from App.vue
                        if (action.FilterPreset == "toggle")
                        {
                             sb.AppendLine($"      Filter InputFilterDown \"{{{Guid.NewGuid().ToString("N").Substring(0, 16).ToUpper()}}}\" {{");
                             sb.AppendLine($"      }}");
                        }
                        else if (action.FilterPreset == "hold" && (action.Name.Contains("Engine") || action.Name.Contains("ADS")))
                        {
                             sb.AppendLine($"      Filter InputFilterHold \"{{{Guid.NewGuid().ToString("N").Substring(0, 16).ToUpper()}}}\" {{");
                             if (action.Name.Contains("ADSHold"))
                             {
                                 sb.AppendLine($"       HoldDuration -1");
                             }
                             sb.AppendLine($"      }}");
                        }
                        else if (action.Name.Contains("Reset"))
                        {
                             sb.AppendLine($"      Filter InputFilterSingleClick \"{{{Guid.NewGuid().ToString("N").Substring(0, 16).ToUpper()}}}\" {{");
                             sb.AppendLine($"      }}");
                        }
                        else if (action.Name.Contains("EngineStop"))
                        {
                             sb.AppendLine($"      Filter InputFilterHoldOnce \"{{{Guid.NewGuid().ToString("N").Substring(0, 16).ToUpper()}}}\" {{");
                             sb.AppendLine($"      }}");
                        }

                        sb.AppendLine($"     }}");
                   }
                   
                   sb.AppendLine($"    }}");
                   sb.AppendLine($"   }}");
                   sb.AppendLine($"  }}");
               }
           }
           
           sb.AppendLine(" }");
           sb.AppendLine("}");
           return sb.ToString();
        }
    }

    // View Models
    public class AxisViewModel : INotifyPropertyChanged
    {
        private int _value;
        public string Name { get; set; } = "Axis";
        public int Value 
        { 
            get => _value; 
            set { _value = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value))); } 
        }
        public event PropertyChangedEventHandler? PropertyChanged;
    }

    public class ButtonViewModel : INotifyPropertyChanged
    {
        private bool _pressed;
        public int Index { get; set; }
        public bool Pressed 
        { 
            get => _pressed; 
            set 
            { 
                if(_pressed != value) {
                    _pressed = value; 
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Pressed)));
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Background)));
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Foreground)));
                }
            } 
        }
        public Brush Background => _pressed ? Brushes.Orange : Brushes.DimGray;
        public Brush Foreground => _pressed ? Brushes.Black : Brushes.White;
        
        public event PropertyChangedEventHandler? PropertyChanged;
    }
    
    public class PovViewModel : INotifyPropertyChanged
    {
        private int _value;
        public string Name { get; set; } = "POV";
        public int Value 
        { 
            get => _value; 
            set { _value = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value))); } 
        }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}