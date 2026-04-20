
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_Controller : MonoBehaviour, IPointerUpHandler, IPointerDownHandler, IDragHandler
{

    [SerializeField] private GameObject _cursorRoot;

    private RectTransform _cursor;
    private RectTransform _cursorBg;
    private Vector2 _touchPos;
    private float _radius;

    private void Awake()
    {
        _cursor = _cursorRoot.transform.GetChild(0).GetComponent<RectTransform>();
        _cursorBg = _cursorRoot.transform.GetChild(1).GetComponent<RectTransform>();
    }

    private void Start()
    {
        _radius = _cursorBg.sizeDelta.x * 0.5f;

        _cursorRoot.gameObject.SetActive(false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _cursorRoot.gameObject.SetActive(true);

        // 눌렀을때 누른 위치로 컨트롤러 이미지 이동
        _touchPos = eventData.position;
        _cursorRoot.transform.position = _touchPos;

    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 dragDelta = eventData.position - _touchPos; // 터치 시작 지점에서 현재 드래그의 방향과 이동량
        Vector2 clampDelta = Vector2.ClampMagnitude(dragDelta, _radius);
        _cursor.anchoredPosition = clampDelta;

        GameManager.Instance.InputDir = clampDelta.normalized;
    }


    public void OnPointerUp(PointerEventData eventData)
    {
        GameManager.Instance.InputDir = Vector2.zero;
        _cursor.anchoredPosition = Vector2.zero;

        _cursorRoot.gameObject.SetActive(false);
    }
}
