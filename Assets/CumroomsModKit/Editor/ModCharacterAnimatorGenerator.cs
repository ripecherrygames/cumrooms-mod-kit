using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Mods.Editor
{
    public static class ModCharacterAnimatorGenerator
    {
        [MenuItem("Cumrooms Mod Kit/Generate Character Animator Controller")]
        public static void Generate()
        {
            var path = EditorUtility.SaveFilePanelInProject(
                "Save Animator Controller",
                "CustomCharacterAnimator",
                "controller",
                "Choose where to save the animator controller."
            );
            if (string.IsNullOrEmpty(path)) return;

            var ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);

            // ── Parameters ────────────────────────────────────────────────────────────
            ctrl.AddParameter("Walking", AnimatorControllerParameterType.Bool);
            ctrl.AddParameter("Dead",    AnimatorControllerParameterType.Bool);
            ctrl.AddParameter("Horny",   AnimatorControllerParameterType.Bool);
            ctrl.AddParameter("Blinded", AnimatorControllerParameterType.Bool);
            ctrl.AddParameter(new AnimatorControllerParameter
            {
                name         = "Walking Speed",
                type         = AnimatorControllerParameterType.Float,
                defaultFloat = 1f
            });

            // ── Base Layer ────────────────────────────────────────────────────────────
            var baseMachine = ctrl.layers[0].stateMachine;

            var idle    = baseMachine.AddState("Idle");
            var walking = baseMachine.AddState("Walking Forwards");
            var horny   = baseMachine.AddState("Horny Spray");
            var death   = baseMachine.AddState("Death Animation");

            baseMachine.defaultState = idle;

            walking.speedParameterActive = true;
            walking.speedParameter       = "Walking Speed";

            // Idle → Walking Forwards
            AddTransition(idle, walking, "Walking", true);

            // Walking Forwards → Idle
            AddTransition(walking, idle, "Walking", false);

            // Idle / Walking → Horny Spray
            AddTransition(idle,    horny, "Horny", true);
            AddTransition(walking, horny, "Horny", true);

            // Horny Spray → Idle
            AddTransition(horny, idle, "Horny", false);

            // Any State → Death Animation (won't re-trigger itself)
            var anyToDeath = baseMachine.AddAnyStateTransition(death);
            anyToDeath.AddCondition(AnimatorConditionMode.If, 0, "Dead");
            anyToDeath.hasExitTime       = false;
            anyToDeath.duration          = 0.1f;
            anyToDeath.canTransitionToSelf = false;

            // ── Layer 1: "Up" ─────────────────────────────────────────────────────────
            ctrl.AddLayer("Up");

            // ctrl.layers is a copy — must read, modify, write back for struct fields
            var layers = ctrl.layers;
            layers[1].defaultWeight = 1f;
            layers[1].blendingMode  = AnimatorLayerBlendingMode.Override;
            ctrl.layers = layers;

            var upMachine = ctrl.layers[1].stateMachine;

            var upEmpty   = upMachine.AddState("Empty");
            var upBlinded = upMachine.AddState("Blinded");
            upMachine.defaultState = upEmpty;

            AddTransition(upEmpty,   upBlinded, "Blinded", true);
            AddTransition(upBlinded, upEmpty,   "Blinded", false);

            // ── Save ──────────────────────────────────────────────────────────────────
            AssetDatabase.SaveAssets();
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = ctrl;

            Debug.Log($"[ModKit] Animator controller created at '{path}'. " +
                      "Assign your animation clips to each state, then set the Avatar on your character's Animator component.");
        }

        private static AnimatorStateTransition AddTransition(
            AnimatorState from, AnimatorState to,
            string parameter, bool ifTrue,
            float duration = 0.1f)
        {
            var t = from.AddTransition(to);
            t.AddCondition(ifTrue ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0, parameter);
            t.hasExitTime = false;
            t.duration    = duration;
            return t;
        }
    }
}
