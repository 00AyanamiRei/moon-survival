#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public class AnimatorSetup
{
    [MenuItem("Tools/Animation Setup/Configure Astronaut Animator")]
    public static void SetupAnimator()
    {
        string path = "Assets/Stylized_Astronaut/Character/AstronautCharacterController.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);

        if (controller == null)
        {
            Debug.LogError("Controller not found at: " + path);
            return;
        }

        bool hasIsJumping = false;
        foreach (var param in controller.parameters)
            if (param.name == "IsJumping") hasIsJumping = true;

        if (!hasIsJumping)
        {
            controller.AddParameter("IsJumping", AnimatorControllerParameterType.Bool);
            Debug.Log("[AnimatorSetup] Added IsJumping parameter");
        }

        string fbxPath = "Assets/Stylized_Astronaut/Character/Astronaut.fbx";
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(fbxPath);

        AnimationClip jumpStart = null, jumpLoop = null, jumpEnd = null, walk = null;

        foreach (Object asset in assets)
        {
            if (asset is AnimationClip clip)
            {
                if (clip.name == "Jump_start") jumpStart = clip;
                else if (clip.name == "Jump_loop") jumpLoop = clip;
                else if (clip.name == "Jump_end")  jumpEnd = clip;
                else if (clip.name == "Walk")      walk = clip;
            }
        }

        AnimatorControllerLayer layer = controller.layers[0];
        AnimatorStateMachine sm = layer.stateMachine;

        AnimatorState walkState    = FindOrCreateState(sm, "Walk", walk);
        AnimatorState jumpStartState = FindOrCreateState(sm, "Jump_start", jumpStart);
        AnimatorState jumpLoopState  = FindOrCreateState(sm, "Jump_loop", jumpLoop);
        AnimatorState jumpEndState   = FindOrCreateState(sm, "Jump_end", jumpEnd);

        AnimatorState idleState = null, runState = null;
        foreach (var s in sm.states)
        {
            if (s.state.name == "Idle") idleState = s.state;
            if (s.state.name == "Run")  runState  = s.state;
        }

        if (idleState != null)
        {
            AddTransition(idleState, walkState, "Speed", AnimatorConditionMode.Greater, 0.1f, false);
            AddTransition(walkState, idleState, "Speed", AnimatorConditionMode.Less, 0.1f, false);
        }

        AnimatorStateTransition jumpTrans = sm.AddAnyStateTransition(jumpStartState);
        jumpTrans.AddCondition(AnimatorConditionMode.If, 0, "IsJumping");
        jumpTrans.hasExitTime = false;
        jumpTrans.duration = 0.1f;

        // Jump_start -> Jump_loop
        AddTransitionWithExit(jumpStartState, jumpLoopState);

        // Jump_loop -> Jump_end
        AddTransition(jumpLoopState, jumpEndState, "IsJumping", AnimatorConditionMode.IfNot, 0, false);

        // Jump_end -> Idle
        AddTransitionWithExit(jumpEndState, idleState);

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("[AnimatorSetup] Done!");
    }

    private static AnimatorState FindOrCreateState(AnimatorStateMachine sm, string name, AnimationClip clip)
    {
        foreach (var s in sm.states)
            if (s.state.name == name) return s.state;

        AnimatorState state = sm.AddState(name);
        if (clip != null) state.motion = clip;
        return state;
    }

    private static void AddTransition(AnimatorState from, AnimatorState to,
        string param, AnimatorConditionMode mode, float threshold, bool hasExitTime)
    {
        AnimatorStateTransition t = from.AddTransition(to);
        t.AddCondition(mode, threshold, param);
        t.hasExitTime = hasExitTime;
        t.duration = 0.1f;
    }

    private static void AddTransitionWithExit(AnimatorState from, AnimatorState to)
    {
        AnimatorStateTransition t = from.AddTransition(to);
        t.hasExitTime = true;
        t.exitTime = 0.9f;
        t.duration = 0.1f;
    }
}
#endif
