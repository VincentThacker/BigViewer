namespace BigViewer.Parser
{
    public class Script : Node
    {
        public override string NodeType { get; } = "Script";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            bool valid = reader.ReadByte() != 0;
            children["Valid"] = new InfoObject(valid, sizeof(byte), pos);
            if (valid)
            {
                pos = reader.Position;
                children["UnusedParam1"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["UnusedParam2"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["UnusedParam3"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["UnusedParam4"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["UnusedParam5"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["UnusedParam6"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

                pos = reader.Position;
                InfoObject[] exportTable = new InfoObject[reader.ReadByte()];
                for (int i = 0; i < exportTable.Length; i++)
                {
                    int pos2 = reader.Position;
                    exportTable[i] = new InfoObject(reader.ReadByte(), sizeof(byte), pos2);
                }
                children["ExportTable"] = new InfoObject(exportTable, reader.Position - pos, pos);

                pos = reader.Position;
                InfoObject[] movies = new InfoObject[reader.ReadByte()];
                for (int i = 0; i < movies.Length; i++)
                {
                    int pos2 = reader.Position;
                    movies[i] = new InfoObject(reader.ReadByte(), sizeof(byte), pos2);
                }
                children["Movies"] = new InfoObject(movies, reader.Position - pos, pos);

                pos = reader.Position;
                InfoObject[] requirements = new InfoObject[reader.ReadByte()];
                for (int i = 0; i < requirements.Length; i++)
                {
                    int pos2 = reader.Position;
                    RequirementHash requirement = new RequirementHash();
                    requirement.Init(ref reader);
                    requirements[i] = new InfoObject(requirement, reader.Position - pos2, pos2);
                }
                children["Requirements"] = new InfoObject(requirements, reader.Position - pos, pos);

                pos = reader.Position;
                InfoObject[] arrays = new InfoObject[reader.ReadByte()];
                for (int i = 0; i < arrays.Length; i++)
                {
                    int pos2 = reader.Position;
                    InfoObject[] arrayColumn = new InfoObject[reader.ReadByte()];
                    for (int j = 0; j < arrayColumn.Length; j++)
                    {
                        int pos3 = reader.Position;
                        arrayColumn[j] = new InfoObject(reader.ReadInt16(), sizeof(short), pos3);
                    }
                    arrays[i] = new InfoObject(arrayColumn, reader.Position - pos2, pos2);
                }
                children["Arrays"] = new InfoObject(arrays, reader.Position - pos, pos);

                pos = reader.Position;
                InfoObject[] variables = new InfoObject[reader.ReadByte()];
                for (int i = 0; i < variables.Length; i++)
                {
                    int pos2 = reader.Position;
                    variables[i] = new InfoObject(reader.ReadInt16(), sizeof(short), pos2);
                }
                children["Variables"] = new InfoObject(variables, reader.Position - pos, pos);

                pos = reader.Position;
                InfoObject[] states = new InfoObject[reader.ReadByte()];
                for (int i = 0; i < states.Length; i++)
                {
                    int pos2 = reader.Position;
                    ScriptState state = new ScriptState();
                    state.Init(ref reader);
                    states[i] = new InfoObject(state, reader.Position - pos2, pos2);
                }
                children["States"] = new InfoObject(states, reader.Position - pos, pos);

                pos = reader.Position;
                InfoObject[] codeFunctions = new InfoObject[reader.ReadByte()];
                for (int i = 0; i < codeFunctions.Length; i++)
                {
                    int pos2 = reader.Position;
                    ScriptFunction codeFunction = new ScriptFunction();
                    codeFunction.Init(ref reader);
                    codeFunctions[i] = new InfoObject(codeFunction, reader.Position - pos2, pos2);
                }
                children["CodeFunctions"] = new InfoObject(codeFunctions, reader.Position - pos, pos);
            }
        }
    }
}