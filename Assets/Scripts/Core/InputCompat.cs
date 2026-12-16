using UnityEngine;
using UnityEngine.EventSystems;

namespace ARDuel.Core
{
    /// <summary>
    /// Thin wrapper over the legacy Input API so the same code works with a finger
    /// on a phone and with a mouse in the editor.
    /// </summary>
    public static class InputCompat
    {
        public static bool TryPointer(out Vector2 screenPosition, out bool began, out bool held, out bool ended, out int pointerId)
        {
            screenPosition = Vector2.zero;
            began = false;
            held = false;
            ended = false;
            pointerId = -1;

            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                screenPosition = touch.position;
                pointerId = touch.fingerId;
                began = touch.phase == TouchPhase.Began;
                ended = touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled;
                held = !ended;
                return true;
            }

            screenPosition = Input.mousePosition;
            pointerId = -2;
            began = Input.GetMouseButtonDown(0);
            ended = Input.GetMouseButtonUp(0);
            held = Input.GetMouseButton(0);
            return began || held || ended;
        }

        public static bool IsPointerOverUI(int pointerId)
        {
            if (EventSystem.current == null) return false;
            if (pointerId >= 0) return EventSystem.current.IsPointerOverGameObject(pointerId);
            return EventSystem.current.IsPointerOverGameObject();
        }
    }
}
