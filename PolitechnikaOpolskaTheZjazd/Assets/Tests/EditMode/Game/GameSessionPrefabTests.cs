using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace TheZjazd.Game.Tests
{
    /// <summary>
    /// The GameSession prefab is generated (Zjazd/Build GameSession Prefab). If a script gets a new or renamed
    /// field and nobody rebuilds the prefab, the HUD breaks only in Play mode. This catches it in the test run.
    /// </summary>
    public class GameSessionPrefabTests
    {
        const string PrefabPath = "Assets/Resources/GameSession.prefab";

        [Test]
        public void EveryScriptReferenceInThePrefabIsAssigned()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.IsNotNull(prefab, "Missing " + PrefabPath + ": run Zjazd/Build GameSession Prefab");

            var missing = new List<string>();
            foreach (var script in prefab.GetComponentsInChildren<MonoBehaviour>(true))
            {
                Assert.IsNotNull(script, "A script on the prefab is missing (deleted or renamed class)");
                // Only our own scripts: Unity's components have optional references (e.g. Image.material).
                if (script.GetType().Namespace == null || !script.GetType().Namespace.StartsWith("TheZjazd")) continue;
                var property = new SerializedObject(script).GetIterator();
                while (property.NextVisible(true))
                {
                    if (property.propertyType == SerializedPropertyType.ObjectReference && property.name != "m_Script"
                        && property.objectReferenceValue == null && property.objectReferenceInstanceIDValue == 0)
                        missing.Add(script.GetType().Name + "." + property.propertyPath + " on " + script.name);
                }
            }

            Assert.IsEmpty(missing, "Unassigned references (run Zjazd/Build GameSession Prefab): " + string.Join(", ", missing));
        }
    }
}
