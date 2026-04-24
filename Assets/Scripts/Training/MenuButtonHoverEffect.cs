using UnityEngine;
using UnityEngine.EventSystems;

namespace GraduationProject.Training
{
    public class MenuButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float _hoverScale = 1.025f;
        [SerializeField] private float _pressedScale = 0.992f;
        [SerializeField] private float _smoothTime = 0.08f;

        private Vector3 _baseScale = Vector3.one;
        private Vector3 _targetScale = Vector3.one;
        private Vector3 _velocity;
        private bool _isHovered;

        private void Awake()
        {
            _baseScale = transform.localScale;
            _targetScale = _baseScale;
        }

        private void Update()
        {
            transform.localScale = Vector3.SmoothDamp(transform.localScale, _targetScale, ref _velocity, _smoothTime, Mathf.Infinity, Time.unscaledDeltaTime);
        }

        private void OnDisable()
        {
            _velocity = Vector3.zero;
            _targetScale = _baseScale;
            transform.localScale = _baseScale;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _isHovered = true;
            _targetScale = _baseScale * _hoverScale;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isHovered = false;
            _targetScale = _baseScale;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _targetScale = _baseScale * _pressedScale;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _targetScale = _isHovered ? _baseScale * _hoverScale : _baseScale;
        }
    }
}
