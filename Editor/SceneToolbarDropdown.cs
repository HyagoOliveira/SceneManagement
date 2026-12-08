using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Toolbars;
using UnityEngine;

namespace ActionCode.SceneManagement.Editor
{
    /// <summary>
    /// Creates a Scene Selector Dropdown button in the Toolbar.
    /// </summary>
    /// <remarks>Only Scenes presents in the build will be available.</remarks>
    public static class SceneToolbarDropdown
    {
        [MainToolbarElement("Action Code/Scene Selector", defaultDockPosition = MainToolbarDockPosition.Left)]
        public static MainToolbarElement CreateSceneSelectorDropdown()
        {
            var icon = EditorGUIUtility.IconContent("SceneAsset Icon").image as Texture2D;
            var content = new MainToolbarContent("Scenes", icon, tooltip: "Open a Scene present in the Build");
            return new MainToolbarDropdown(content, ShowSceneDropdown);
        }

        private static void ShowSceneDropdown(Rect rect)
        {
            var menu = new GenericMenu();
            var buildScenes = EditorBuildSettings.scenes;
            var currentScenePath = EditorSceneManager.GetActiveScene().path;
            var hasItems = false;

            foreach (var buildScene in buildScenes)
            {
                if (!buildScene.enabled) continue;

                var path = buildScene.path;
                if (!IsAssetScene(path)) continue;

                var item = new GUIContent(GetMenuPath(path));
                var isCurrentScene = string.Equals(
                    currentScenePath,
                    path,
                    StringComparison.Ordinal
                );

                menu.AddItem(item, on: isCurrentScene, () => OpenScene(path));
                hasItems = true;
            }

            if (!hasItems) menu.AddDisabledItem(new GUIContent("No Asset scenes in Build Settings"));

            menu.ShowAsContext();
        }

        private static string GetMenuPath(string path)
        {
            var normalizedPath = path.Replace('\\', '/');
            var parent = Path.GetFileName(Path.GetDirectoryName(normalizedPath));
            var sceneName = Path.GetFileNameWithoutExtension(normalizedPath);
            return string.IsNullOrEmpty(parent) ? sceneName : $"{parent}/{sceneName}";
        }

        private static bool IsAssetScene(string path) =>
            path.StartsWith("Assets/", StringComparison.Ordinal);

        private static void OpenScene(string path)
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("Cannot open Scene while in Play Mode.");
                return;
            }

            var openScene = EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
            if (openScene) EditorSceneManager.OpenScene(path);
        }
    }
}