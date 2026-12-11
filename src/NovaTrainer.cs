using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GTA;
using GTA.Math;
using GTA.Native;
using GTA.UI;
using Screen = GTA.UI.Screen;

public sealed class NovaTrainer : Script
{
    private bool menuOpen;
    private int selected;
    private int lastInput;
    private bool godMode;
    private bool neverWanted;
    private bool superJump;
    private bool fastRun;
    private readonly string[] items = {
        "PLAYER: GOD MODE", "PLAYER: SUPER JUMP", "PLAYER: FAST RUN",
        "POLICE: NEVER WANTED", "POLICE: CLEAR WANTED LEVEL",
        "WEAPONS: GIVE WEAPON SET", "VEHICLES: SPAWN ADDER",
        "VEHICLES: SPAWN SULTAN", "WORLD: CLEAR WEATHER",
        "WORLD: NIGHT", "TELEPORT: WAYPOINT", "CLOSE MENU"
    };

    public NovaTrainer()
    {
        Interval = 0;
        Tick += OnTick;
        KeyDown += OnKeyDown;
        Aborted += OnAborted;
        Notification("NOVA TRAINER ULTRA loaded. Press F7.");
    }

    private void OnAborted(object sender, EventArgs e) { }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (Game.GameTime - lastInput < 140) return;
        if (e.KeyCode == Keys.F7)
        {
            menuOpen = !menuOpen;
            lastInput = Game.GameTime;
            if (menuOpen) DrawMenu();
            else Screen.ShowSubtitle("~b~NOVA TRAINER~s~ closed", 1500);
            return;
        }
        if (!menuOpen) return;

        if (e.KeyCode == Keys.Up) { selected = (selected - 1 + items.Length) % items.Length; DrawMenu(); }
        else if (e.KeyCode == Keys.Down) { selected = (selected + 1) % items.Length; DrawMenu(); }
        else if (e.KeyCode == Keys.Enter) { ExecuteSelected(); DrawMenu(); }
        else if (e.KeyCode == Keys.Back) { menuOpen = false; Screen.ShowSubtitle("~b~NOVA TRAINER~s~ closed", 1500); }
        lastInput = Game.GameTime;
    }

    private void OnTick(object sender, EventArgs e)
    {
        if (godMode && Game.Player.Character.Exists())
        {
            Function.Call(Hash.SET_ENTITY_INVINCIBLE, Game.Player.Character.Handle, true);
            Function.Call(Hash.SET_ENTITY_HEALTH, Game.Player.Character.Handle, Game.Player.Character.MaxHealth);
        }
        if (neverWanted) Function.Call(Hash.SET_PLAYER_WANTED_LEVEL, Game.Player.Handle, 0, false);
        if (superJump) Function.Call(Hash.SET_SUPER_JUMP_THIS_FRAME, Game.Player.Handle);
        if (fastRun) Function.Call(Hash.SET_RUN_SPRINT_MULTIPLIER_FOR_PLAYER, Game.Player.Handle, 1.49f);
        if (menuOpen) DrawMenu();
    }

    private void DrawMenu()
    {
        string header = "~b~N O V A   T R A I N E R   U L T R A~s~\n~c~LEGACY  |  STORY MODE  |  F7~s~\n\n";
        string body = "";
        for (int i = 0; i < items.Length; i++)
        {
            string marker = i == selected ? "~b~> " : "~c~  ";
            body += marker + items[i] + (i == selected ? "~s~" : "") + "\n";
        }
        body += "\n~c~UP/DOWN: SELECT   ENTER: ACTIVATE   BACKSPACE: CLOSE~s~";
        Screen.ShowSubtitle(header + body, 1100);
    }

    private void ExecuteSelected()
    {
        Ped p = Game.Player.Character;
        switch (selected)
        {
            case 0:
                godMode = !godMode;
                Function.Call(Hash.SET_ENTITY_INVINCIBLE, p.Handle, godMode);
                NotifyState("GOD MODE", godMode);
                break;
            case 1: superJump = !superJump; NotifyState("SUPER JUMP", superJump); break;
            case 2: fastRun = !fastRun; Function.Call(Hash.SET_RUN_SPRINT_MULTIPLIER_FOR_PLAYER, Game.Player.Handle, fastRun ? 1.49f : 1.0f); NotifyState("FAST RUN", fastRun); break;
            case 3: neverWanted = !neverWanted; if (neverWanted) Function.Call(Hash.SET_PLAYER_WANTED_LEVEL, Game.Player.Handle, 0, false); NotifyState("NEVER WANTED", neverWanted); break;
            case 4: Function.Call(Hash.CLEAR_PLAYER_WANTED_LEVEL, Game.Player.Handle); Notification("Wanted level cleared."); break;
            case 5: GiveWeaponSet(); break;
            case 6: SpawnVehicle("adder"); break;
            case 7: SpawnVehicle("sultan"); break;
            case 8: Function.Call(Hash.SET_WEATHER_TYPE_NOW_PERSIST, "CLEAR"); Notification("Weather: CLEAR"); break;
            case 9: Function.Call(Hash.SET_CLOCK_TIME, 0, 0, 0); Notification("Time set to midnight."); break;
            case 10: TeleportToWaypoint(); break;
            case 11: menuOpen = false; break;
        }
    }

    private void GiveWeaponSet()
    {
        Ped p = Game.Player.Character;
        string[] weapons = { "WEAPON_PISTOL", "WEAPON_MICROSMG", "WEAPON_CARBINERIFLE", "WEAPON_PUMPSHOTGUN", "WEAPON_SNIPERRIFLE", "WEAPON_GRENADE" };
        foreach (string weapon in weapons)
        {
            int hash = Function.Call<int>(Hash.GET_HASH_KEY, weapon);
            Function.Call(Hash.GIVE_WEAPON_TO_PED, p.Handle, hash, 250, false, true);
        }
        Notification("Weapon set delivered.");
    }

    private void SpawnVehicle(string modelName)
    {
        Model model = new Model(modelName);
        if (!model.IsInCdImage || !model.IsValid || !model.IsVehicle) { Notification("Vehicle model unavailable: " + modelName); return; }
        model.Request(1000);
        if (!model.IsLoaded) { Notification("Could not load vehicle model."); return; }
        Ped p = Game.Player.Character;
        Vector3 pos = p.Position + p.ForwardVector * 5.0f;
        Vehicle v = World.CreateVehicle(model, pos, p.Heading);
        if (v != null && v.Exists())
        {
            v.PlaceOnGround();
            p.SetIntoVehicle(v, VehicleSeat.Driver);
            Notification("Spawned: " + modelName.ToUpperInvariant());
        }
        model.MarkAsNoLongerNeeded();
    }

    private void TeleportToWaypoint()
    {
        int blip = Function.Call<int>(Hash.GET_FIRST_BLIP_INFO_ID, 8);
        if (!Function.Call<bool>(Hash.DOES_BLIP_EXIST, blip)) { Notification("Set a waypoint first."); return; }
        Vector3 dest = Function.Call<Vector3>(Hash.GET_BLIP_INFO_ID_COORD, blip);
        Game.Player.Character.Position = new Vector3(dest.X, dest.Y, dest.Z + 1.0f);
        Notification("Teleported to waypoint.");
    }

    private void NotifyState(string name, bool enabled) { Notification(name + (enabled ? " ENABLED" : " DISABLED")); }
    private void Notification(string message) { Screen.ShowSubtitle("~b~NOVA~s~  " + message, 2500); }
}
