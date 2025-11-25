using UnityEngine;
using UnityEngine.UI;

public class TransparencyControl : MonoBehaviour
{
    public Image imageToFade;

    public void SetTransparency(float alphaVal)
    {
        if (imageToFade != null)
        {
            Color tempColor = imageToFade.color;
            tempColor.a = alphaVal;
            imageToFade.color = tempColor;
        }
    }
}
