using Godot;
using Godot.Collections;

[GlobalClass]
public partial class DungeonSpawnData : Resource
{
    [Export] public Array<string> Floor1 = new();
    [Export] public Array<string> Floor2 = new();
    [Export] public Array<string> Floor3 = new();
    [Export] public Array<string> Floor4 = new();

    public Array<string> GetEnemies(int floor)
    {
        Array<string> allEnemies = new();
        
        for (int i=0; i<=floor; i++)
        {
            if (floor == 4)
            {
                allEnemies.AddRange(Floor4);
                break;
            }

            switch (i)
            {
                case 1:
                    allEnemies.AddRange(Floor1);
                    break;
                case 2:
                    allEnemies.AddRange(Floor2);
                    break;
                case 3:
                    allEnemies.AddRange(Floor3);
                    break;
                default:
                    GD.PrintErr($"Error: No floor '{floor}'!");
                    break;
            }
        }

        return allEnemies;
    }
}