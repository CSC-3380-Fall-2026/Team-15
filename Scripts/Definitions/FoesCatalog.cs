namespace BeyondTheGoodbye;

public static class FoesCatalog
{
    public static FoeCatalog Create() => new FoeCatalog
    {
        Enemies = new EnemyDef[]
        {
            new EnemyDef
            {
                Id = "echo",
                Name = "Ashen Echo",
                Health = 52,
                Damage = 9,
                Speed = 67,
                Behavior = 0,
                Gold = 8
            },
            new EnemyDef
            {
                Id = "stalker",
                Name = "Briar Stalker",
                Health = 44,
                Damage = 12,
                Speed = 115,
                Behavior = 1,
                Gold = 10
            },
            new EnemyDef
            {
                Id = "archer",
                Name = "Hollow Archer",
                Health = 42,
                Damage = 10,
                Speed = 55,
                Behavior = 2,
                Gold = 12
            },
            new EnemyDef
            {
                Id = "wisp",
                Name = "Lantern Wisp",
                Health = 36,
                Damage = 10,
                Speed = 90,
                Behavior = 3,
                Gold = 14
            },
            new EnemyDef
            {
                Id = "sentinel",
                Name = "Iron Sentinel",
                Health = 90,
                Damage = 16,
                Speed = 44,
                Behavior = 4,
                Gold = 16
            },
            new EnemyDef
            {
                Id = "bomber",
                Name = "Cinder Vessel",
                Health = 40,
                Damage = 18,
                Speed = 82,
                Behavior = 5,
                Gold = 18
            },
            new EnemyDef
            {
                Id = "healer",
                Name = "Mourning Acolyte",
                Health = 56,
                Damage = 8,
                Speed = 48,
                Behavior = 6,
                Gold = 20
            },
            new EnemyDef
            {
                Id = "brute",
                Name = "Griefbound Brute",
                Health = 120,
                Damage = 21,
                Speed = 40,
                Behavior = 7,
                Gold = 22
            }
        },
        Bosses = new BossDef[]
        {
            new BossDef
            {
                Id = "keeper",
                Name = "The Silent Host",
                Health = 420,
                Damage = 17,
                Attacks = new string[] { "Porcelain Fan", "Reserved Seat", "Last Invitation" }
            },
            new BossDef
            {
                Id = "huntsman",
                Name = "The Ember Knight",
                Health = 560,
                Damage = 19,
                Attacks = new string[] { "Cinder Cleave", "Furnace Line", "Ashen Rush" }
            },
            new BossDef
            {
                Id = "choir",
                Name = "The Mourning Tide",
                Health = 680,
                Damage = 21,
                Attacks = new string[] { "Undertow", "Drowned Letters", "Lantern Pulse" }
            },
            new BossDef
            {
                Id = "farewell",
                Name = "The Weaver of If",
                Health = 840,
                Damage = 23,
                Attacks = new string[] { "Golden Threads", "Almost a Life", "Severance" }
            }
        },
        PhaseTrigger = "first_defeat",
        PhaseOneWait = 2.0f,
        PhaseTwoWait = 1.4f
    };
}
