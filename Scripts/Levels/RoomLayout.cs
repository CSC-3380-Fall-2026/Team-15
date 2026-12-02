using Godot;
using System.Linq;

namespace BeyondTheGoodbye;

// A room is an editable scene. Runtime combat reads these nodes and Inspector values.
[Tool]
public partial class RoomLayout : Node2D
{
	[Export] public int LevelIndex { get; set; }
	[Export] public int RoomIndex { get; set; }
	[Export] public int RoomId { get; set; }
	[Export] public string RoomTitle { get; set; } = "Room";
	[Export] public string RoomKind { get; set; } = "combat";
	[Export] public int ChestCount { get; set; }
	[Export] public int[] Links { get; set; } = System.Array.Empty<int>();
	[Export] public string[] EnemyIds { get; set; } = System.Array.Empty<string>();

	public RoomDef ToDefinition()
	{
		return new RoomDef
		{
			Id = RoomId,
			Name = RoomTitle,
			Kind = RoomKind,
			Chests = ChestCount,
			Links = Links,
			Enemies = EnemyIds,
			PlayerSpawn = GetNode<Marker2D>("Spawns/Player").Position,
			BossSpawn = GetNode<Marker2D>("Spawns/Boss").Position,
			EnemySpawns = EnemyIds.Select((_, i) =>
				GetNodeOrNull<Marker2D>("Spawns/Enemy" + (i + 1))?.Position
				?? new Vector2(450 + i % 2 * 80, 145 + i * 85)).ToArray(),
			Obstacles = GetNode("Obstacles").GetChildren().OfType<ColorRect>()
				.Select(rect => new ObstacleDef
				{
					X = rect.Position.X, Y = rect.Position.Y,
					W = rect.Size.X, H = rect.Size.Y
				}).ToArray()
		};
	}

	public override void _Ready()
	{
		// F6 on a room scene starts this room with the Guardian for quick editing tests.
		if (Engine.IsEditorHint() || GetParent() != GetTree().Root)
			return;
		Callable.From(() =>
		{
			// Hide editor guides, not the root that also owns the live world.
			foreach (Node child in GetChildren())
				if (child is CanvasItem guide) guide.Visible = false;
			Main game = GD.Load<PackedScene>("res://Scenes/Main.tscn").Instantiate<Main>();
			AddChild(game);
			// Preview sessions never overwrite campaign saves.
			SaveStore.Path = "user://room-preview.json";
			game.NewRun("guardian", 0);
			game.LoadRoom(LevelIndex, RoomIndex);
		}).CallDeferred();
	}
}
