using Godot;
using System;
using System.Linq;
using System.Collections.Generic;
namespace BeyondTheGoodbye;
public partial class Main
{
    private int _checks;
    private void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
        GD.Print("PASS " + (++_checks) + ": " + message);
    }
    public async void RunTests()
    {
        string originalSave = SaveStore.Path;
        SaveStore.Path = "user://four-level-tests.json";
        try
        {
            Check(GameData.Levels.Length == 4, "Four levels loaded");
            Check(GameData.Levels.Sum(l => l.Rooms.Length) == 32, "32 editable rooms loaded");
            Check(GameData.Foes.Bosses.Length == 4, "Four bosses loaded");
            Check(GameData.Classes.Length == 3 && GameData.Classes.Sum(c => c.Skills.Length) == 9, "Three classes and nine skills");
            Check(GameData.Foes.Enemies.Length == 8 && GameData.Items.Length == 12, "Eight enemies and twelve items");
            Check(GameData.Levels.SelectMany(l => l.Rooms).Select(r => r.Id).Distinct().Count() == 32, "Unique campaign room IDs");
            foreach (var art in GameData.Art)
                Check(GameData.GetFrames(art.Id).GetAnimationNames().Length > 0, "Animation resource: " + art.Id);
            for (int l = 0; l < 4; l++)
            {
                var rooms = GameData.Levels[l].Rooms;
                var reached = new HashSet<int>();
                var pending = new Queue<int>(); pending.Enqueue(0);
                while (pending.Count > 0)
                {
                    int n = pending.Dequeue();
                    if (!reached.Add(n)) continue;
                    foreach (int next in rooms[n].Links) pending.Enqueue(next);
                }
                Check(reached.Count == rooms.Length, "All rooms reachable: " + l);
                var edit = GD.Load<PackedScene>(LevelCatalog.RoomPaths[l][0]).Instantiate<RoomLayout>();
                edit.GetNode<ColorRect>("Obstacles/Obstacle1").Position = new Vector2(210, 160);
                edit.GetNode<ColorRect>("Obstacles/Obstacle1").Size = new Vector2(51, 72);
                edit.GetNode<Marker2D>("Spawns/Player").Position = new Vector2(100, 210);
                edit.GetNode<Marker2D>("Spawns/Enemy1").Position = new Vector2(490, 220);
                edit.GetNode<Marker2D>("Spawns/Boss").Position = new Vector2(480, 260);
                var changed = edit.ToDefinition();
                Check(changed.Obstacles[0].Rect == new Rect2(210, 160, 51, 72), "Obstacle edits reach data: " + l);
                Check(changed.PlayerSpawn == new Vector2(100, 210), "Player marker edits reach data: " + l);
                Check(changed.EnemySpawns[0] == new Vector2(490, 220), "Enemy marker edits reach data: " + l);
                Check(changed.BossSpawn == new Vector2(480, 260), "Boss marker edits reach data: " + l);
                edit.Free();
            }
            foreach (var c in GameData.Classes)
            {
                NewRun(c.Id, 0);
                Check(Hero.Def.Id == c.Id, "Playable class: " + c.Id);
                for (int l = 0; l < 4; l++)
                for (int r = 0; r < GameData.Levels[l].Rooms.Length; r++)
                {
                    LoadRoom(l, r);
                    Check(Room.Links.All(n => n >= 0 && n < 8), "Valid links: " + Room.Name);
                    Check(Hero.Position == Room.PlayerSpawn, "Runtime player spawn: " + Room.Name);
                    Check(Room.Obstacles.All(o => o.X >= 16 && o.Y >= 16 && o.X + o.W <= 624 && o.Y + o.H <= 496), "Obstacles inside walls: " + Room.Name);
                    Check(Room.EnemySpawns.Length == Room.Enemies.Length, "Enemy marker count: " + Room.Name);
                    Check(Enemies.Count == Room.Enemies.Length + (Room.Kind == "boss" ? 1 : 0), "Runtime encounter count: " + Room.Name);
                    if (Room.Kind == "boss") Check(Enemies.Single(e => e.IsBoss).Boss.Id == GameData.Foes.Bosses[l].Id, "Correct chapter boss: " + l);
                    Hero.Invulnerable = 999;
                    await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                }
                LoadRoom(0, 0);
                for (int skill = 0; skill < 3; skill++)
                {
                    Hero.Mana = c.MaxMana; Hero.Cooldowns[skill] = 0;
                    Check(Hero.UseSkill(skill), "Skill activates: " + c.Id + "/" + skill);
                    Check(Hero.Mana == c.MaxMana - c.Skills[skill].Cost, "Exact mana cost: " + c.Id + "/" + skill);
                    Check(!Hero.UseSkill(skill), "Cooldown rejects repeat: " + c.Id + "/" + skill);
                    Hero.Cooldowns[skill] = 0; Hero.Mana = 0;
                    Check(!Hero.UseSkill(skill), "Insufficient mana rejected: " + c.Id + "/" + skill);
                }
                Hero.Mana = c.MaxMana;
            }
            NewRun("guardian", 0);
            for (int l = 0; l < 4; l++)
            {
                LoadRoom(l, 7); Hero.Invulnerable = 999;
                var boss = Enemies.Single(e => e.IsBoss);
                int gold = Run.Gold;
                boss.Hit(999999);
                Check(boss.Reviving && !Run.Bosses.Contains(l), "Protected revival: " + l);
                Check(Run.Gold == gold, "No premature rewards: " + l);
                boss.Hit(999999);
                Check(boss.Reviving, "Extra damage cannot skip revival: " + l);
                await ToSignal(GetTree().CreateTimer(2.7f), SceneTreeTimer.SignalName.Timeout);
                Check(boss.PhaseTwo && boss.Health == boss.MaxHealth, "Second phase full health: " + l);
                boss.Hit(999999);
                Check(Run.Bosses.Contains(l), "Boss completion: " + l);
                Check(Run.Cleared.Contains(Room.Id), "Boss room clears: " + l);
                AdvanceChapter();
                Check(l < 3 ? Run.Level == l + 1 && !Run.Completed : Run.Completed && Screen == "ending", "Full progression: " + l);
            }
            Check(SaveStore.Write(Run, out string error), "Completed save writes: " + error);
            var restored = SaveStore.Load(out error);
            Check(restored != null && restored.Level == 3 && restored.Completed && restored.Bosses.Count == 4, "Level 4 save round trip: " + error);
            restored.Level = 4;
            Check(!SaveStore.Validate(restored), "Out-of-range chapter rejected");
            GD.Print("FOUR_LEVEL_TESTS_PASSED " + _checks);
            GetTree().Quit(0);
        }
        catch (Exception ex) { GD.PrintErr(ex); GetTree().Quit(1); }
        finally { SaveStore.Path = originalSave; }
    }
    // Explicit verification modes do not write the campaign save.
    public async void CaptureVerification()
    {
        _testMode = true;
        string directory = ProjectSettings.GlobalizePath("res://Verification");
        System.IO.Directory.CreateDirectory(directory);
        async System.Threading.Tasks.Task Capture(string name)
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            GetViewport().GetTexture().GetImage().SavePng(directory + "/" + name + ".png");
        }
        if (OS.GetCmdlineUserArgs().Contains("--capture-room-preview"))
        {
            await ToSignal(GetTree().CreateTimer(.4f), SceneTreeTimer.SignalName.Timeout);
            await Capture("room-preview");
            GD.Print("PREVIEW_VISIBLE " + World.IsVisibleInTree() + " LEVEL " + Run.Level);
            GetTree().Quit(World.IsVisibleInTree() ? 0 : 1);
            return;
        }
        await Capture("title");
        ShowClassSelection(); await Capture("classes");
        NewRun("guardian", 0);
        for (int l = 0; l < 4; l++)
        {
            LoadRoom(l, 0); Hero.Invulnerable = 999;
            await Capture("level-" + (l + 1));
            LoadRoom(l, 7); Hero.Invulnerable = 999;
            await Capture("boss-" + (l + 1));
        }
        ShowInventory(); await Capture("inventory");
        ShowSettings(true); await Capture("settings");
        ShowEnding(); await Capture("ending");
        ShowCredits(); await Capture("credits");
        GetTree().Quit(0);
    }
}
