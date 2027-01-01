using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;

// Offline camera study only. Never save the scene or change gameplay projection.
public static class CameraStudy {
    public static void Render(){
        EditorSceneManager.OpenScene("Assets/Gate.unity",OpenSceneMode.Single);
        var camera=Object.FindFirstObjectByType<Game>().GetComponent<Camera>();
        string dir="../builds/CameraStudy";
        Directory.CreateDirectory(dir);

        var image=new Texture2D(1920,1080,TextureFormat.RGB24,false);
        var previous=RenderTexture.active;
        var material=new Material(Resources.Load<Shader>("Lens"));
        material.SetVector("_Hero",new Vector4(.5f,.44f,0,0));
        var graded=RenderTexture.GetTemporary(1920,1080,0,RenderTextureFormat.ARGB32);
        var scene=new RenderTexture(1920,1080,24){useMipMap=true,autoGenerateMips=true,filterMode=FilterMode.Trilinear};
        try{
            camera.targetTexture=scene;camera.aspect=16f/9;
            foreach(int tilt in new[]{45,36,30,34}){
                camera.transform.rotation=Quaternion.Euler(tilt,0,0);
                camera.orthographic=tilt!=34;
                if(!camera.orthographic)camera.fieldOfView=22;
                var pivot=tilt==34?Vector3.back*1.45f:Vector3.zero;
                camera.transform.position=pivot-camera.transform.forward*(tilt==34?38:55);
                var foot=camera.WorldToViewportPoint(new Vector3(0,0,(270-350)*.044194f));
                Debug.Log("Foot "+tilt+" "+(1-foot.y));
                camera.Render();
                Graphics.Blit(scene,graded,material);
                RenderTexture.active=graded;
                image.ReadPixels(new Rect(0,0,1920,1080),0,0);image.Apply();
                File.WriteAllBytes(Path.Combine(dir,"court"+tilt+".jpg"),image.EncodeToJPG(95));
            }
            Debug.Log("Study PASS");
        }finally{
            camera.targetTexture=null;RenderTexture.active=previous;
            RenderTexture.ReleaseTemporary(graded);
            scene.Release();Object.DestroyImmediate(scene);Object.DestroyImmediate(image);Object.DestroyImmediate(material);
        }
    }
}

