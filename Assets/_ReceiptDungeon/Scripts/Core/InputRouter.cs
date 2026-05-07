using UnityEngine;

namespace ReceiptDungeon
{
    public sealed class InputRouter : MonoBehaviour
    {
        public bool PointerIsDownThisFrame()
        {
            if (Input.GetMouseButtonDown(0))
            {
                return true;
            }

            for (var i = 0; i < Input.touchCount; i++)
            {
                if (Input.GetTouch(i).phase == TouchPhase.Began)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
