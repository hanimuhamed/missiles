using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public static class bl_JoystickUtils
{
    public static Vector3 TouchPosition(this Canvas _Canvas, int pointerId)
    {
        foreach (var touch in Touch.activeTouches)
        {
            if (touch.finger.index == pointerId)
            {
                Vector3 pos = touch.screenPosition;
                Debug.Log($"Touch Pos: {pos} | Finger ID: {touch.finger.index}");
                if (_Canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    return pos;
                }
                else if (_Canvas.renderMode == RenderMode.ScreenSpaceCamera)
                {
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        _Canvas.transform as RectTransform, pos, _Canvas.worldCamera, out Vector2 tempVector);
                    return _Canvas.transform.TransformPoint(tempVector);
                }

            }
            else
            {
                Debug.Log($"No touch found for Finger ID: {pointerId}");
            }
        }


        return Vector3.zero; // fallback
    }
    
    public static Vector3 GetPrimaryTouchPosition(this Canvas canvas)
    {
        Vector2 pos = Touchscreen.current.primaryTouch.position.ReadValue();

        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            return pos;
        
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform, pos, canvas.worldCamera, out Vector2 local);
        return canvas.transform.TransformPoint(local);
    }



}
