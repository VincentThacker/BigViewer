using System.Text.Json;

namespace BigViewer.Parser
{
    public static class Common
    {
        public static string GetNameOfGeneralSection(int sectionNumber)
        {
            return sectionNumber switch
            {
                0 => "image",
                1 => "audio",
                2 => "binary",
                3 => "requirements",
                _ => throw new ArgumentOutOfRangeException("Invalid section!")
            };
        }

        public static Node? CreateReference(int objectScriptSection)
        {
            return objectScriptSection switch
            {
                2 => new Armor(),
                3 => new Bullet(),
                4 => new DailyBonus(),
                5 => new Enemy(),
                6 => new Gun(),
                7 => new Level(),
                9 => new Mission(),
                10 => new MissionObjective(),
                11 => new ParticleEffect(),
                12 => new Pickup(),
                13 => new Planet(),
                15 => new Player(),
                16 => new PlayerProgress(),
                17 => new Powerup(),
                18 => new Reward(),
                19 => new Prop(),
                20 => new Refinement(),
                21 => new Sound(),
                22 => new StoreItem(),
                23 => new TileLayer(),
                24 => new TileSet(),
                25 => new Tutorial(),
                26 => new Challenge(),
                27 => new Deathmatch(),
                _ => null,
            };
        }

        public static float FromFixed16(int a)
        {
            return a / 65536f;
        }

        public static uint ColorA8R8G8B8(int a, int r, int g, int b)
        {
            return (uint)(((a << 24) & -16777216) | ((r << 16) & 0xFF0000) | ((g << 8) & 0xFF00) | (b & 0xFF));
        }

        private static string SerializeArrayDimension(Array arr, int dim, int[] coordinates)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder("[");
            if (dim < arr.Rank - 1)
            {
                int startingIndex = arr.GetLowerBound(dim);
                sb.Append(string.Join(',', Enumerable.Range(startingIndex, arr.GetUpperBound(dim) - startingIndex + 1).Select((index, count) => { coordinates[dim] = index; return SerializeArrayDimension(arr, dim + 1, coordinates); })));
            }
            else
            {
                int startingIndex = arr.GetLowerBound(dim);
                sb.Append(string.Join(',', Enumerable.Range(startingIndex, arr.GetUpperBound(dim) - startingIndex + 1).Select((index, count) => {
                    coordinates[dim] = index;
                    object? obj = arr.GetValue(coordinates);
                    if (obj is null)
                    {
                        return "null";
                    }
                    else if (obj is Array subarr)
                    {
                        return SerializeArray(subarr);
                    }
                    else if (obj.IsNumber() || obj is Node)
                    {
                        return obj.ToString();
                    }
                    else if (obj is bool bo)
                    {
                        return bo.ToString().ToLower();
                    }
                    else if (obj is string str)
                    {
                        return "\"" + JsonEncodedText.Encode(str).ToString() + "\"";
                    }
                    else if (obj is char chr)
                    {
                        return "\"" + JsonEncodedText.Encode([chr]).ToString() + "\"";
                    }
                    else
                    {
                        string? ans = obj.ToString();
                        if (ans != null)
                        {
                            return "\"" + JsonEncodedText.Encode(ans).ToString() + "\"";
                        }
                        else
                        {
                            return "null";
                        }
                    }
                })));
            }
            sb.Append(']');
            return sb.ToString();
        }

        public static string SerializeArray(Array arr)
        {
            return SerializeArrayDimension(arr, 0, new int[arr.Rank]);
        }
    }
}