using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests
{
    public sealed class SoldierTests
    {
        [UnityTest] public IEnumerator BothSquadsStandBreatheAndHoldRifles()
        {
            AudioListener.volume = 0f; // tests run while the user works at this computer
            yield return SceneManager.LoadSceneAsync("LastSignal");
            foreach (Game.AI.Squad group in Object.FindObjectsByType<Game.AI.Squad>(FindObjectsSortMode.None)) group.enabled = false;
            GameObject all = GameObject.Find("Soldiers");
            if (all == null) Assert.Ignore("The Mixamo files are not on this computer (they stay out of Git).");
            Animator[] people = all.GetComponentsInChildren<Animator>();
            Assert.AreEqual(4, people.Count(p => p.name.StartsWith("Ally")));
            Assert.AreEqual(30, people.Count(p => p.name.StartsWith("Enemy")));
            foreach (Animator person in people) person.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            yield return null;
            yield return null;
            foreach (Animator person in people)
            {
                foreach (Renderer part in person.GetComponentsInChildren<Renderer>())
                {
                    Assert.IsTrue(part.sharedMaterials.All(m => m != null), $"{person.name}: {part.name} has no material");
                    if (part is SkinnedMeshRenderer skin) Assert.LessOrEqual(skin.sharedMesh.triangles.Length / 3, 13000);
                }
                int bands = person.GetComponentsInChildren<Transform>().Count(t => t.name.Contains(" band "));
                Assert.AreEqual(person.name.StartsWith("Enemy") ? 2 : 0, bands, $"red bands on {person.name}");
                Transform rifle = person.GetComponentsInChildren<Transform>().Single(t => t.name == "Rifle in hands");
                Vector3 left = person.GetBoneTransform(HumanBodyBones.LeftHand).position;
                Assert.Less(Vector3.Cross(rifle.forward, left - rifle.position).magnitude, 0.22f, $"{person.name}: left hand is off the rifle");
                Assert.Greater(Vector3.Dot(rifle.forward, person.transform.forward), 0.8f, $"{person.name} does not aim forward");
            }
            // Hands, in millimetres. Quaternion.Angle calls very small turns zero, so it cannot see breathing.
            Vector3[] before = people.Select(p => p.GetBoneTransform(HumanBodyBones.RightHand).position).ToArray();
            yield return new WaitForSeconds(0.7f);
            float[] moved = people.Select((p, i) => Vector3.Distance(before[i], p.GetBoneTransform(HumanBodyBones.RightHand).position) * 1000f).ToArray();
            for (int i = 0; i < people.Length; i++) Assert.Greater(moved[i], 0.3f, $"{people[i].name} is frozen: {string.Join(", ", moved)} mm");
        }
    }
}
