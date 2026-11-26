using UnityEngine;
using UnityEditor.Animations;
using UnityEditor;

/// <summary>
/// Setup animator controller for character animations.
/// Menu: Tools -> Animation Setup -> Configure Astronaut Animator
/// </summary>
public class AnimatorSetupEditor
{
#if UNITY_EDITOR
    [MenuItem("Tools/Animation Setup/Configure Astronaut Animator")]
    public static void ConfigureAstronautAnimator()
    {
        // Find the animator controller
        string controllerPath = "Assets/Stylized_Astronaut/Character/AstronautCharacterController.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);

        if (controller == null)
        {
            Debug.LogError("[AnimatorSetup] Controller not found at: " + controllerPath);
            return;
        }

        Debug.Log("[AnimatorSetup] Found controller, configuring...");

        // Get the base layer
        AnimatorStateMachine baseLayer = controller.layers[0].stateMachine;

        // Add IsJumping parameter if it doesn't exist
        AddParameterIfMissing(controller, "IsJumping", AnimatorControllerParameterType.Bool);

        Debug.Log("[AnimatorSetup] Parameters configured");

        // Get existing states
        AnimatorState idleState = FindAnimatorState(baseLayer, "Idle");
        AnimatorState runState = FindAnimatorState(baseLayer, "Run");
        AnimatorState jumpStartState = FindAnimatorState(baseLayer, "Jump_start");
        AnimatorState jumpLoopState = FindAnimatorState(baseLayer, "Jump_loop");
        AnimatorState jumpEndState = FindAnimatorState(baseLayer, "Jump_end");

        // If states don't exist, create them
        if (jumpStartState == null)
            jumpStartState = CreateAnimationState(baseLayer, "Jump_start", "Jump_start");

        if (jumpLoopState == null)
            jumpLoopState = CreateAnimationState(baseLayer, "Jump_loop", "Jump_loop");

        if (jumpEndState == null)
            jumpEndState = CreateAnimationState(baseLayer, "Jump_end", "Jump_end");

        Debug.Log("[AnimatorSetup] Animation states created/found");

        // Create transitions
        if (idleState != null && runState != null)
        {
            // Idle -> Run
            CreateTransition(idleState, runState, "Speed > 0.1", AnimatorConditionMode.Greater, 0.1f, 0.25f);
            CreateTransition(runState, idleState, "Speed < 0.1", AnimatorConditionMode.Less, 0.1f, 0.25f);
        }

        // Jump transitions from Any State
        if (jumpStartState != null)
        {
            CreateAnyStateTransition(baseLayer, jumpStartState, "IsJumping", AnimatorConditionMode.If, 0);
        }

        // Jump_start -> Jump_loop
        if (jumpStartState != null && jumpLoopState != null)
        {
            CreateTransition(jumpStartState, jumpLoopState, "Has Exit Time", AnimatorConditionMode.If, 0, 0.1f, hasExitTime: true);
        }

        // Jump_loop -> Jump_end
        if (jumpLoopState != null && jumpEndState != null)
        {
            CreateTransition(jumpLoopState, jumpEndState, "IsJumping=false", AnimatorConditionMode.IfNot, 0, 0.1f);
        }

        // Jump_end -> Idle
        if (jumpEndState != null && idleState != null)
        {
            CreateTransition(jumpEndState, idleState, "Has Exit Time", AnimatorConditionMode.If, 0, 0.1f, hasExitTime: true);
        }

        // Also transition from jump to run if grounded and moving
        if (jumpEndState != null && runState != null)
        {
            CreateTransition(jumpEndState, runState, "Speed > 0.1", AnimatorConditionMode.Greater, 0.1f, 0.1f);
        }

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();

        Debug.Log("[AnimatorSetup] ✓ Animator controller configured successfully!");
        Debug.Log("[AnimatorSetup] Animation states:");
        Debug.Log("  - Idle (default)");
        Debug.Log("  - Run (Speed > 0.1)");
        Debug.Log("  - Jump_start (IsJumping = true)");
        Debug.Log("  - Jump_loop (after Jump_start)");
        Debug.Log("  - Jump_end (IsJumping = false)");
        Debug.Log("[AnimatorSetup] All transitions are configured and ready!");
    }

