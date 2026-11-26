using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class playerMovemont : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    float bounds = 7.59f;

    void Update()
    {
        float xinput = 0f;
#if ENABLE_LEGACY_INPUT_MANAGER
        xinput = Input.GetAxisRaw("Horizontal");
#endif
#if ENABLE_INPUT_SYSTEM
        if (Mathf.Approximately(xinput, 0f) && Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                xinput -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                xinput += 1f;
        }
#endif

        if (Mathf.Approximately(xinput, 0f))
            return;

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x + speed * xinput * Time.deltaTime, -bounds, bounds);
        transform.position = pos;
    }
}
