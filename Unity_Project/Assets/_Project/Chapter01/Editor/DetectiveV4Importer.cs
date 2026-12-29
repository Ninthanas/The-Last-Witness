using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace TLW.Editor
{
    // Scope is deliberately limited to the V4 female FBX. Never changes NPCs or third-party assets.
    internal sealed class DetectiveV4Importer : AssetPostprocessor
    {
        const string Target = "Assets/_Project/Chapter01/Resources/DemMot/Detective_V4_Rigged.fbx";
        void OnPreprocessModel()
        {
            if (!string.Equals(assetPath, Target, StringComparison.OrdinalIgnoreCase)) return;
            var importer = (ModelImporter)assetImporter;
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importAnimation = true;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importBlendShapes = false;
            importer.optimizeGameObjects = false; // keep bones available for future hand/prop constraints
            importer.maxBonesPerVertex = 4;
            importer.skinWeights = ModelImporterSkinWeights.Standard;
            var mapping = new (string human, string bone)[] {
                ("Hips","Hips"),("Spine","Spine"),("Chest","Chest"),("Neck","Neck"),("Head","Head"),
                ("LeftShoulder","Shoulder.L"),("LeftUpperArm","UpperArm.L"),("LeftLowerArm","LowerArm.L"),("LeftHand","Hand.L"),
                ("RightShoulder","Shoulder.R"),("RightUpperArm","UpperArm.R"),("RightLowerArm","LowerArm.R"),("RightHand","Hand.R"),
                ("LeftUpperLeg","UpperLeg.L"),("LeftLowerLeg","LowerLeg.L"),("LeftFoot","Foot.L"),("LeftToes","Toes.L"),
                ("RightUpperLeg","UpperLeg.R"),("RightLowerLeg","LowerLeg.R"),("RightFoot","Foot.R"),("RightToes","Toes.R")
            };
            HumanDescription description = importer.humanDescription;
            description.human = mapping.Select(m => new HumanBone {
                humanName=m.human, boneName=m.bone, limit=new HumanLimit { useDefaultValues=true }
            }).ToArray();
            description.armStretch=.05f; description.legStretch=.05f;
            description.upperArmTwist=.5f; description.lowerArmTwist=.5f;
            description.upperLegTwist=.5f; description.lowerLegTwist=.5f;
            importer.humanDescription = description;
        }
        void OnPreprocessAnimation()
        {
            if (!string.Equals(assetPath, Target, StringComparison.OrdinalIgnoreCase)) return;
            var importer = (ModelImporter)assetImporter;
            var clips = importer.defaultClipAnimations;
            if (clips == null || clips.Length == 0) return;
            foreach (var clip in clips)
            {
                string n = clip.name;
                clip.loopTime = n.EndsWith("TLW_Idle", StringComparison.OrdinalIgnoreCase)
                             || n.EndsWith("TLW_Walk", StringComparison.OrdinalIgnoreCase)
                             || n.EndsWith("TLW_Run", StringComparison.OrdinalIgnoreCase)
                             || n.EndsWith("TLW_Talk", StringComparison.OrdinalIgnoreCase);
                clip.loopPose = clip.loopTime;
                clip.lockRootRotation = true;
                clip.lockRootHeightY = true;
                clip.lockRootPositionXZ = true;
            }
            importer.clipAnimations = clips;
        }
    }
}
