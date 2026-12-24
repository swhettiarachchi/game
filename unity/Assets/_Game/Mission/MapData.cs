using System;
using UnityEngine;

namespace Game.Mission
{
    /// <summary>The map as written by tools/map-build.js. Units are metres; X east, Y up, Z north.</summary>
    [Serializable]
    public sealed class MapData
    {
        [Serializable] public sealed class Area { public float[] x; public float[] z; public bool fight; }
        [Serializable] public sealed class Areas { public Area forest; public Area yard; public Area apron; public Area eastAlley; public Area escape; }
        [Serializable] public sealed class Fence { public float z; public float[] x; public float height; public float gapCentreX; public float gapWidth; }
        [Serializable] public sealed class ContainerSize { public float width; public float height; }
        [Serializable] public sealed class Container { public int id; public float x; public float z; public float length; public float rot; public bool stacked; }
        [Serializable] public sealed class Door { public float x; public float z; public float width; }
        [Serializable] public sealed class Round { public float x; public float y; public float z; public float radius; }
        [Serializable] public sealed class Building { public float[] x; public float[] z; public float floorHeight; public float roofY; public float parapet; public Door mainDoor; public Door eastDoor; public Round dome; public Round pad; }
        [Serializable] public sealed class Block { public string kind; public float x; public float z; public float w; public float d; public float h; }
        [Serializable] public sealed class Landing { public float x; public float z; public float clearRadius; }

        public float[] playerStart;
        public Areas areas;
        public Fence fence;
        public ContainerSize container;
        public Container[] containers;
        public Building building;
        public Block[] perimeterWalls;
        public Landing helicopterLanding;
        public Block[] cover;

        public Vector3 PlayerStart => new Vector3(playerStart[0], playerStart[1], playerStart[2]);

        public static MapData Parse(string json) => JsonUtility.FromJson<MapData>(json);
    }
}
