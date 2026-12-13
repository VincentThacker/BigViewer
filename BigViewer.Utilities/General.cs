namespace BigViewer.Utilities
{
    public static class General
    {
        public static int[] FindSequence(List<byte> data, byte[] pattern)
        {
            List<int> matchesList = [];
            if (pattern.Length <= data.Count)
            {
                bool allSame;
                for (int i = 0; i <= data.Count - pattern.Length; i++)
                {
                    allSame = true;
                    for (int j = 0; j < pattern.Length; j++)
                    {
                        if (data[i + j] != pattern[j])
                        {
                            allSame = false;
                            break;
                        }
                    }
                    if (allSame)
                    {
                        matchesList.Add(i);
                    }
                }
            }
            return matchesList.ToArray();
        }

        public static int[] FindSequence(ReadOnlySpan<byte> data, byte[] pattern)
        {
            List<int> matchesList = [];
            if (pattern.Length <= data.Length)
            {
                bool allSame;
                for (int i = 0; i <= data.Length - pattern.Length; i++)
                {
                    allSame = true;
                    for (int j = 0; j < pattern.Length; j++)
                    {
                        if (data[i + j] != pattern[j])
                        {
                            allSame = false;
                            break;
                        }
                    }
                    if (allSame)
                    {
                        matchesList.Add(i);
                    }
                }
            }
            return matchesList.ToArray();
        }

        public static bool IsNumber(this object value)
        {
            return value is sbyte || value is byte || value is short || value is ushort || value is int || value is uint || value is long || value is ulong || value is float || value is double || value is decimal;
        }
    }
}
