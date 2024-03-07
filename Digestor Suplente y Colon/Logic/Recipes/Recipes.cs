using System.Collections.Generic;
using Newtonsoft.Json;

namespace Digestor_Suplente_y_Colon
{
    public class Recipe
    {
        public string Title { get; set; }
        public List<Action> Actions { get; set; }

        public Recipe()
        {
            Actions = new List<Action>();
        }
        public Recipe(string title, List<Action> actions)
        {
            Title = title;
            Actions = actions;
        }
    }

    public class Action
    {
        public int ID { get; set; }
        public double time { get; set; }

        // Lista de acciones en cada accion ¿string?
        public List<Instruction> instructions;

        public Action()
        {}

        public Action(int id, double Time, List<Instruction> Instructions)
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
        public double TimeInSeconds;
        public string Name;
        public List<Action> Actions;
        public int CurrentAction;
        public int CycleNumber;

        public RecipeTracker()
        { }

        public RecipeTracker(int time, string name, List<Action> actions, int currentAction, int cycle, bool newTrial = false)
        {
            TimeInSeconds = time;
            Name = name;
            Actions = actions;
            CurrentAction = currentAction;
            CycleNumber = cycle;
            if (newTrial)
                ResetTracker();
        }

        public void Update(double time, int currentAction, int cycle)
        {
            TimeInSeconds = time;
            CurrentAction = currentAction;
            CycleNumber = cycle;
            UpdateTracker();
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
