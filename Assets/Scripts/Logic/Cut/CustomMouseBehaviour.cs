using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace DynamicMeshCutter
{
    public class CustomMouseBehaviour : CutterBehaviour, ICustomMouseBehaviour
    {
        private const int LeftMouseButton = 0;

        private Vector3 _from;
        private Vector3 _to;
        private bool _isDragging;
        private Camera _mainCamera;
        private ICutPartContainer _cutPartContainer;
        private IMousePosition _mousePosition;

        public event Action CutStarted;
        public event Action CutEnded;

        protected override void Awake()
        {
            base.Awake();
            _mainCamera = Camera.main;
        }

        protected override void Update()
        {
            base.Update();

            if (Input.GetMouseButtonDown(LeftMouseButton))
            {
                StartCut();
            }

            if (_isDragging)
            {
                _to = GetMousePosition();
            }

            if (Input.GetMouseButtonUp(LeftMouseButton) && _isDragging)
            {
                EndCut();
            }
        }

        private void StartCut()
        {
            _isDragging = true;
            CutStarted?.Invoke();
            _from = GetMousePosition();
        }

        private void EndCut()
        {
            _isDragging = false;
            CutEnded?.Invoke();
            Cut();
        }

        [Inject]
        private void Constructor(ICutPartContainer cutPartContainer, IMousePosition mousePosition)
        {
            _cutPartContainer = cutPartContainer;
            _mousePosition = mousePosition;
        }

        private void Cut()
        {
            Plane plane = new Plane(_from, _to, _mainCamera.transform.position);
            Vector3 planeNormal = plane.normal;

            GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
            int rootCount = roots.Length;

            for (int i = 0; i < rootCount; i++)
            {
                GameObject root = roots[i];

                if (root.activeInHierarchy == false)
                    continue;

                MeshTarget[] targets = root.GetComponentsInChildren<MeshTarget>(false);

                for (int j = 0; j < targets.Length; j++)
                {
                    Cut(targets[j], _to, planeNormal, null, OnCreated);
                }
            }
        }

        private void OnCreated(Info info, MeshCreationData cData)
        {
            foreach (var createdObject in cData.CreatedObjects)
            {
                _cutPartContainer.Add(createdObject);
            }

            MeshCreation.TranslateCreatedObjects(info, cData.CreatedObjects, cData.CreatedTargets, Separation);
        }

        private Vector3 GetMousePosition() => _mousePosition.GetMousePosition();
    }
}