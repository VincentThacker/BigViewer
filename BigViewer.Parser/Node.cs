using System.Text;
using System.Text.Json;

using BigViewer.Core;

namespace BigViewer.Parser
{
    public readonly struct InfoObject(object? _obj, int _size, int _offset)
    {
        public readonly object? Obj { get; } = _obj;
        public readonly int Size { get; } = _size;
        public readonly int Offset { get; } = _offset;

        public void Expand(ResourcePack pack)
        {
            if (Obj is Array arr)
            {
                Common.ExpandArray(arr, pack);
            }
            else if (Obj is Node node)
            {
                node.Expand(pack);
            }
            else if (Obj is InfoObject infoObject)
            {
                infoObject.Expand(pack);
            }
        }

        public override string ToString()
        {
            if (Obj is null)
            {
                return "null";
            }
            else if (Obj is InfoObject || Obj is Node || Obj.IsNumber())
            {
                // ToString() on Number, Node and InfoObject can never return null
                return Obj.ToString()!;
            }
            else if (Obj is Array arr)
            {
                return Common.SerializeArray(arr);
            }
            else if (Obj is bool bo)
            {
                return bo.ToString().ToLower();
            }
            else if (Obj is string str)
            {
                return "\"" + JsonEncodedText.Encode(str).ToString() + "\"";
            }
            else if (Obj is char chr)
            {
                return "\"" + JsonEncodedText.Encode([chr]).ToString() + "\"";
            }
            else
            {
                string? ans = Obj.ToString();
                return ans != null ? "\"" + JsonEncodedText.Encode(ans).ToString() + "\"" : "null";
            }
        }
    }

    public abstract class Node
    {
        public abstract string NodeType { get; }
        protected OrderedDictionary<string, object> children = [];

        public abstract void Init(ref SpanBinaryReader reader);

        public virtual void Expand(ResourcePack pack)
        {
            foreach (KeyValuePair<string, object> pair in children)
            {
                if (pair.Value is Array arr)
                {
                    Common.ExpandArray(arr, pack);
                }
                else if (pair.Value is Node node)
                {
                    node.Expand(pack);
                }
                else if (pair.Value is InfoObject infoObject)
                {
                    infoObject.Expand(pack);
                }
            }
        }

        public int GetCount() => children.Count;

        public KeyValuePair<string, object> GetPairByIndex(int index) => children.GetAt(index);

        public bool ContainsKey(string key) => children.ContainsKey(key);

        public object GetValueByKey(string key) => children[key];

        public override string ToString()
        {
            StringBuilder result = new StringBuilder("{\"Type\":\"" + NodeType + "\",");
            foreach (KeyValuePair<string, object> pair in children)
            {
                result.Append("\"" + pair.Key + "\":");
                if (pair.Value is InfoObject || pair.Value is Node || pair.Value.IsNumber())
                {
                    result.Append(pair.Value.ToString());
                }
                else if (pair.Value is Array arr)
                {
                    result.Append(Common.SerializeArray(arr));
                }
                else if (pair.Value is bool bo)
                {
                    result.Append(bo.ToString().ToLower());
                }
                else if (pair.Value is string str)
                {
                    result.Append('\"');
                    result.Append(JsonEncodedText.Encode(str).ToString());
                    result.Append('\"');
                }
                else if (pair.Value is char chr)
                {
                    result.Append('\"');
                    result.Append(JsonEncodedText.Encode([chr]).ToString());
                    result.Append('\"');
                }
                else
                {
                    string? ans = pair.Value.ToString();
                    if (ans != null)
                    {
                        result.Append('\"');
                        result.Append(JsonEncodedText.Encode(ans).ToString());
                        result.Append('\"');
                    }
                    else
                    {
                        result.Append("null");
                    }
                }
                result.Append(',');
            }
            result.Length--;
            result.Append('}');
            return result.ToString();
        }
    }
}