    private static void AddParameterIfMissing(AnimatorController controller, string paramName, AnimatorControllerParameterType type)
    {
        foreach (var param in controller.parameters)
        {
            if (param.name == paramName)
            {
                Debug.Log($"[AnimatorSetup] Parameter '{paramName}' already exists");
                return;
            }
        }

        controller.AddParameter(paramName, type);
        Debug.Log($"[AnimatorSetup] Added parameter: {paramName}");
    }

    private static AnimatorState FindAnimatorState(AnimatorStateMachine stateMachine, string stateName)
    {
        foreach (var state in stateMachine.states)
        {
            if (state.state.name == stateName)
                return state.state;
        }
        return null;
    }

    private static AnimatorState CreateAnimationState(AnimatorStateMachine stateMachine, string stateName, string clipName)
    {
        // Load animation clip from Astronaut.fbx
        AnimationClip clip = LoadAnimationClip(clipName);

        AnimatorState state = stateMachine.AddState(stateName);
        state.motion = clip;
        state.speed = 1f;

        if (clip == null)
        {
            Debug.LogWarning($"[AnimatorSetup] Animation clip '{clipName}' not found in Astronaut.fbx");
        }
        else
        {
            Debug.Log($"[AnimatorSetup] Created state '{stateName}' with clip '{clipName}'");
        }

        return state;
    }

    private static AnimationClip LoadAnimationClip(string clipName)
    {
        // Try to load from Astronaut.fbx
        string fbxPath = "Assets/Stylized_Astronaut/Character/Astronaut.fbx";
        Object[] objects = UnityEditor.AssetDatabase.LoadAllAssetsAtPath(fbxPath);

        foreach (Object obj in objects)
        {
            if (obj is AnimationClip clip && clip.name == clipName)
            {
                Debug.Log($"[AnimatorSetup] Loaded clip: {clipName}");
                return clip;
            }
        }

        Debug.LogWarning($"[AnimatorSetup] Could not find animation clip '{clipName}' in {fbxPath}");
        return null;
    }

    private static void CreateTransition(AnimatorState fromState, AnimatorState toState, string debugName, AnimatorConditionMode conditionMode, float threshold, float duration = 0.25f, bool hasExitTime = false)
    {
        AnimatorStateTransition transition = fromState.AddTransition(toState);
        transition.hasExitTime = hasExitTime;
        transition.exitTime = 0.85f;
        transition.duration = duration;
        transition.canTransitionToSelf = false;

        if (conditionMode == AnimatorConditionMode.If)
        {
            transition.AddCondition(AnimatorConditionMode.If, 0, "IsJumping");
        }
        else if (conditionMode == AnimatorConditionMode.IfNot)
        {
            transition.AddCondition(AnimatorConditionMode.IfNot, 0, "IsJumping");
        }
        else if (conditionMode == AnimatorConditionMode.Greater)
        {
            transition.AddCondition(AnimatorConditionMode.Greater, threshold, "Speed");
        }
        else if (conditionMode == AnimatorConditionMode.Less)
        {
            transition.AddCondition(AnimatorConditionMode.Less, threshold, "Speed");
        }

        Debug.Log($"[AnimatorSetup] Created transition: {fromState.name} → {toState.name} ({debugName})");
    }

    private static void CreateAnyStateTransition(AnimatorStateMachine stateMachine, AnimatorState toState, string paramName, AnimatorConditionMode conditionMode, float threshold)
    {
        AnimatorStateTransition transition = stateMachine.AddAnyStateTransition(toState);
        transition.hasExitTime = false;
        transition.duration = 0.1f;
        transition.canTransitionToSelf = false;

        if (conditionMode == AnimatorConditionMode.If)
        {
            transition.AddCondition(AnimatorConditionMode.If, 0, paramName);
        }
        else if (conditionMode == AnimatorConditionMode.IfNot)
        {
            transition.AddCondition(AnimatorConditionMode.IfNot, 0, paramName);
        }

        Debug.Log($"[AnimatorSetup] Created Any State transition → {toState.name}");
    }
#endif
}
