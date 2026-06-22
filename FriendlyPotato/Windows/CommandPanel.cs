using System;
using Dalamud.Bindings.ImGui;
using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace FriendlyPotato.Windows;

internal class CommandPanel : Window, IDisposable
{
    public readonly Configuration Config;

    private static IGameGui GameGui => FriendlyPotato.GameGui;
    private static IAddonLifecycle AL => FriendlyPotato.AddonLifecycle;

    public CommandPanel(Configuration config) : base("FriendlyPotatoCommandPanel")
    {
        this.Config = config;

        Flags = ImGuiWindowFlags.NoBackground
            | ImGuiWindowFlags.NoDecoration
            | ImGuiWindowFlags.NoFocusOnAppearing
            | ImGuiWindowFlags.NoScrollbar
            | ImGuiWindowFlags.NoMove
            | ImGuiWindowFlags.NoResize;
        RespectCloseHotkey = false;
        DisableWindowSounds = true;

        AL.RegisterListener(AddonEvent.PostOpen, "QuickPanel", PanelDrawing);
        AL.RegisterListener(AddonEvent.PostSetup, "QuickPanel", PanelPostSetup);
        AL.RegisterListener(AddonEvent.PostClose, "QuickPanel", PanelClosed);
        AL.RegisterListener(AddonEvent.PreHide, "QuickPanel", PanelHiding);
        AL.RegisterListener(AddonEvent.PostShow, "QuickPanel", PanelShowing);

        FriendlyPotato.ClientState.Logout += OnLogout;

        var qp = GameGui.GetAddonByName("QuickPanel");
        if (qp != nint.Zero && qp.IsVisible && !this.IsOpen)
            this.Toggle();
    }

    public void Dispose()
    {
        AL.UnregisterListener(AddonEvent.PreDraw, "QuickPanel", PanelDrawing);
        AL.UnregisterListener(AddonEvent.PostSetup, "QuickPanel", PanelPostSetup);
        AL.UnregisterListener(AddonEvent.PostClose, "QuickPanel", PanelClosed);
        AL.UnregisterListener(AddonEvent.PreHide, "QuickPanel", PanelHiding);
        AL.UnregisterListener(AddonEvent.PostShow, "QuickPanel", PanelShowing);
    }

    private void PanelShowing(AddonEvent type, AddonArgs args)
    {
        if (!this.IsOpen)
            this.Toggle();
    }

    private void PanelHiding(AddonEvent type, AddonArgs args)
    {
        if (this.IsOpen)
            this.Toggle();
    }

    private void OnLogout(int type, int code)
    {
        if (this.IsOpen)
            this.Toggle();
    }

    private void PanelDrawing(AddonEvent type, AddonArgs args)
    {
        if (!this.IsOpen)
            this.Toggle();
    }

    private void PanelClosed(AddonEvent type, AddonArgs args)
    {
        if (this.IsOpen)
            this.Toggle();
    }

    private void PanelPostSetup(AddonEvent type, AddonArgs args)
    {
        TogglePreventClose(Config.RestoreCommandPanel);
    }

    public override void PreDraw()
    {
        base.PreDraw();

        var addonPtr = GameGui.GetAddonByName("QuickPanel");
        if (addonPtr == nint.Zero)
            return;
        Position = addonPtr.Position;
    }

    public override void Draw()
    {
        var restoreCommandPanel = Config.RestoreCommandPanel;
        if (ImGui.Checkbox("Locked", ref restoreCommandPanel))
        {
            Config.RestoreCommandPanel = restoreCommandPanel;
            TogglePreventClose(restoreCommandPanel);
            Config.Save();
        }
    }

    public override void PostDraw()
    {
        ImGui.GetStyle().ScaleAllSizes(1f);
    }

    private unsafe void TogglePreventClose(bool preventClose)
    {
        var addonPtr = (AtkUnitBase*)GameGui.GetAddonByName("QuickPanel").Address;
        if (addonPtr == null)
            return;

        const uint preventCloseFlag = 0x1000000;

        if (preventClose)
        {
            addonPtr->Flags1B4 |= preventCloseFlag;
        }
        else
        {
            addonPtr->Flags1B4 &= ~preventCloseFlag;
        }
    }
}
