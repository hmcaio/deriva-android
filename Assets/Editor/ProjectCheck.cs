// SPDX-License-Identifier: GPL-3.0-or-later
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Player;
using UnityEditor.SceneManagement;
using UnityEngine;

// Batch run: unity run . -- -executeMethod ProjectCheck.Run
public static class ProjectCheck
{
    public static void Run()
    {
        foreach (var scene in EditorBuildSettings.scenes)
        {
            var opened = EditorSceneManager.OpenScene(scene.path, OpenSceneMode.Single);
            Report(scene.path, opened.GetRootGameObjects());
        }

        foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            Report(path, new[] { AssetDatabase.LoadAssetAtPath<GameObject>(path) });
        }

        CompileForAndroid();
    }

    static void Report(string label, IEnumerable<GameObject> roots)
    {
        var problems = new List<string>();
        var objects = roots.SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject).ToList();

        foreach (var go in objects)
        {
            if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go) > 0)
                problems.Add("script " + go.name);

            var filter = go.GetComponent<MeshFilter>();
            if (filter != null && filter.sharedMesh == null)
                problems.Add("mesh " + go.name);

            var collider = go.GetComponent<MeshCollider>();
            if (collider != null && collider.sharedMesh == null)
                problems.Add("collider mesh " + go.name);

            var renderer = go.GetComponent<Renderer>();
            if (renderer != null && renderer.enabled && renderer.sharedMaterials.Any(m => m == null))
                problems.Add("material " + renderer.GetType().Name + " " + go.name);
        }

        var summary = problems.GroupBy(p => p).Select(g => g.Key + " x" + g.Count());
        Debug.Log($"[check] {label}: {objects.Count} objects; missing: {string.Join(", ", summary)}");
    }

    // The Editor only compiles its own branch of the platform #if blocks.
    static void CompileForAndroid()
    {
        var settings = new ScriptCompilationSettings { target = BuildTarget.Android, group = BuildTargetGroup.Android };
        var result = PlayerBuildInterface.CompilePlayerScripts(settings, "Temp/ProjectCheck");
        var ok = result.assemblies != null && result.assemblies.Contains("Assembly-CSharp.dll");
        Debug.Log("[check] Android player scripts compiled: " + ok);
    }
}
