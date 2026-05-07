using UnityEngine;
using UnityEngine.UI;

namespace ReceiptDungeon
{
    public sealed class KoreanFontBinder : MonoBehaviour
    {
        [SerializeField] private string[] preferredFonts = { "Malgun Gothic", "Apple SD Gothic Neo", "Noto Sans CJK KR", "Arial" };

        private void Awake()
        {
#if UNITY_WEBGL
            return;
#else
            var font = Font.CreateDynamicFontFromOSFont(preferredFonts, 36);
            if (font == null)
            {
                return;
            }

            var texts = GetComponentsInChildren<Text>(true);
            for (var i = 0; i < texts.Length; i++)
            {
                texts[i].font = font;
            }
#endif
        }
    }
}
