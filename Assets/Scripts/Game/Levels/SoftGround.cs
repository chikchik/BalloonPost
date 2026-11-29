using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.U2D.Physics;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gameson.BalloonPost.Game.Levels
{
    [ExecuteAlways, DisallowMultipleComponent]
    [RequireComponent(typeof(PolygonCollider2D), typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class SoftGround : MonoBehaviour
    {
        private const float CurveStride = 0.25f;
        private readonly List<Vector3> _vertices = new();
        private readonly List<int> _triangles = new();
        private readonly PhysicsShapeGroup2D _polygons = new();
        private readonly List<Vector2> _path = new();
        private Vector2[] _worldPath = Array.Empty<Vector2>();
        private PolygonCollider2D _shape;
        private MeshFilter _filter;
        private Mesh _mesh;
        private uint _shapeHash;

        public PolygonCollider2D Shape => _shape;

        private void OnEnable()
        {
            _shape = GetComponent<PolygonCollider2D>();
            _filter = GetComponent<MeshFilter>();
            _mesh = new Mesh { name = "Soft ground", hideFlags = HideFlags.DontSave };
            _mesh.MarkDynamic();
            _filter.sharedMesh = _mesh;
            RefreshMesh();
        }

        // Both the Scene brush and the player's gesture use world-space radii.
        public void Stroke(Vector2 from, Vector2 to, float radius, bool erase)
        {
            if (!isActiveAndEnabled || radius <= 0f)
                return;

            if (erase)
            {
                var bounds = _shape.bounds;
                if (_shape.pathCount == 0 || Mathf.Min(from.x, to.x) - radius > bounds.max.x ||
                    Mathf.Max(from.x, to.x) + radius < bounds.min.x ||
                    Mathf.Min(from.y, to.y) - radius > bounds.max.y ||
                    Mathf.Max(from.y, to.y) + radius < bounds.min.y)
                    return;
            }

            using var composer = PhysicsComposer.Create(Allocator.Temp);
            var identity = PhysicsTransform.identity;
            var localToWorld = transform.localToWorldMatrix;
            var offset = _shape.offset;
            for (int i = 0; i < _shape.pathCount; i++)
            {
                int count = _shape.GetPath(i, _path);
                if (count < 3)
                    continue;
                if (_worldPath.Length < count)
                    _worldPath = new Vector2[Mathf.NextPowerOfTwo(count)];
                for (int p = 0; p < count; p++)
                    _worldPath[p] = localToWorld.MultiplyPoint3x4(_path[p] + offset);

                // Odd-even fill preserves holes and islands regardless of path order.
                composer.AddLayer(_worldPath.AsSpan(0, count), identity, PhysicsComposer.Operation.XOR, i);
            }

            var operation = erase ? PhysicsComposer.Operation.NOT : PhysicsComposer.Operation.OR;
            int order = _shape.pathCount;
            if ((from - to).sqrMagnitude < 0.000001f)
                composer.AddLayer(new CircleGeometry { center = to, radius = radius }, identity, operation, order, CurveStride);
            else
                composer.AddLayer(new CapsuleGeometry { center1 = from, center2 = to, radius = radius }, identity, operation, order, CurveStride);

            using var contours = composer.CreateChainGeometry(out var buffer, Allocator.Temp);
            using var vertices = buffer;
            var worldToLocal = transform.worldToLocalMatrix;
            float z = transform.position.z;
            var localPoints = vertices.IsCreated ? vertices.AsSpan() : Span<Vector2>.Empty;
            for (int i = 0; i < localPoints.Length; i++)
            {
                var p = localPoints[i];
                localPoints[i] = (Vector2)worldToLocal.MultiplyPoint3x4(new Vector3(p.x, p.y, z)) - offset;
            }

            // Each SetPath can rebuild all physics shapes. Install the complete set in one rebuild.
            bool wasEnabled = _shape.enabled;
            _shape.enabled = false;
            try
            {
                _shape.pathCount = contours.Length;
                for (int i = 0; i < contours.Length; i++)
                    _shape.SetPath(i, contours[i].vertices);
            }
            finally
            {
                _shape.enabled = wasEnabled;
            }
            if (_shapeHash != _shape.GetShapeHash())
                RefreshMesh();
        }

        public void RefreshMesh()
        {
            _shapeHash = _shape.GetShapeHash();
            _mesh.Clear();
            if (_shape.shapeCount == 0)
                return;

            // The collider already decomposed the solid into convex polygons around its holes.
            // Fan these same polygons into the reusable mesh instead of tessellating a second time.
            _shape.GetShapes(_polygons);
            _vertices.Clear();
            _triangles.Clear();
            var toLocal = transform.worldToLocalMatrix * _polygons.localToWorldMatrix;
            for (int i = 0; i < _polygons.shapeCount; i++)
            {
                int start = _vertices.Count;
                int count = _polygons.GetShape(i).vertexCount;
                for (int v = 0; v < count; v++)
                {
                    Vector2 p = toLocal.MultiplyPoint3x4(_polygons.GetShapeVertex(i, v));
                    _vertices.Add(p);
                }
                for (int v = 2; v < count; v++)
                {
                    _triangles.Add(start);
                    _triangles.Add(start + v);
                    _triangles.Add(start + v - 1);
                }
            }
            if (_vertices.Count > ushort.MaxValue)
                _mesh.indexFormat = IndexFormat.UInt32;
            _mesh.SetVertices(_vertices);
            _mesh.SetTriangles(_triangles, 0);
        }

#if UNITY_EDITOR
        private void Update()
        {
            // Also reflect Undo and Unity's built-in Edit Collider tool in Prefab Mode.
            if (!Application.IsPlaying(gameObject) && _shapeHash != _shape.GetShapeHash())
                RefreshMesh();
        }
#endif

        private void OnDisable()
        {
            if (_filter != null && _filter.sharedMesh == _mesh)
                _filter.sharedMesh = null;
            if (_mesh == null)
                return;
            if (Application.IsPlaying(gameObject))
                Destroy(_mesh);
            else
                DestroyImmediate(_mesh);
            _mesh = null;
        }
    }
}
