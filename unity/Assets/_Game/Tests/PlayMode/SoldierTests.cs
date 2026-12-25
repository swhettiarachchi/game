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
                    if (part is SkinnedMeshRenderer skin) Assert.LessOrEqual(skin.sharedMesh.triangles.Length / 3, 19000);
                }
                string side = person.name.StartsWith("Enemy") ? "Enemy" : "Ally";
                Assert.IsTrue(person.GetComponentsInChildren<SkinnedMeshRenderer>().All(k => k.sharedMaterial.name.StartsWith(side)), $"{person.name} wears the wrong uniform");
                Assert.AreEqual(3, person.GetComponent<LODGroup>().GetLODs().Count(l => l.renderers.Any(r => r is MeshRenderer)), $"{person.name} has no rifle in one level of detail");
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
    
        /// <summary>The posture brief: no upright move may lean more than 3 degrees sideways, both hands stay on the rifle, and he looks through the sight when he aims.</summary>
        [UnityTest] public IEnumerator EveryMoveStandsStraightWithBothHandsOnTheRifle()
        {
            AudioListener.volume = 0f;
            yield return SceneManager.LoadSceneAsync("LastSignal");
            foreach (Game.AI.Squad group in Object.FindObjectsByType<Game.AI.Squad>(FindObjectsSortMode.None)) group.enabled = false;
            GameObject all = GameObject.Find("Soldiers");
            if (all == null) Assert.Ignore("The licensed files are not on this computer (they stay out of Git).");
            Animator[] people = all.GetComponentsInChildren<Animator>().Where(p => p.name.StartsWith("Ally")).ToArray();
            foreach (Animator p in people) { p.cullingMode = AnimatorCullingMode.AlwaysAnimate; Assert.Less(Vector3.Angle(p.transform.up, Vector3.up), 0.1f, "the whole body is tilted"); }
            yield return null;
            string[] moves = people[0].runtimeAnimatorController.animationClips.Select(c => c.name).Where(n => !n.StartsWith("death") && !n.StartsWith("jump") && !n.EndsWith("fingers")).Distinct().ToArray();
            Assert.Greater(moves.Length, 40);
            var faults = new System.Collections.Generic.List<string>();
            foreach (string move in moves)
            {
                // Four soldiers show four moments of the move at once
                for (int i = 0; i < people.Length; i++) people[i].Play(move, 0, 0.05f + i * 0.25f);
                for (int f = 0; f < 3; f++) yield return null;
                yield return new WaitForSeconds(0.2f); // hands need a moment to take or leave the rifle
                for (int i = 0; i < people.Length; i++) people[i].Play(move, 0, 0.05f + i * 0.25f);
                yield return null;
                yield return null; // the hands are placed after the animation, so look one frame later
                foreach (Animator p in people)
                {
                    Vector3 P(HumanBodyBones b) => p.GetBoneTransform(b).position;
                    Vector3 right = Vector3.ProjectOnPlane(P(HumanBodyBones.RightUpperLeg) - P(HumanBodyBones.LeftUpperLeg), Vector3.up).normalized, up = P(HumanBodyBones.Neck) - P(HumanBodyBones.Hips);
                    float lean = Mathf.Atan2(Vector3.Dot(up, right), up.y) * Mathf.Rad2Deg;
                    if (Mathf.Abs(lean) > 3f) faults.Add($"{move}: leans {lean:0.0} degrees");
                    if (move.StartsWith("reload") || move == "hit standing") continue; // here the left hand may leave the rifle
                    Transform rifle = p.GetComponentsInChildren<Transform>().Single(t => t.name == "Rifle in hands"), hold = p.GetComponentsInChildren<Transform>().Single(t => t.name == "Left hand place");
                    float off = Vector3.Distance(P(HumanBodyBones.LeftHand), hold.position);
                    if (off > 0.06f) faults.Add($"{move}: left hand {off * 100f:0} cm from its place");
                    if (Vector3.Distance(P(HumanBodyBones.RightHand), rifle.position) > 0.25f) faults.Add($"{move}: rifle is not in the right hand");
                }
            }
            Assert.IsEmpty(faults, string.Join("\n", faults));
        }
    }
}
