using DansDevTools.Configuration;
using DansDevTools.Routers;
using DansDevTools.Utils.Config;
using Microsoft.AspNetCore.Components;

namespace DansDevTools.Web.Common;

public abstract class ConfigPageBase : ComponentBase
{
    [Inject]
    private RaidStateRouter RaidStateRouter { get; set; } = null!;

    [Inject]
    protected ConfigChangeTrackerUtil ConfigChangeTracker { get; set; } = null!;

    protected bool IsInRaid => RaidStateRouter.IsInRaid;
    protected ModConfig StagedChanges => ConfigChangeTracker.Staged;
    protected string? StatusMessage { get; set; }
    protected bool HasPendingChanges => ConfigChangeTracker.HasStagedChanges;
    protected bool CanSaveToDisk => !HasPendingChanges && ConfigChangeTracker.HasAppliedChangesFromInitial;

    public bool HasPendingChange(string propertyName)
    {
        return ConfigChangeTracker.HasPendingChange(propertyName);
    }

    public Task OnStagedValueChanged()
    {
        StatusMessage = null;
        return InvokeAsync(StateHasChanged);
    }

    public Task Undo(string propertyName)
    {
        ConfigChangeTracker.Undo(propertyName);
        StatusMessage = null;
        return InvokeAsync(StateHasChanged);
    }

    protected void UndoAllStagedChanges()
    {
        if (!HasPendingChanges)
        {
            return;
        }

        ConfigChangeTracker.UndoAllStagedChanges();
        StatusMessage = "All staged changes were undone.";
    }

    protected async Task ApplyStagedChanges()
    {
        if (!HasPendingChanges)
        {
            return;
        }

        await ConfigChangeTracker.ApplyStagedChanges();
        StatusMessage = "Staged settings applied to the server.";
    }

    protected void SaveChangesToDisk()
    {
        if (!CanSaveToDisk)
        {
            return;
        }

        ConfigChangeTracker.SaveChangesToDisk();
        StatusMessage = "Applied settings saved to config.json.";
    }
}
