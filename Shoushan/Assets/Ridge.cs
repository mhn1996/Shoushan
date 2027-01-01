using UnityEngine;

// 原图主战区从北向南，每 384 地图单位取一次连通路宽，按 3/32 缩放。
public static class Ridge {
    public static Vector2 Project(float x,float y)=>new Vector2(480+(x-7648)*.09375f,245+(11616-y)*.09375f);
    public static readonly Vector2 Spawn=Project(7488,3776);
    public static readonly Vector2 Guard=Project(7648,10528);
    public static readonly int[] Rooms={1712,3792,5840,7872,9888,12144};
    static readonly int[] West={5280,5280,5280,5280,5280,5280,5472,5280,5472,5280,5536,5600,5728,5984,5600,5664,5664,5856,6112,5664,6048,5280,5280,6112,5280,5472};
    static readonly int[] East={9920,9920,9920,9920,9920,9920,9920,9920,9920,9664,9408,9920,9664,9536,9536,9536,9280,9216,9152,9152,9216,9536,9920,9920,9792,8960};
    public static float Edge(float y,bool east){
        var side=east?East:West;
        float at=Mathf.Clamp((y-176)/36,0,side.Length-1);
        int i=Mathf.Min((int)at,side.Length-2);
        return Project(Mathf.Lerp(side[i],side[i+1],at-i),11616).x;
    }
}