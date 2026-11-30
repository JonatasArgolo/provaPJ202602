using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SpriteSetBuilder
{
    // Nome dos sprites: Estado_linha_coluna  (ex.: Idle_3_12 = Idle, direção 3, quadro 12)
    static readonly Regex NameRegex = new Regex(@"^(?<state>.+)_(?<row>\d+)_(?<col>\d+)$");
    const string SpritesRoot = "Assets/Sprites";
    const string OutputFolder = "Assets/SpriteSets";
    const float DefaultFps = 12f;

    // ---------------------------------------------------------------- 1) Criar SpriteSets

    [MenuItem("Tools/Sprites/1 - Criar SpriteSets (Sobrevivente, Zombie, GunFire)")]
    static void BuildAll()
    {
        if (!AssetDatabase.IsValidFolder(SpritesRoot))
        {
            EditorUtility.DisplayDialog("Sprites", "Pasta " + SpritesRoot + " não encontrada.", "OK");
            return;
        }

        foreach (string folder in AssetDatabase.GetSubFolders(SpritesRoot))
        {
            if (Path.GetFileName(folder).StartsWith("Blood")) continue;
            Build(folder);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("SpriteSets criados em " + OutputFolder + ". Confira as linhas acima no Console.");
    }

    static void Build(string folder)
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folder });
        var states = new SortedDictionary<string, SortedDictionary<int, SortedDictionary<int, Sprite>>>();

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                Sprite sprite = o as Sprite;
                if (sprite == null) continue;

                Match m = NameRegex.Match(sprite.name);
                if (!m.Success) continue;

                string state = m.Groups["state"].Value;
                int row = int.Parse(m.Groups["row"].Value);
                int col = int.Parse(m.Groups["col"].Value);

                if (!states.ContainsKey(state)) states[state] = new SortedDictionary<int, SortedDictionary<int, Sprite>>();
                if (!states[state].ContainsKey(row)) states[state][row] = new SortedDictionary<int, Sprite>();
                states[state][row][col] = sprite;
            }
        }

        string folderName = Path.GetFileName(folder);
        if (states.Count == 0)
        {
            Debug.LogWarning("[" + folderName + "] nenhum sprite no padrão Estado_linha_coluna encontrado.");
            return;
        }

        if (!AssetDatabase.IsValidFolder(OutputFolder)) AssetDatabase.CreateFolder("Assets", "SpriteSets");

        string assetPath = OutputFolder + "/SpriteSet_" + folderName + ".asset";
        SpriteSet set = AssetDatabase.LoadAssetAtPath<SpriteSet>(assetPath);
        if (set == null)
        {
            set = ScriptableObject.CreateInstance<SpriteSet>();
            AssetDatabase.CreateAsset(set, assetPath);
        }

        var clips = new List<SpriteSet.Clip>();
        var report = new List<string>();
        foreach (var st in states)
        {
            int maxRow = st.Value.Keys.Max();
            var dirs = new SpriteSet.Direction[maxRow + 1];
            for (int r = 0; r <= maxRow; r++)
            {
                dirs[r] = new SpriteSet.Direction
                {
                    frames = st.Value.ContainsKey(r) ? st.Value[r].Values.ToArray() : new Sprite[0]
                };
            }

            SpriteSet.Clip old = set.Get(st.Key);
            clips.Add(new SpriteSet.Clip
            {
                name = st.Key,
                fps = old != null ? old.fps : DefaultFps,
                directions = dirs
            });

            report.Add(st.Key + " (" + dirs.Length + " dir x " + dirs[0].frames.Length + " quadros)");
        }

        set.clips = clips.ToArray();
        EditorUtility.SetDirty(set);
        Debug.Log("[SpriteSet_" + folderName + "] " + string.Join(", ", report));
    }

    // ---------------------------------------------------------------- utilidades

    static SpriteSet Load(string assetName)
    {
        foreach (string guid in AssetDatabase.FindAssets(assetName + " t:SpriteSet"))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(p) == assetName)
                return AssetDatabase.LoadAssetAtPath<SpriteSet>(p);
        }
        return null;
    }

    static DirectionalSpriteAnimator PrepareObject(GameObject go, SpriteSet set, string startState)
    {
        Animator animator = go.GetComponent<Animator>();
        if (animator != null) Object.DestroyImmediate(animator, true); // o Animator sobrescreveria o sprite

        DirectionalSpriteAnimator d = go.GetComponent<DirectionalSpriteAnimator>();
        if (d == null) d = go.AddComponent<DirectionalSpriteAnimator>();
        d.spriteSet = set;
        d.startState = startState;
        EditorUtility.SetDirty(d);
        return d;
    }

    static SpriteSet ZombieSetFor(string objName, SpriteSet z1, SpriteSet z2, SpriteSet z3)
    {
        if (objName.StartsWith("Zombie1") || objName.StartsWith("Andarilho")) return z1;
        if (objName.StartsWith("Zombie2") || objName.StartsWith("Turista")) return z2;
        if (objName.StartsWith("Zombie3") || objName.StartsWith("Trabalhador")) return z3;
        return null;
    }

    // ---------------------------------------------------------------- 2) Zumbis (prefabs + cena)

    [MenuItem("Tools/Sprites/2 - Aplicar nos zumbis (prefabs e cena)")]
    static void ApplyToZombies()
    {
        SpriteSet z1 = Load("SpriteSet_Zombie1");
        SpriteSet z2 = Load("SpriteSet_Zombie2");
        SpriteSet z3 = Load("SpriteSet_Zombie3");
        if (z1 == null || z2 == null || z3 == null)
        {
            EditorUtility.DisplayDialog("Sprites", "SpriteSets dos zumbis não encontrados. Rode primeiro a opção 1.", "OK");
            return;
        }

        // 2a) prefabs (os spawners usam estes)
        int prefabCount = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            SpriteSet set = ZombieSetFor(Path.GetFileNameWithoutExtension(path), z1, z2, z3);
            if (set == null) continue;

            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                if (root.GetComponent<ZombieController>() != null)
                {
                    PrepareObject(root, set, "Idle");
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                    prefabCount++;
                }
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // 2b) zumbis soltos na cena (filhos de Zombies). Os que são instâncias de prefab já foram atualizados acima.
        int sceneCount = 0;
        GameObject parent = GameObject.Find("Zombies");
        if (parent != null)
        {
            foreach (Transform child in parent.transform)
            {
                if (PrefabUtility.IsPartOfPrefabInstance(child.gameObject)) continue;
                SpriteSet set = ZombieSetFor(child.name, z1, z2, z3);
                if (set == null) continue;
                PrepareObject(child.gameObject, set, "Idle");
                sceneCount++;
            }
            EditorSceneManager.MarkSceneDirty(parent.scene);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Zumbis atualizados: " + prefabCount + " prefabs e " + sceneCount + " objetos da cena. Salve a cena (Ctrl+S).");
    }

    // ---------------------------------------------------------------- 3) Player

    [MenuItem("Tools/Sprites/3 - Aplicar no Player (SpriteSet_Sobrevivente1)")]
    static void ApplyToPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        SpriteSet set = Load("SpriteSet_Sobrevivente1");
        if (player == null || set == null)
        {
            EditorUtility.DisplayDialog("Sprites", "Player (tag Player) ou SpriteSet_Sobrevivente1 não encontrado.", "OK");
            return;
        }

        PrepareObject(player, set, "Idle");
        EditorSceneManager.MarkSceneDirty(player.scene);
        Debug.Log("Player atualizado. Salve a cena (Ctrl+S).");
    }
}
