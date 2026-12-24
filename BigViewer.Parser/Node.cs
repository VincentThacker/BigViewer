using System.Text;
using System.Text.Json;

using BigViewer.Core;

namespace BigViewer.Parser
{
    public abstract class Node
    {
        public abstract string NodeType { get; }
        protected OrderedDictionary<string, object> children = [];

        public abstract void Init(ref SpanBinaryReader reader);

        public virtual void Expand(ResourcePack pack)
        {
            foreach (KeyValuePair<string, object> pair in children)
            {
                if (pair.Value is IEnumerable<Node> nodeArray)
                {
                    foreach(Node node in nodeArray)
                    {
                        node.Expand(pack);
                    }
                }
                else if (pair.Value is Node node)
                {
                    node.Expand(pack);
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
                if (pair.Value is IEnumerable<Node> nodeArray)
                {
                    result.Append('[');
                    result.Append(string.Join(',', nodeArray.Select((item, index) => item.ToString())));
                    result.Append(']');
                }
                else if (pair.Value is Array arr)
                {
                    result.Append(Common.SerializeArray(arr));
                }
                else if (pair.Value.IsNumber() || pair.Value is Node)
                {
                    result.Append(pair.Value.ToString());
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