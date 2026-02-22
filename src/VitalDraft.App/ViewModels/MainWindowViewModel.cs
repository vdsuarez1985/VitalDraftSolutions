using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using VitalDraft.Core.Interfaces;
using VitalDraft.Core.Models;

namespace VitalDraft.App.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly IClientService _clientService;
    private readonly ITrackerService _trackerService;

    [ObservableProperty] private object? _currentView;
    [ObservableProperty] private string _title = "VitalDraft Solutions";
    [ObservableProperty] private ActiveSessionInfo _activeSession = new();
    [ObservableProperty] private string _elapsedTime = "00:00:00";
    [ObservableProperty] private ObservableCollection<NavNode> _navTree = new();
    [ObservableProperty] private NavNode? _selectedNavNode;

    // Navigation breadcrumb
    [ObservableProperty] private string _breadcrumb = "Overview";

    public MainWindowViewModel(IClientService clientService, ITrackerService trackerService)
    {
        _clientService = clientService;
        _trackerService = trackerService;

        _trackerService.SessionChanged += OnSessionChanged;
        _trackerService.Tick += OnTick;
    }

    [RelayCommand]
    public async Task LoadNavTreeAsync()
    {
        var clients = await _clientService.GetAllAsync();
        NavTree.Clear();

        // Global dashboard node
        NavTree.Add(new NavNode("Overview", NavNodeType.Global, 0));

        foreach (var client in clients)
        {
            var clientNode = new NavNode(client.Name, NavNodeType.Client, client.Id);
            NavTree.Add(clientNode);
        }
    }

    partial void OnSelectedNavNodeChanged(NavNode? value)
    {
        if (value is null) return;
        Breadcrumb = value.BuildBreadcrumb();
        NavigateTo(value);
    }

    private void NavigateTo(NavNode node)
    {
        // Navigation handled in MainWindow code-behind via events
        NavNodeSelected?.Invoke(this, node);
    }

    public event EventHandler<NavNode>? NavNodeSelected;

    private void OnSessionChanged(object? sender, ActiveSessionInfo info)
    {
        ActiveSession = info;
        if (!info.IsRunning) ElapsedTime = "00:00:00";
    }

    private void OnTick(object? sender, TimeSpan elapsed)
    {
        ElapsedTime = elapsed.ToString(@"hh\:mm\:ss");
    }
}

public class NavNode : ObservableObject
{
    public string Name { get; set; }
    public NavNodeType Type { get; set; }
    public int EntityId { get; set; }
    public NavNode? Parent { get; set; }
    public ObservableCollection<NavNode> Children { get; } = new();

    public NavNode(string name, NavNodeType type, int entityId, NavNode? parent = null)
    {
        Name = name;
        Type = type;
        EntityId = entityId;
        Parent = parent;
    }

    public string BuildBreadcrumb()
    {
        var parts = new List<string>();
        var node = this;
        while (node is not null)
        {
            parts.Insert(0, node.Name);
            node = node.Parent;
        }
        return string.Join(" › ", parts);
    }
}

public enum NavNodeType
{
    Global,
    Client,
    Project,
    Discipline
}
