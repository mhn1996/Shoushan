using System.Collections;
public sealed partial class Game {
    // Inspect exactly the world depth attachment used by the on-screen composite.
    IEnumerator DepthCapture(string location){
        lens.SetFloat("_DepthMode",-1);
        yield return Capture(location+"-sharp");
        lens.SetFloat("_DepthMode",1);
        yield return Capture(location+"-depth");
        lens.SetFloat("_DepthMode",0);
    }
}
