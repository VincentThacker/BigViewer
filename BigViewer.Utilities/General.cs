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
                    if (obj is string str)
                    {
                        return "\"" + System.Text.Json.JsonEncodedText.Encode(str).ToString() + "\"";
                    }
                    else if (obj is Array subarr)
                    {
                        return SerializeArray(subarr);
                    }
                    else if (obj is bool bo)
                    {
                        return bo.ToString().ToLower();
                    }
                    else
                    {
                        return obj?.ToString() ?? "";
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
