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
            catalog.Choose(1,19,null);
            catalog.Choose(2,19,profile);
            catalog.Choose(2,42,specific);
            Expect(catalog.Select(1,19)==null && catalog.Select(1,42)==profile, "explicit native is song scoped");
            var moved = catalog.Select(2,19);
            Expect(moved.slot==2 && moved.musicId==19 && moved.hipScale==1.5f && profile.slot==1, "move preserves calibration and template");
            Reject(()=>catalog.Choose(1,19,new OfflineSlot {slot=1,model="Other"}), "unregistered swap");
            catalog.ResetSong(19);
            Expect(catalog.Select(1,19)==specific && catalog.Select(2,19)==null && catalog.Select(2,42).model==specific.model, "reset only current song");
            passed.Add("song-specific override; explicit native, calibrated swap and reset");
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
            foreach (var skeleton in new[] {a,b})
                foreach (string side in new[] {"_L","_R"})
                {
                    skeleton["Elbow"+side].SetParent(skeleton["Arm"+side],false);
                    skeleton["Wrist"+side].SetParent(skeleton["Elbow"+side],false);
                    skeleton["Knee"+side].SetParent(skeleton["Thigh"+side],false);
                    skeleton["Ankle"+side].SetParent(skeleton["Knee"+side],false);
                }
            b["Arm_L"].localRotation=Quaternion.Euler(0,0,46);
            var rest = b["Elbow_L"].position;
            profile.alignLimbs=true;
            var calibrated = new OfflineAvatarPose(source,anchor,target,profile);
            Expect(b["Elbow_L"].position==rest,"binding must not change another outfit's rest pose");
            calibrated.Apply();
            Expect(Vector3.Angle(b["Wrist_L"].position-b["Arm_L"].position,Vector3.up)<.05f,"A-pose aligns with source");
            profile.alignLimbs=false;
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
    // Match the split Root/{Hip,Waist} and body/face neck hierarchy of the inspected
    // export. All transforms and calibration values here are generated test inputs.
    public static string[] RunSplitRig()
    {
        var passed = new List<string>();
        var source = Node(null, "Position");
        var anchor = Node(null, "VisualAnchor");
        try
        {
            var a = Skeleton(source);
            var srcNeck = Node(a["Chest"], "Neck");
            a["Head"].SetParent(srcNeck, false);
            var target = Node(anchor, "SyntheticRig");
            var root = Node(Node(target, "Position"), "Root");
            root.localPosition = new Vector3(.1f, .8f, -.2f);
            var hip = Node(root, "Hip");
            hip.localPosition = Vector3.down * .1f;
            var waist = Node(root, "Waist");
            var chest = Node(waist, "Chest");
            var neck = Node(chest, "Neck");
            var head = Node(neck, "Head");
            head.localRotation = Quaternion.Euler(12, 7, -4);
            foreach (string side in new[] {"_L", "_R"})
            {
                var shoulder = Node(chest, "Shoulder" + side);
                Node(Node(Node(shoulder, "Arm" + side), "Elbow" + side), "Wrist" + side);
                Node(Node(Node(hip, "Thigh" + side), "Knee" + side), "Ankle" + side);
            }
            var profile = new OfflineSlot {slot=1, model="Fixture", rig="cgss", hipScale=1.25f};
            var loaded = JsonUtility.FromJson<OfflineSlot>(JsonUtility.ToJson(profile));
            Expect(loaded.rig == "cgss" && OfflineAvatarPose.ValidateTarget(target, loaded) == 19, "single head validation");
            passed.Add("opt-in split rig round trip and single head");
            var part = Node(neck, "HeadAssembly");
            var secondNeck = Node(Node(part, "Position"), "Neck");
            var secondHead = Node(secondNeck, "Head");
            secondHead.localRotation = Quaternion.Euler(-20, 32, 4);
            Reject(() => OfflineAvatarPose.ValidateTarget(target, new OfflineSlot {slot=1, model="Generic"}), "generic duplicate heads");
            Reject(() => new OfflineSlot {slot=1, model="Fixture", rig="unknown"}.Validate(), "unknown profile");
            passed.Add("generic duplicate rejection and unknown rig rejection");
            var hipBind = hip.position; var waistBind = waist.position;
            var headBind = head.rotation; var secondBind = secondHead.rotation;
            var pose = new OfflineAvatarPose(source, anchor, target, loaded);
            pose.Apply();
            Expect(pose.BoundCount == 18 && Quaternion.Angle(head.rotation, headBind) < .08f &&
                   Quaternion.Angle(secondHead.rotation, secondBind) < .08f, "both bind rotations");
            passed.Add("separate face and body head preserve different bind frames");
            Vector3 displacement = new Vector3(.13f, .2f, -.08f);
            a["Hip"].localPosition += displacement;
            var yaw = Quaternion.Euler(0, 32, 0);
            var tilt = Quaternion.Euler(11, 0, 0);
            srcNeck.localRotation = yaw;
            a["Head"].localRotation = tilt;
            pose.Apply();
            Expect(Vector3.Distance(hip.position, hipBind + displacement * profile.hipScale) < .0001f &&
                   Vector3.Distance(waist.position, waistBind + displacement * profile.hipScale) < .0001f,
                   "pelvis/torso separation");
            passed.Add("shared-root translation moves pelvis and torso once");
            Expect(Quaternion.Angle(head.rotation, yaw * tilt * headBind) < .08f &&
                   Quaternion.Angle(secondHead.rotation, yaw * tilt * secondBind) < .08f, "head rotation applied twice");
            passed.Add("both heads receive the composed neck and head motion once");
            anchor.localScale = Vector3.one * 1.6f;
            anchor.SetPositionAndRotation(new Vector3(-2, 4, 1), Quaternion.Euler(0, -120, 0));
            source.SetPositionAndRotation(anchor.position, anchor.rotation);
            for (int i = 0; i < 80; i++) pose.Apply();
            Expect(Vector3.Distance(anchor.InverseTransformPoint(waist.position), waistBind + displacement * profile.hipScale) < .0001f &&
                   Quaternion.Angle(secondHead.rotation, anchor.rotation * yaw * tilt * secondBind) < .08f, "formation drift");
            passed.Add("repeated samples preserve scaled, rotated formation placement");
            var extra = Node(Node(Node(Node(neck, "ConflictingPart"), "Position"), "Neck"), "Head");
            Reject(() => OfflineAvatarPose.ValidateTarget(target, profile), "ambiguous extra head");
            UnityEngine.Object.DestroyImmediate(extra.gameObject);
            passed.Add("multiple attached heads rejected before playback");
            var wrist = chest.Find("Shoulder_L/Arm_L/Elbow_L/Wrist_L");
            var elbow = wrist.parent;
            wrist.SetParent(hip, false);
            Reject(() => OfflineAvatarPose.ValidateTarget(target, profile), "misplaced wrist");
            wrist.SetParent(elbow, false);
            waist.SetParent(hip, false);
            Reject(() => OfflineAvatarPose.ValidateTarget(target, profile), "missing shared root");
            waist.SetParent(root, false);
            passed.Add("disconnected limbs and incorrect root topology rejected");
            UnityEngine.Object.DestroyImmediate(secondHead.gameObject);
            bool failed = false;
            try { pose.Apply(); } catch (InvalidOperationException) { failed = true; }
            Expect(failed, "lost face binding");
            passed.Add("loss of an attached head signals native fallback");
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
        var result=Run().Concat(RunSplitRig()).ToArray();
        System.IO.File.WriteAllLines("pose-checks.txt",result);
        Debug.Log("Offline pose checks passed: "+result.Length);
    }
#endif
}
#if !OFFLINE_CHECK_ONLY
public class OfflineAvatarPoseTests
{
    [Test] public void CustomTintPreservesPeakAlphaAndBlackouts()
    {
        var warm = new Color(1f,.5f,.25f,.625f);
        Assert.That(OfflineLiveVisual.Tint(warm,1f),Is.EqualTo(warm));
        Assert.That(OfflineLiveVisual.Tint(warm,.5f),Is.EqualTo(new Color(1,.75f,.625f,.625f)));
        Assert.That(OfflineLiveVisual.Tint(Color.black,0f),Is.EqualTo(Color.black));
        var hdr = new Color(.4f,.6f,2f,0f);
        Assert.That(OfflineLiveVisual.Tint(hdr,0f),Is.EqualTo(new Color(2,2,2,0)));
    }
    [Test] public void SyntheticRigAndCatalog() => Assert.That(OfflineAvatarPoseChecks.Run().Length, Is.EqualTo(10));
    [Test] public void SplitPelvisAndAttachedHead() => Assert.That(OfflineAvatarPoseChecks.RunSplitRig().Length, Is.EqualTo(9));
}
#endif
