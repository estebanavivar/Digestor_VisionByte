using System.Collections.Generic;
using Newtonsoft.Json;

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

    public class RecipeTracker
    {
        public int Time;
        public string Name;
        public List<Action> Actions;
        public int CurrentAction;

        public RecipeTracker()
        { }

        public RecipeTracker(int time, string name, List<Action> actions, int currentAction)
        {
            Time = time;
            Name = name;
            Actions = actions;
            CurrentAction = currentAction;
        }

        public void Update(int time, int currentAction)
        {
            Time = time;
            CurrentAction = currentAction;
            UpdateTracker();
        }
        
        public RecipeTracker ResumeTracker()
        {
            return JsonConvert.DeserializeObject<RecipeTracker>(Properties.Settings.Default.tracker);
        }

        private void UpdateTracker()
        {
            Properties.Settings.Default.tracker = JsonConvert.SerializeObject(this);
            Properties.Settings.Default.Save();
        }

        private void ResetTracker()
        {
            Properties.Settings.Default.tracker = "";
            Properties.Settings.Default.Save();
        }
    }
}
