// COLOQUE ESTE ARQUIVO EM: Assets/Editor/ZombieTuneTool.cs
// Cria o menu Tools > Zombies > Ajustar collider e alcance de ataque
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ZombieTuneTool
{
   
    const float ColliderRadius = 0.15f;   // tamanho do CircleCollider2D dos zumbis
    const float AttackRange = 0.5f;       // distância (centro a centro) para o zumbi bater no player
  

    [MenuItem("Tools/Zombies/Ajustar collider e alcance de ataque")]
    static void Tune()
    {
        int prefabs = 0, scene = 0;

        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset == null || asset.GetComponent<ZombieController>() == null) continue;

            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                Apply(root);
                PrefabUtility.SaveAsPrefabAsset(root, path);
                prefabs++;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        GameObject parent = GameObject.Find("Zombies");
        if (parent != null)
        {
            foreach (Transform child in parent.transform)
            {
                // instâncias de prefab já recebem a mudança do prefab
                if (PrefabUtility.IsPartOfPrefabInstance(child.gameObject)) continue;
                if (child.GetComponent<ZombieController>() == null) continue;
                Apply(child.gameObject);
                scene++;
            }
            EditorSceneManager.MarkSceneDirty(parent.scene);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Zumbis ajustados: " + prefabs + " prefabs e " + scene + " objetos da cena. Salve a cena (Ctrl+S).");
    }

    static void Apply(GameObject go)
    {
        ZombieController z = go.GetComponent<ZombieController>();
        z.attackRange = AttackRange;
        EditorUtility.SetDirty(z);

        CircleCollider2D c = go.GetComponent<CircleCollider2D>();
        if (c != null)
        {
            c.radius = ColliderRadius;
            EditorUtility.SetDirty(c);
        }
    }
}