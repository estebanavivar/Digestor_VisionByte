using System.Collections.Generic;

namespace Digestor_Suplente_y_Colon
{
    public class Action
    {
        public int ID { get; set; }
        public int time { get; set; }

        // Lista de acciones en cada accion ¿string?
        public List<Instruction> instructions;

        public Action()
        {}

        public Action(int id, int Time, List<Instruction> Instructions)
        {
            ID = id;
            time = Time;
            instructions = Instructions;
        }
    }

    public class Instruction
    {
        public int ID;
        public string name;
        public string action;
        public string value;

        public Instruction()
        {}

        public Instruction(int id, string Name, string Action, string Value)
        {
            ID = id;
            name = Name;
            action = Action;
            value = Value;
        }
    }
}
