// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

// Saves the view, without the screenshot menu, when the camera button is pressed.
public class Screenshot : MonoBehaviour
{
    const string ALBUM = "Deriva";

    bool busy;

    void OnEnable()
    {
        SSMenu.ScreenshotRequested += Take;
    }

    void OnDisable()
    {
        SSMenu.ScreenshotRequested -= Take;
    }

    void Take()
    {
        if (!busy)
            StartCoroutine(Capture());
    }

    IEnumerator Capture()
    {
        busy = true;
        string fileName = $"{ALBUM}_{DateTime.Now:yyyyMMdd_HHmmss}.png";

        SSMenu menu = SSMenu.Instance;
        menu.SetVisible(false);
        yield return new WaitForEndOfFrame();
        Texture2D shot = ScreenCapture.CaptureScreenshotAsTexture();
        menu.SetVisible(true);

        Color32[] pixels = shot.GetPixels32();
        uint width = (uint)shot.width, height = (uint)shot.height;
        Destroy(shot);

        //Encoding takes long enough to stall the game, so it runs on another thread
        Task<byte[]> png = Task.Run(() =>
        {
            for (int i = 0; i < pixels.Length; i++)
                pixels[i].a = 255;  //The back buffer's alpha would show as transparency
            return ImageConversion.EncodeArrayToPNG(pixels, GraphicsFormat.R8G8B8A8_UNorm, width, height);
        });
        while (!png.IsCompleted)
            yield return null;

        try
        {
            Save(fileName, png.Result);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Screenshot not saved: {e.Message}");
        }
        busy = false;
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    // Into Pictures/Deriva through MediaStore, which needs no permission from Android 10 on.
    static void Save(string fileName, byte[] png)
    {
        using var version = new AndroidJavaClass("android.os.Build$VERSION");
        if (version.GetStatic<int>("SDK_INT") < 29)
            throw new NotSupportedException("saving to the gallery needs Android 10 or later");

        using var resolver = AndroidApplication.currentActivity.Call<AndroidJavaObject>("getContentResolver");
        using var media = new AndroidJavaClass("android.provider.MediaStore$Images$Media");
        using var collection = media.GetStatic<AndroidJavaObject>("EXTERNAL_CONTENT_URI");
        using var values = new AndroidJavaObject("android.content.ContentValues");
        using var yes = new AndroidJavaObject("java.lang.Integer", 1);
        using var no = new AndroidJavaObject("java.lang.Integer", 0);
        values.Call("put", "_display_name", fileName);
        values.Call("put", "mime_type", "image/png");
        values.Call("put", "relative_path", "Pictures/" + ALBUM);
        values.Call("put", "is_pending", yes);  //Hidden from other apps until it is written

        using var uri = resolver.Call<AndroidJavaObject>("insert", collection, values)
            ?? throw new IOException("MediaStore did not create the image");
        try
        {
            var bytes = new sbyte[png.Length];
            Buffer.BlockCopy(png, 0, bytes, 0, png.Length);
            using (var stream = resolver.Call<AndroidJavaObject>("openOutputStream", uri))
            {
                stream.Call("write", bytes);
                stream.Call("close");
            }

            values.Call("clear");
            values.Call("put", "is_pending", no);
            resolver.Call<int>("update", uri, values, null, null);
        }
        catch
        {
            resolver.Call<int>("delete", uri, null, null);
            throw;
        }
        Debug.Log($"Screenshot saved to Pictures/{ALBUM}/{fileName}");
    }
#else
    static void Save(string fileName, byte[] png)
    {
        string path = Path.Combine(Application.persistentDataPath, fileName);
        File.WriteAllBytes(path, png);
        Debug.Log($"Screenshot saved to {path}");
    }
#endif
}
