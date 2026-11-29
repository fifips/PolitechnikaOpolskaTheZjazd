using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace TheZjazd.Dialogue.Tests
{
    /// <summary>Every NPC dialogue file in the project must load, so a typo fails the tests instead of breaking an NPC in game.</summary>
    public class DialogueFilesTests
    {
        static string DialoguesDirectory => Path.Combine(Application.dataPath, "Dialogues");

        [Test]
        public void AllNpcDialogueFilesLoad()
        {
            var loader = new JsonNpcDialogueLoader();
            var files = Directory.GetFiles(DialoguesDirectory, "*.json");
            Assert.IsNotEmpty(files);

            foreach (var file in files)
            {
                Assert.DoesNotThrow(() => loader.Load(Path.GetFileName(file), File.ReadAllText(file)), file);
            }
        }
    }
}
