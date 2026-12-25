using System.Collections;
using Game.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests
{
    /// <summary>Drives the real player of the Last Signal scene with fake input, at a fixed 60 frames per second.</summary>
    public sealed class MovementTests
    {
        sealed class FakeInput : IPlayerInput
        {
            public Vector2 Move { get; set; }
            public Vector2 LookDegrees { get; set; }
            public bool Sprint { get; set; }
            public bool CrouchPressed { get; set; }
        }

        static readonly Vector3 Arena = new Vector3(500f, 0f, 500f);
        FakeInput input;
        PlayerMotor motor;
        CharacterController body;

        [UnitySetUp] public IEnumerator LoadScene()
        {
            AudioListener.volume = 0f; // tests run while the user works at this computer
            yield return SceneManager.LoadSceneAsync("LastSignal");
            Time.captureDeltaTime = 1f / 60f;
            motor = Object.FindFirstObjectByType<PlayerMotor>();
            foreach (Game.AI.Squad group in Object.FindObjectsByType<Game.AI.Squad>(FindObjectsSortMode.None)) group.enabled = false;
            body = motor.GetComponent<CharacterController>();
            motor.UseInput(input = new FakeInput());
            AddBox(new Vector3(0f, -0.5f, 0f), new Vector3(60f, 1f, 60f));
            yield return Place(Arena);
        }

        [TearDown] public void RestoreTime() => Time.captureDeltaTime = 0f;

        [UnityTest] public IEnumerator WalkReachesWalkSpeed()
        {
            input.Move = Vector2.up;
            yield return Run(1f);
            Assert.AreEqual(motor.Settings.walkSpeed, body.velocity.z, 0.1f);
        }

        [UnityTest] public IEnumerator SprintReachesSprintSpeed()
        {
            input.Move = Vector2.up;
            input.Sprint = true;
            yield return Run(1f);
            Assert.AreEqual(motor.Settings.sprintSpeed, body.velocity.z, 0.1f);
        }

        [UnityTest] public IEnumerator StopsWithinAQuarterSecond()
        {
            input.Move = Vector2.up;
            input.Sprint = true;
            yield return Run(1f);
            input.Move = Vector2.zero;
            input.Sprint = false;
            yield return Run(0.25f);
            Assert.AreEqual(0f, motor.PlanarSpeed, 0.01f);
        }

        [UnityTest] public IEnumerator CannotStandUpUnderALowCeiling()
        {
            yield return TapCrouch();
            yield return Run(0.4f);
            Assert.AreEqual(motor.Settings.crouchHeight, body.height, 0.01f);
            AddBox(new Vector3(0f, 1.6f, 0f), new Vector3(4f, 0.4f, 4f));
            yield return TapCrouch();
            yield return Run(0.4f);
            Assert.AreEqual(PlayerMotor.Stance.Crouch, motor.Current);
        }

        [UnityTest] public IEnumerator SlideCoversGroundThenEndsInCrouch()
        {
            input.Move = Vector2.up;
            input.Sprint = true;
            yield return Run(0.6f);
            float from = motor.transform.position.z;
            yield return TapCrouch();
            Assert.AreEqual(PlayerMotor.Stance.Slide, motor.Current);
            input.Move = Vector2.zero;
            input.Sprint = false;
            yield return Run(motor.Settings.slideDuration + 0.1f);
            Assert.AreEqual(PlayerMotor.Stance.Crouch, motor.Current);
            Assert.Greater(motor.transform.position.z - from, 3f);
        }

        [UnityTest] public IEnumerator VaultsOverLowCover()
        {
            AddBox(new Vector3(0f, 0.55f, 4f), new Vector3(4f, 1.1f, 0.8f));
            input.Move = Vector2.up;
            yield return Run(2.5f);
            Assert.Greater(motor.transform.position.z, Arena.z + 5f);
            Assert.AreEqual(0f, motor.transform.position.y, 0.15f);
        }

        [UnityTest] public IEnumerator HighCoverStopsThePlayer()
        {
            AddBox(new Vector3(0f, 1.3f, 4f), new Vector3(4f, 2.6f, 0.8f));
            input.Move = Vector2.up;
            yield return Run(2.5f);
            Assert.Less(motor.transform.position.z, Arena.z + 3.6f);
        }

        [UnityTest] public IEnumerator ClimbsInsideStairsToFloorTwo()
        {
            yield return Place(new Vector3(15.95f, 0.1f, 111.2f));
            input.Move = Vector2.up;
            yield return Run(2.6f);
            Assert.AreEqual(4f, motor.transform.position.y, 0.2f);
        }

        [UnityTest] public IEnumerator WalksAcrossTheRoofPad()
        {
            yield return Place(new Vector3(9f, 8.1f, 95f));
            input.Move = Vector2.up;
            yield return Run(3.5f);
            Assert.Greater(motor.transform.position.z, 108f);
            Assert.AreEqual(8f, motor.transform.position.y, 0.2f);
        }

        [UnityTest] public IEnumerator WalksDownOutsideStairsFromTheRoof()
        {
            yield return Place(new Vector3(11f, 8.1f, 120.9f));
            motor.transform.rotation = Quaternion.Euler(0f, 270f, 0f);
            input.Move = Vector2.up;
            yield return Run(4f);
            Assert.AreEqual(0f, motor.transform.position.y, 0.2f);
        }

        IEnumerator TapCrouch()
        {
            input.CrouchPressed = true;
            yield return null;
            input.CrouchPressed = false;
        }

        IEnumerator Place(Vector3 position)
        {
            body.enabled = false;
            motor.transform.SetPositionAndRotation(position, Quaternion.identity);
            body.enabled = true;
            yield return Run(0.3f);
        }

        static IEnumerator Run(float seconds)
        {
            for (int i = Mathf.RoundToInt(seconds * 60f); i > 0; i--) yield return null;
        }

        static void AddBox(Vector3 offset, Vector3 size)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.transform.position = Arena + offset;
            box.transform.localScale = size;
            Physics.SyncTransforms();
        }
    }
}
