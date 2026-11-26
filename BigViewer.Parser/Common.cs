using System.Text;

namespace BigViewer.Parser
{
    public static class Common
    {
        public static bool IsNumber(this object value)
        {
            return value is sbyte || value is byte || value is short || value is ushort || value is int || value is uint || value is long || value is ulong || value is float || value is double || value is decimal;
        }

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
    }
}