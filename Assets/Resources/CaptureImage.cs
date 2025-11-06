using System.Collections;
using System.IO;
using UnityEngine;

public class CaptureImage : MonoBehaviour
{
    public GameObject UI;
    private IEnumerator Screenshot()
    {
        yield return new WaitForEndOfFrame();
        Texture2D texture = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        texture.ReadPixels(new Rect(0, 0, Screen.width, Screen.height),0,0);

        string name = "Screenshot" + System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".png";

        texture.Apply();

        //byte[] data = texture.EncodeToPNG();

        NativeGallery.SaveImageToGallery(texture, "Team65", name);

        

        Destroy(texture );
        UI.SetActive(true);
    }
    public void Capture()
    {
        UI.SetActive(false);
        StartCoroutine(Screenshot());
            
    }
}
