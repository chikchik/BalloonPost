using UnityEngine;
using UnityEngine.UI;

namespace Gameson.UI.Extras
{
    [RequireComponent(typeof(Toggle))]
    public class ToggleStateSwitcher : MonoBehaviour
    {
        [SerializeField] private Toggle _toggle;
        [SerializeField] private GameObject[] _activeObjects;
        [SerializeField] private GameObject[] _inactiveObjects;

        private void Awake()
        {
            if (_toggle == null)
                _toggle = GetComponent<Toggle>();

            _toggle.onValueChanged.AddListener(UpdateState);
        }

        private void Start()
        {
            UpdateState(_toggle.isOn);
        }

        private void OnDestroy()
        {
            _toggle.onValueChanged.RemoveListener(UpdateState);
        }

        private void UpdateState(bool isOn)
        {
            foreach (var activeObject in _activeObjects)
                if (activeObject != null)
                    activeObject.SetActive(isOn);

            foreach (var inactiveObjects in _inactiveObjects)
                if (inactiveObjects != null)
                    inactiveObjects.SetActive(!isOn);
        }
    }
}