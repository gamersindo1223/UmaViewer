// Tests use generated transforms only. They never open a live scene or read game data.
using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live;
using UnityEngine;
#if !OFFLINE_CHECK_ONLY
using NUnit.Framework;
#endif

public static class OfflineAvatarPoseChecks
{
    static void Expect(bool value, string label)
    {
        if (!value) throw new InvalidOperationException("Check failed: " + label);
    }
    static void Reject(Action action, string label)
    {
        try { action(); }
        catch (ArgumentException) { return; }
        throw new InvalidOperationException("Expected rejection: " + label);
    }
    static Transform Node(Transform parent, string name)
    {
        var node = new GameObject(name).transform;
        node.SetParent(parent, false);
        return node;
    }
    static Dictionary<string,Transform> Skeleton(Transform parent)
    {
        var bones = new Dictionary<string,Transform>();
        foreach (string s in OfflineAvatarPose.RequiredNames)
        {
            Transform host = parent;
            if (s == "Waist") host = bones["Hip"];
            if (s == "Chest") host = bones["Waist"];
            if (s == "Head") host = bones["Chest"];
            bones[s] = Node(host, s);
            bones[s].localPosition = Vector3.up * .3f;
        }
        return bones;
    }
    public static string[] Run()
    {
        var passed = new List<string>();
        var source = Node(null, "SyntheticPosition");
        var anchor = Node(null, "Anchor");
        try
        {
            var target = Node(anchor, "Model");
            var a = Skeleton(source); var b = Skeleton(target);
            var profile = new OfflineSlot { slot=1, model="Fixture_A", hipScale=1.5f };
            var specific = new OfflineSlot {slot=1, musicId=19, model="Fixture_B"};
            var catalog = new OfflineCatalog { slots=new[] {profile, specific} };
            Expect(catalog.Select(1,19)==specific && catalog.Select(1,42)==profile && catalog.Select(2,19)==null, "specific and fallback");
            passed.Add("song-specific override; default and unassigned slots");
            var parsed=JsonUtility.FromJson<OfflineCatalog>(JsonUtility.ToJson(catalog));
            Expect(parsed.Select(1,19).model=="Fixture_B" && parsed.Select(1,42).hipScale==1.5f,"JSON roundtrip");
            passed.Add("catalog JSON roundtrip");
            Reject(()=>new OfflineSlot {slot=1,model="../escape"}.Validate(),"relative model path");
            Reject(()=>new OfflineSlot {slot=1,model="Fixture",scale=float.NaN}.Validate(),"bad scale");
            Reject(()=>new OfflineSlot {slot=0,model="Fixture"}.Validate(),"slot numbering");
            Reject(()=>new OfflineCatalog { slots=new[] {profile,profile} }.Select(1,4),"duplicate selector");
            passed.Add("unsafe paths, invalid scales, zero and ambiguous slots rejected");
            source.rotation = Quaternion.Euler(0,135,0);
            target.localRotation = Quaternion.Euler(0,90,0);
            a["Chest"].localRotation = Quaternion.Euler(0,0,14);
            b["Chest"].localRotation = Quaternion.Euler(18,0,0);
            b["Head"].localRotation = Quaternion.Euler(0,25,0);
            var original = b["Chest"].rotation; var originalHead=b["Head"].rotation;
            var pose = new OfflineAvatarPose(source,anchor,target,profile);
            pose.Apply();
            Expect(pose.BoundCount==OfflineAvatarPose.RequiredNames.Count() && Quaternion.Angle(original,b["Chest"].rotation)<.08f, "bind preserved");
            passed.Add("non-identical bind rotations and missing optional joints");
            var delta=Quaternion.Euler(0,0,31);
            a["Chest"].localRotation=delta*a["Chest"].localRotation;
            var hip=b["Hip"].position;
            a["Hip"].localPosition += Vector3.right*.2f;
            pose.Apply();
            Expect(Quaternion.Angle(delta*original,b["Chest"].rotation)<.08f && Quaternion.Angle(delta*originalHead,b["Head"].rotation)<.08f,"rotations");
            passed.Add("parent-first delta; no duplicate rotation on child");
            Expect(Vector3.Distance(b["Hip"].position,hip+Vector3.right*.3f)<.0001f,"hip calibration");
            passed.Add("scaled hip displacement");
            anchor.rotation=Quaternion.Euler(0,-45,0); anchor.position=new Vector3(1,0,2);
            source.rotation=Quaternion.Euler(0,-45,0); source.position=anchor.position;
            for(int i=0;i<70;i++) pose.Apply();
            Expect(Quaternion.Angle(anchor.rotation*delta*original,b["Chest"].rotation)<.08f,"motion drift");
            Expect(Vector3.Distance(anchor.InverseTransformPoint(b["Hip"].position),hip+Vector3.right*.3f)<.0001f,"world motion drift");
            passed.Add("repeated samples, rotated and translated stage root");
            b["Head"].name="DifferentHead";
            Reject(()=>new OfflineAvatarPose(source,anchor,target,profile),"missing head");
            profile.bones=new[] {new OfflineBoneMap {source="Head",target="Hip/Waist/Chest/DifferentHead"}};
            new OfflineAvatarPose(source,anchor,target,profile).Apply();
            passed.Add("missing required bone fails; explicit target path works");
            Node(target,"Waist");
            Reject(()=>new OfflineAvatarPose(source,anchor,target,profile),"duplicate target");
            passed.Add("ambiguous bone names rejected");
            UnityEngine.Object.DestroyImmediate(a["Wrist_R"].gameObject);
            bool failed=false;
            try { pose.Apply(); } catch(InvalidOperationException) { failed=true; }
            Expect(failed,"lost joint signal");
            passed.Add("lost joint signals release instead of continuing");
            return passed.ToArray();
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(anchor.gameObject);
            UnityEngine.Object.DestroyImmediate(source.gameObject);
        }
    }
#if OFFLINE_CHECK_ONLY
    public static void Batch()
    {
        var result=Run();
        System.IO.File.WriteAllLines("pose-checks.txt",result);
        Debug.Log("Offline pose checks passed: "+result.Length);
    }
#endif
}
#if !OFFLINE_CHECK_ONLY
public class OfflineAvatarPoseTests
{
    [Test] public void SyntheticRigAndCatalog() => Assert.That(OfflineAvatarPoseChecks.Run().Length, Is.EqualTo(10));
}
#endif
