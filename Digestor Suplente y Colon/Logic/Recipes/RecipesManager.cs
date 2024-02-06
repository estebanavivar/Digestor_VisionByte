using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Newtonsoft.Json.Linq;

namespace Digestor_Suplente_y_Colon
{
    class RecipesManager
    {
        public void CreateJSON(Recipe recipe, string tempJSON)
        {
            JObject json = JObject.FromObject(recipe);
            File.WriteAllText(@tempJSON, json.ToString());
        }

        public Recipe LoadJSON(string tempJSON)
        {
            List<Action> actions = new List<Action>();
            JObject jObject = JObject.Parse(File.ReadAllText(tempJSON));

            return jObject.ToObject<Recipe>();
        }
    }
}
