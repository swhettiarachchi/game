using Game.EditorTools;
using Game.Mission;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

namespace Game.Tests
{
    public sealed class MapTests
    {
        [OneTimeSetUp] public void OpenMap() => EditorSceneManager.OpenScene(MapBuilder.ScenePath);

        [Test] public void MapFileMatchesSectionTen()
        {
            MapData map = MapBuilder.LoadMap();
            Assert.AreEqual(new Vector3(0f, 0f, 5f), map.PlayerStart);
            Assert.AreEqual(12, map.containers.Length);
            Assert.AreEqual(-22f, map.containers[0].x);
            Assert.IsTrue(map.containers[0].stacked);
            Assert.AreEqual(8f, map.building.roofY);
        }

        [Test] public void FirstViewIsOpen()
        {
            Physics.SyncTransforms();
            Transform player = GameObject.Find("Player").transform;
            Vector3 eye = player.position + Vector3.up * 1.56f;
            bool blocked = Physics.Raycast(eye, player.forward, out RaycastHit hit, 18f, 1);
            Assert.IsFalse(blocked, blocked ? $"{hit.collider.name} is {hit.distance:0.0} m in front of the player" : null);
        }

        [TestCase(-12f, 0f, 38f, "yard")]
        [TestCase(-6f, 0f, 93f, "entrance hall")]
        [TestCase(-10f, 0f, 105f, "server room")]
        [TestCase(10f, 0f, 104f, "office")]
        [TestCase(-5f, 4f, 105f, "control room")]
        [TestCase(13f, 4f, 95f, "south small room")]
        [TestCase(13f, 4f, 105f, "north small room")]
        [TestCase(9f, 8f, 96f, "roof")]
        [TestCase(9f, 8f, 103f, "middle of the roof pad")]
        [TestCase(0f, 0f, 152f, "helicopter")]
        public void EnemiesCanWalkFromStartTo(float x, float y, float z, string place)
        {
            Assert.IsTrue(NavMesh.SamplePosition(new Vector3(0f, 0f, 5f), out NavMeshHit start, 1f, NavMesh.AllAreas), "start is off the NavMesh");
            Assert.IsTrue(NavMesh.SamplePosition(new Vector3(x, y, z), out NavMeshHit end, 1f, NavMesh.AllAreas), $"{place} is off the NavMesh");
            var path = new NavMeshPath();
            NavMesh.CalculatePath(start.position, end.position, NavMesh.AllAreas, path);
            Assert.AreEqual(NavMeshPathStatus.PathComplete, path.status, place);
        }
    }
}
