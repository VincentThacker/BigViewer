namespace BigViewer.Parser
{
    public class Script : Node
    {
        public override string NodeType { get; } = "Script";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Valid"] = reader.ReadByte() != 0;
            if ((bool)children["Valid"])
            {
                children["UnusedParam1"] = reader.ReadByte();
                children["UnusedParam2"] = reader.ReadByte();
                children["UnusedParam3"] = reader.ReadByte();
                children["UnusedParam4"] = reader.ReadByte();
                children["UnusedParam5"] = reader.ReadByte();
                children["UnusedParam6"] = reader.ReadByte();
                byte[] exportTable = new byte[reader.ReadByte()];
                for (int i = 0; i < exportTable.Length; i++)
                {
                    exportTable[i] = reader.ReadByte();
                }
                children["ExportTable"] = exportTable;
                byte[] movies = new byte[reader.ReadByte()];
                for (int i = 0; i < movies.Length; i++)
                {
                    movies[i] = reader.ReadByte();
                }
                children["Movies"] = movies;
                RequirementHash[] requirements = new RequirementHash[reader.ReadByte()];
                for (int i = 0; i < requirements.Length; i++)
                {
                    requirements[i] = new RequirementHash();
                    requirements[i].Init(ref reader);
                }
                children["Requirements"] = requirements;
                short[][] arrays = new short[reader.ReadByte()][];
                for (int i = 0; i < arrays.Length; i++)
                {
                    arrays[i] = new short[reader.ReadByte()];
                    for (int j = 0; j < arrays[i].Length; j++)
                    {
                        arrays[i][j] = reader.ReadInt16();
                    }
                }
                children["Arrays"] = arrays;
                short[] variables = new short[reader.ReadByte()];
                for (int i = 0; i < variables.Length; i++)
                {
                    variables[i] = reader.ReadInt16();
                }
                children["Variables"] = variables;
                ScriptState[] states = new ScriptState[reader.ReadByte()];
                for (int i = 0; i < states.Length; i++)
                {
                    states[i] = new ScriptState();
                    states[i].Init(ref reader);
                }
                children["States"] = states;
                ScriptFunction[] codeFunctions = new ScriptFunction[reader.ReadByte()];
                for (int i = 0; i < codeFunctions.Length; i++)
                {
                    codeFunctions[i] = new ScriptFunction();
                    codeFunctions[i].Init(ref reader);
                }
                children["CodeFunctions"] = codeFunctions;
            }
        }
    }
}