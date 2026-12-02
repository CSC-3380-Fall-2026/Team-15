using Godot;
namespace BeyondTheGoodbye;
public static class LevelCatalog
{
 public static readonly string[][] RoomPaths = new string[][] {
  new string[] { "res://Scenes/Levels/Level1/01_Threshold.tscn", "res://Scenes/Levels/Level1/02_The_Set_Table.tscn", "res://Scenes/Levels/Level1/03_The_Quiet_Font.tscn", "res://Scenes/Levels/Level1/04_Porcelain_Gallery.tscn", "res://Scenes/Levels/Level1/05_Reliquary.tscn", "res://Scenes/Levels/Level1/06_Curtained_Hall.tscn", "res://Scenes/Levels/Level1/07_The_Empty_Chair.tscn", "res://Scenes/Levels/Level1/08_The_Silent_Host.tscn" },
  new string[] { "res://Scenes/Levels/Level2/01_Furnace_Steps.tscn", "res://Scenes/Levels/Level2/02_Hall_of_Embers.tscn", "res://Scenes/Levels/Level2/03_The_Cooling_Well.tscn", "res://Scenes/Levels/Level2/04_Cinder_Crossing.tscn", "res://Scenes/Levels/Level2/05_Sealed_Letters.tscn", "res://Scenes/Levels/Level2/06_Scorched_Gallery.tscn", "res://Scenes/Levels/Level2/07_The_Iron_Gate.tscn", "res://Scenes/Levels/Level2/08_The_Ember_Knight.tscn" },
  new string[] { "res://Scenes/Levels/Level3/01_Low_Water.tscn", "res://Scenes/Levels/Level3/02_Hall_of_Reflections.tscn", "res://Scenes/Levels/Level3/03_Moonwell.tscn", "res://Scenes/Levels/Level3/04_Sunken_Shelves.tscn", "res://Scenes/Levels/Level3/05_The_Letter_Vault.tscn", "res://Scenes/Levels/Level3/06_Silent_Current.tscn", "res://Scenes/Levels/Level3/07_Tidal_Passage.tscn", "res://Scenes/Levels/Level3/08_The_Mourning_Tide.tscn" },
  new string[] { "res://Scenes/Levels/Level4/01_First_Light.tscn", "res://Scenes/Levels/Level4/02_The_Unchosen_Path.tscn", "res://Scenes/Levels/Level4/03_The_Warm_Hearth.tscn", "res://Scenes/Levels/Level4/04_Framed_Memories.tscn", "res://Scenes/Levels/Level4/05_Keepsake_Room.tscn", "res://Scenes/Levels/Level4/06_Threaded_Garden.tscn", "res://Scenes/Levels/Level4/07_The_Last_Promise.tscn", "res://Scenes/Levels/Level4/08_The_Weaver_of_If.tscn" },
 };
 public static LevelDef[] Create() => new LevelDef[] {
  new LevelDef { Id = 0, Name = "The House of Stillness", Memory = "An empty chair can hold a memory without holding you still.", FloorColor = "a79cab", AccentColor = "bba8ff", Rooms = LoadRooms(0) },
  new LevelDef { Id = 1, Name = "The Furnace of Ash", Memory = "Feel the anger. Let it pass without choosing your next step.", FloorColor = "887b76", AccentColor = "ff869b", Rooms = LoadRooms(1) },
  new LevelDef { Id = 2, Name = "The Drowned Archive", Memory = "The letters remain. Their love is not lost beneath the tide.", FloorColor = "728f9e", AccentColor = "68ddeb", Rooms = LoadRooms(2) },
  new LevelDef { Id = 3, Name = "The Garden of Almost", Memory = "You cannot rewrite yesterday. You can carry love into tomorrow.", FloorColor = "9b88a8", AccentColor = "7ce4bd", Rooms = LoadRooms(3) },
 };
 private static RoomDef[] LoadRooms(int level) { var result = new RoomDef[RoomPaths[level].Length]; for(int i=0;i<result.Length;i++) result[i]=ReadRoom(level,i); return result; }
 public static RoomDef ReadRoom(int level,int room) { var layout=GD.Load<PackedScene>(RoomPaths[level][room]).Instantiate<RoomLayout>(); var result=layout.ToDefinition(); layout.Free(); return result; }
}
