using System.Collections.Generic;

namespace Digestor_Suplente_y_Colon
{
    public struct Action
    {
        public int ID;
        public int time;

        // Lista de acciones en cada accion ¿string?
        public List<Instruction> instructions;

        public Action(int id, int Time, List<Instruction> Instructions)
        {
            ID = id;
            time = Time;
            instructions = Instructions;
        }
    }

    public struct Instruction
    {
        public int ID;
        public string name;
        public string action;
        public string value;

        public Instruction(int id, string Name, string Action, string Value)
        {
            ID = id;
            name = Name;
            action = Action;
            value = Value;
        }
    }
}
