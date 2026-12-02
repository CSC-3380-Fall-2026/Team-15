namespace BeyondTheGoodbye;

public static class ArtCatalog
{
    public static ActorArt[] Create() => new ActorArt[]
    {
        new ActorArt
        {
            Id = "guardian",
            Texture = "res://Art/Actors/guardian.svg",
            AuthoredFrames = 36,
            Slots = 48,
            Animations = new AnimationDef[]
            {
                new AnimationDef
                {
                    Name = "idle",
                    Frames = new int[] { 0, 1, 2, 3 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move",
                    Frames = new int[] { 4, 5, 6, 7 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack",
                    Frames = new int[] { 8, 9, 10, 11 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "hurt",
                    Frames = new int[] { 12, 13, 14, 15 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "death",
                    Frames = new int[] { 16, 17, 18, 19 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "dodge",
                    Frames = new int[] { 20, 21, 22, 23 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "skill1",
                    Frames = new int[] { 24, 25, 26, 27 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "skill2",
                    Frames = new int[] { 28, 29, 30, 31 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "skill3",
                    Frames = new int[] { 32, 33, 34, 35 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "passive",
                    Frames = new int[] { 36, 37, 38, 39 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "idle_back",
                    Frames = new int[] { 40, 41, 42, 43 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move_back",
                    Frames = new int[] { 44, 45, 46, 47 },
                    Fps = 11,
                    Loop = true
                }
            }
        },
        new ActorArt
        {
            Id = "ranger",
            Texture = "res://Art/Actors/ranger.svg",
            AuthoredFrames = 36,
            Slots = 48,
            Animations = new AnimationDef[]
            {
                new AnimationDef
                {
                    Name = "idle",
                    Frames = new int[] { 0, 1, 2, 3 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move",
                    Frames = new int[] { 4, 5, 6, 7 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack",
                    Frames = new int[] { 8, 9, 10, 11 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "hurt",
                    Frames = new int[] { 12, 13, 14, 15 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "death",
                    Frames = new int[] { 16, 17, 18, 19 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "dodge",
                    Frames = new int[] { 20, 21, 22, 23 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "skill1",
                    Frames = new int[] { 24, 25, 26, 27 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "skill2",
                    Frames = new int[] { 28, 29, 30, 31 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "skill3",
                    Frames = new int[] { 32, 33, 34, 35 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "passive",
                    Frames = new int[] { 36, 37, 38, 39 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "idle_back",
                    Frames = new int[] { 40, 41, 42, 43 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move_back",
                    Frames = new int[] { 44, 45, 46, 47 },
                    Fps = 11,
                    Loop = true
                }
            }
        },
        new ActorArt
        {
            Id = "arcanist",
            Texture = "res://Art/Actors/arcanist.svg",
            AuthoredFrames = 36,
            Slots = 48,
            Animations = new AnimationDef[]
            {
                new AnimationDef
                {
                    Name = "idle",
                    Frames = new int[] { 0, 1, 2, 3 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move",
                    Frames = new int[] { 4, 5, 6, 7 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack",
                    Frames = new int[] { 8, 9, 10, 11 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "hurt",
                    Frames = new int[] { 12, 13, 14, 15 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "death",
                    Frames = new int[] { 16, 17, 18, 19 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "dodge",
                    Frames = new int[] { 20, 21, 22, 23 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "skill1",
                    Frames = new int[] { 24, 25, 26, 27 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "skill2",
                    Frames = new int[] { 28, 29, 30, 31 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "skill3",
                    Frames = new int[] { 32, 33, 34, 35 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "passive",
                    Frames = new int[] { 36, 37, 38, 39 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "idle_back",
                    Frames = new int[] { 40, 41, 42, 43 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move_back",
                    Frames = new int[] { 44, 45, 46, 47 },
                    Fps = 11,
                    Loop = true
                }
            }
        },
        new ActorArt
        {
            Id = "echo",
            Texture = "res://Art/Actors/echo.svg",
            AuthoredFrames = 24,
            Slots = 32,
            Animations = new AnimationDef[]
            {
                new AnimationDef
                {
                    Name = "idle",
                    Frames = new int[] { 0, 1, 2, 3 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move",
                    Frames = new int[] { 4, 5, 6, 7 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack",
                    Frames = new int[] { 8, 9, 10, 11 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "hurt",
                    Frames = new int[] { 12, 13, 14, 15 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "death",
                    Frames = new int[] { 16, 17, 18, 19 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "charge",
                    Frames = new int[] { 20, 21, 22, 23 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "cast",
                    Frames = new int[] { 24, 25, 26, 27 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "recover",
                    Frames = new int[] { 28, 29, 30, 31 },
                    Fps = 11,
                    Loop = true
                }
            }
        },
        new ActorArt
        {
            Id = "stalker",
            Texture = "res://Art/Actors/stalker.svg",
            AuthoredFrames = 24,
            Slots = 32,
            Animations = new AnimationDef[]
            {
                new AnimationDef
                {
                    Name = "idle",
                    Frames = new int[] { 0, 1, 2, 3 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move",
                    Frames = new int[] { 4, 5, 6, 7 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack",
                    Frames = new int[] { 8, 9, 10, 11 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "hurt",
                    Frames = new int[] { 12, 13, 14, 15 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "death",
                    Frames = new int[] { 16, 17, 18, 19 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "charge",
                    Frames = new int[] { 20, 21, 22, 23 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "cast",
                    Frames = new int[] { 24, 25, 26, 27 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "recover",
                    Frames = new int[] { 28, 29, 30, 31 },
                    Fps = 11,
                    Loop = true
                }
            }
        },
        new ActorArt
        {
            Id = "archer",
            Texture = "res://Art/Actors/archer.svg",
            AuthoredFrames = 24,
            Slots = 32,
            Animations = new AnimationDef[]
            {
                new AnimationDef
                {
                    Name = "idle",
                    Frames = new int[] { 0, 1, 2, 3 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move",
                    Frames = new int[] { 4, 5, 6, 7 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack",
                    Frames = new int[] { 8, 9, 10, 11 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "hurt",
                    Frames = new int[] { 12, 13, 14, 15 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "death",
                    Frames = new int[] { 16, 17, 18, 19 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "charge",
                    Frames = new int[] { 20, 21, 22, 23 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "cast",
                    Frames = new int[] { 24, 25, 26, 27 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "recover",
                    Frames = new int[] { 28, 29, 30, 31 },
                    Fps = 11,
                    Loop = true
                }
            }
        },
        new ActorArt
        {
            Id = "wisp",
            Texture = "res://Art/Actors/wisp.svg",
            AuthoredFrames = 24,
            Slots = 32,
            Animations = new AnimationDef[]
            {
                new AnimationDef
                {
                    Name = "idle",
                    Frames = new int[] { 0, 1, 2, 3 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move",
                    Frames = new int[] { 4, 5, 6, 7 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack",
                    Frames = new int[] { 8, 9, 10, 11 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "hurt",
                    Frames = new int[] { 12, 13, 14, 15 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "death",
                    Frames = new int[] { 16, 17, 18, 19 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "charge",
                    Frames = new int[] { 20, 21, 22, 23 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "cast",
                    Frames = new int[] { 24, 25, 26, 27 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "recover",
                    Frames = new int[] { 28, 29, 30, 31 },
                    Fps = 11,
                    Loop = true
                }
            }
        },
        new ActorArt
        {
            Id = "sentinel",
            Texture = "res://Art/Actors/sentinel.svg",
            AuthoredFrames = 24,
            Slots = 28,
            Animations = new AnimationDef[]
            {
                new AnimationDef
                {
                    Name = "idle",
                    Frames = new int[] { 0, 1, 2, 3 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move",
                    Frames = new int[] { 4, 5, 6, 7 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack",
                    Frames = new int[] { 8, 9, 10, 11 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "hurt",
                    Frames = new int[] { 12, 13, 14, 15 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "death",
                    Frames = new int[] { 16, 17, 18 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "charge",
                    Frames = new int[] { 19, 20, 21 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "cast",
                    Frames = new int[] { 22, 23, 24 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "recover",
                    Frames = new int[] { 25, 26, 27 },
                    Fps = 11,
                    Loop = true
                }
            }
        },
        new ActorArt
        {
            Id = "bomber",
            Texture = "res://Art/Actors/bomber.svg",
            AuthoredFrames = 24,
            Slots = 24,
            Animations = new AnimationDef[]
            {
                new AnimationDef
                {
                    Name = "idle",
                    Frames = new int[] { 0, 1, 2 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move",
                    Frames = new int[] { 3, 4, 5 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack",
                    Frames = new int[] { 6, 7, 8 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "hurt",
                    Frames = new int[] { 9, 10, 11 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "death",
                    Frames = new int[] { 12, 13, 14 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "charge",
                    Frames = new int[] { 15, 16, 17 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "cast",
                    Frames = new int[] { 18, 19, 20 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "recover",
                    Frames = new int[] { 21, 22, 23 },
                    Fps = 11,
                    Loop = true
                }
            }
        },
        new ActorArt
        {
            Id = "healer",
            Texture = "res://Art/Actors/healer.svg",
            AuthoredFrames = 24,
            Slots = 24,
            Animations = new AnimationDef[]
            {
                new AnimationDef
                {
                    Name = "idle",
                    Frames = new int[] { 0, 1, 2 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move",
                    Frames = new int[] { 3, 4, 5 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack",
                    Frames = new int[] { 6, 7, 8 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "hurt",
                    Frames = new int[] { 9, 10, 11 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "death",
                    Frames = new int[] { 12, 13, 14 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "charge",
                    Frames = new int[] { 15, 16, 17 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "cast",
                    Frames = new int[] { 18, 19, 20 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "recover",
                    Frames = new int[] { 21, 22, 23 },
                    Fps = 11,
                    Loop = true
                }
            }
        },
        new ActorArt
        {
            Id = "brute",
            Texture = "res://Art/Actors/brute.svg",
            AuthoredFrames = 24,
            Slots = 24,
            Animations = new AnimationDef[]
            {
                new AnimationDef
                {
                    Name = "idle",
                    Frames = new int[] { 0, 1, 2 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move",
                    Frames = new int[] { 3, 4, 5 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack",
                    Frames = new int[] { 6, 7, 8 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "hurt",
                    Frames = new int[] { 9, 10, 11 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "death",
                    Frames = new int[] { 12, 13, 14 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "charge",
                    Frames = new int[] { 15, 16, 17 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "cast",
                    Frames = new int[] { 18, 19, 20 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "recover",
                    Frames = new int[] { 21, 22, 23 },
                    Fps = 11,
                    Loop = true
                }
            }
        },
        new ActorArt
        {
            Id = "keeper",
            Texture = "res://Art/Actors/keeper.svg",
            AuthoredFrames = 36,
            Slots = 36,
            Animations = new AnimationDef[]
            {
                new AnimationDef
                {
                    Name = "idle",
                    Frames = new int[] { 0, 1, 2 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move",
                    Frames = new int[] { 3, 4, 5 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack",
                    Frames = new int[] { 6, 7, 8 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "hurt",
                    Frames = new int[] { 9, 10, 11 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "death",
                    Frames = new int[] { 12, 13, 14 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "charge",
                    Frames = new int[] { 15, 16, 17 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "cast",
                    Frames = new int[] { 18, 19, 20 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "recover",
                    Frames = new int[] { 21, 22, 23 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "phase2",
                    Frames = new int[] { 24, 25, 26 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack2",
                    Frames = new int[] { 27, 28, 29 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "attack3",
                    Frames = new int[] { 30, 31, 32 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "victory",
                    Frames = new int[] { 33, 34, 35 },
                    Fps = 11,
                    Loop = true
                }
            }
        },
        new ActorArt
        {
            Id = "huntsman",
            Texture = "res://Art/Actors/huntsman.svg",
            AuthoredFrames = 36,
            Slots = 36,
            Animations = new AnimationDef[]
            {
                new AnimationDef
                {
                    Name = "idle",
                    Frames = new int[] { 0, 1, 2 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move",
                    Frames = new int[] { 3, 4, 5 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack",
                    Frames = new int[] { 6, 7, 8 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "hurt",
                    Frames = new int[] { 9, 10, 11 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "death",
                    Frames = new int[] { 12, 13, 14 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "charge",
                    Frames = new int[] { 15, 16, 17 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "cast",
                    Frames = new int[] { 18, 19, 20 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "recover",
                    Frames = new int[] { 21, 22, 23 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "phase2",
                    Frames = new int[] { 24, 25, 26 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack2",
                    Frames = new int[] { 27, 28, 29 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "attack3",
                    Frames = new int[] { 30, 31, 32 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "victory",
                    Frames = new int[] { 33, 34, 35 },
                    Fps = 11,
                    Loop = true
                }
            }
        },
        new ActorArt
        {
            Id = "choir",
            Texture = "res://Art/Actors/choir.svg",
            AuthoredFrames = 28,
            Slots = 28,
            Animations = new AnimationDef[]
            {
                new AnimationDef
                {
                    Name = "idle",
                    Frames = new int[] { 0, 1, 2 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move",
                    Frames = new int[] { 3, 4, 5 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack",
                    Frames = new int[] { 6, 7, 8 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "hurt",
                    Frames = new int[] { 9, 10, 11 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "death",
                    Frames = new int[] { 12, 13 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "charge",
                    Frames = new int[] { 14, 15 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "cast",
                    Frames = new int[] { 16, 17 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "recover",
                    Frames = new int[] { 18, 19 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "phase2",
                    Frames = new int[] { 20, 21 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack2",
                    Frames = new int[] { 22, 23 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "attack3",
                    Frames = new int[] { 24, 25 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "victory",
                    Frames = new int[] { 26, 27 },
                    Fps = 11,
                    Loop = true
                }
            }
        },
        new ActorArt
        {
            Id = "farewell",
            Texture = "res://Art/Actors/farewell.svg",
            AuthoredFrames = 24,
            Slots = 24,
            Animations = new AnimationDef[]
            {
                new AnimationDef
                {
                    Name = "idle",
                    Frames = new int[] { 0, 1 },
                    Fps = 7,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "move",
                    Frames = new int[] { 2, 3 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack",
                    Frames = new int[] { 4, 5 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "hurt",
                    Frames = new int[] { 6, 7 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "death",
                    Frames = new int[] { 8, 9 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "charge",
                    Frames = new int[] { 10, 11 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "cast",
                    Frames = new int[] { 12, 13 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "recover",
                    Frames = new int[] { 14, 15 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "phase2",
                    Frames = new int[] { 16, 17 },
                    Fps = 11,
                    Loop = true
                },
                new AnimationDef
                {
                    Name = "attack2",
                    Frames = new int[] { 18, 19 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "attack3",
                    Frames = new int[] { 20, 21 },
                    Fps = 11,
                    Loop = false
                },
                new AnimationDef
                {
                    Name = "victory",
                    Frames = new int[] { 22, 23 },
                    Fps = 11,
                    Loop = true
                }
            }
        }
    };
}
