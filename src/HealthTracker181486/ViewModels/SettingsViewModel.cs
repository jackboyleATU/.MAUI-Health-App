using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTracker181486.Services;

namespace HealthTracker181486.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        readonly ISettingsService _settings;
    }
}
