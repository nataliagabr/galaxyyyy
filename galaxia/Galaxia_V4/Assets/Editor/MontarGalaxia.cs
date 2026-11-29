using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class MontarGalaxia
{
    const string Pasta = "Assets/GalaxiaGerada";
    const string Cena = Pasta + "/Galaxia.unity";
    static System.Random rng;
    static Material suave, estrela, poeira, brilho;

    static MontarGalaxia()
    {
        EditorApplication.delayCall += AbrirOuCriar;
    }

    static void AbrirOuCriar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Cena) == null)
        {
            if (!SceneManager.GetActiveScene().isDirty) Criar();
        }
        else if (string.IsNullOrEmpty(SceneManager.GetActiveScene().path) && !SceneManager.GetActiveScene().isDirty)
            EditorSceneManager.OpenScene(Cena);
    }

    [MenuItem("Galaxia/Abrir cena")]
    static void Abrir()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Cena) == null) Criar();
        else if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(Cena);
    }

    [MenuItem("Galaxia/Criar cena de particulas")]
    public static void Criar()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Cena) != null)
        {
            Abrir();
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        rng = new System.Random(881126);
        if (!AssetDatabase.IsValidFolder(Pasta)) AssetDatabase.CreateFolder("Assets", "GalaxiaGerada");
        if (!AssetDatabase.IsValidFolder(Pasta + "/Emissores")) AssetDatabase.CreateFolder(Pasta, "Emissores");
        if (!AssetDatabase.IsValidFolder(Pasta + "/Materiais")) AssetDatabase.CreateFolder(Pasta, "Materiais");
        var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        var cam = camObj.AddComponent<Camera>();
        camObj.transform.position = new Vector3(0, 0, -24);
        cam.orthographic = true;
        cam.orthographicSize = 6.1f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.010f, 0.008f, 0.026f, 1);
        cam.nearClipPlane = .1f;
        cam.farClipPlane = 100;
        cam.allowHDR = false;
        cam.allowMSAA = true;
        suave = MaterialParticula("Gas suave", Textura("Gas", 128, 0), false);
        estrela = MaterialParticula("Estrela pontual", Textura("Estrela", 64, 1), false);
        brilho = MaterialParticula("Estrela com halo", Textura("Halo", 128, 2), false);
        poeira = MaterialParticula("Poeira absorvente", Textura("Poeira", 128, 0), true);
        var fundo = new GameObject("Espaco - estrelas de fundo").transform;
        Sistema(fundo, "Estrelas distantes", 1500, () => Fundo(13, 8, 13), estrela, C("6E8ECF", .24f), C("E8F4FF", .82f), .013f, .060f, 0, -30);
        Sistema(fundo, "Estrelas quentes", 110, () => Fundo(13, 8, 12), estrela, C("C97B61", .46f), C("FFDDB6", .78f), .025f, .08f, 0, -29);
        Sistema(fundo, "Estrelas brilhantes", 23, () => Fundo(11, 7, 11), brilho, C("8CB7FF", .34f), C("FFF9FF", .82f), .12f, .38f, 0, -28);
        var galaxia = new GameObject("Galaxia Espiral - M88").transform;
        galaxia.rotation = Quaternion.AngleAxis(26, Vector3.forward) * Quaternion.AngleAxis(55, Vector3.right);
        const float giro = .027f;
        var disco = Grupo(galaxia, "01 - Disco e gas");
        Sistema(disco, "Halo difuso turquesa", 2500, () => Disco(8.1f, 3.2f, .14f), suave, C("173A52", .026f), C("49A7C7", .11f), .70f, 1.72f, giro, -20);
        Sistema(disco, "Disco continuo de gas", 6200, () => Disco(7.8f, 2.7f, .10f), suave, C("2E385E", .028f), C("8C83C9", .115f), .36f, 1.08f, giro, -19);
        Sistema(disco, "Gas espiral ciano profundo", 6200, () => Braco(.65f, 7.9f, .67f, .04f, .10f), suave, C("1E5A73", .028f), C("5CC5D4", .11f), .32f, .90f, giro, -18);
        Sistema(disco, "Gas espiral turquesa claro", 5200, () => Braco(.8f, 7.5f, .43f, -.13f, .085f), suave, C("4A65A7", .028f), C("A6F0F2", .10f), .17f, .58f, giro, -17);
        Sistema(disco, "Nuvens magenta suaves", 3000, () => Braco(.8f, 7.0f, .49f, .18f, .10f), suave, C("663B62", .040f), C("CC8FC0", .12f), .25f, .74f, giro, -16);
        var faixa = Grupo(galaxia, "02 - Faixas de poeira");
        Sistema(faixa, "Poeira escura entre os bracos", 4500, () => Braco(.9f, 7.4f, .30f, .34f, .04f), poeira, C("181221", .075f), C("47303D", .24f), .13f, .45f, giro, -15);
        Sistema(faixa, "Poeira interna cobre", 2100, () => Braco(.45f, 4.6f, .22f, .25f, .05f), poeira, C("3A2228", .070f), C("855644", .20f), .10f, .33f, giro, -14);
        var estrelas = Grupo(galaxia, "03 - Estrelas em orbita");
        Sistema(estrelas, "Estrelas do disco", 11000, () => Disco(7.7f, 3.0f, .10f), estrela, C("7B84C1", .14f), C("D8E7FF", .48f), .012f, .047f, giro, -13);
        Sistema(estrelas, "Estrelas dos bracos", 15000, () => Braco(.7f, 7.8f, .48f, -.05f, .09f), estrela, C("63B5D0", .14f), C("E6FBFF", .60f), .012f, .048f, giro, -12);
        Sistema(estrelas, "Aglomerados turquesa", 2000, () => Braco(1.4f, 7.4f, .39f, -.17f, .10f), brilho, C("4C86B8", .12f), C("A8FFF8", .47f), .035f, .12f, giro, -11);
        Sistema(estrelas, "Estrelas jovens brilhantes", 160, () => Braco(1.3f, 7.6f, .42f, -.08f, .14f), brilho, C("8FD0E7", .24f), C("FFF8FE", .76f), .07f, .19f, giro, -10);
        var nucleo = Grupo(galaxia, "04 - Nucleo luminoso");
        Sistema(nucleo, "Bojo cobre rosado", 2500, () => Bojo(1.25f, .22f), suave, C("C47B67", .020f), C("FFD2C2", .060f), .22f, .74f, giro, -9);
        Sistema(nucleo, "Espiral interna salmao", 2200, () => Braco(.25f, 3.0f, .27f, -.12f, .07f), suave, C("D08B78", .028f), C("FFE2D6", .075f), .13f, .40f, giro, -8);
        Sistema(nucleo, "Centro branco rosado", 1700, () => Bojo(.53f, .13f), suave, C("FFE6D8", .024f), C("FFFDF9", .080f), .10f, .36f, giro, -7);
        Sistema(nucleo, "Estrelas do nucleo", 2600, () => Bojo(.95f, .17f), estrela, C("E5B196", .22f), C("FFF8F1", .68f), .012f, .045f, giro, -6);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena, Cena);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Cena, true) };
        Selection.activeGameObject = galaxia.gameObject;
        if (SceneView.lastActiveSceneView != null)
        {
            SceneView.lastActiveSceneView.LookAt(Vector3.zero, Quaternion.identity, 11f, true);
        }
        Debug.Log("Galaxia V4 criada. Abra a aba Game e pressione Play. Todos os efeitos visuais usam Particle Systems nativos.");
    }

    static Transform Grupo(Transform pai, string nome)
    {
        var t = new GameObject(nome).transform;
        t.SetParent(pai, false);
        return t;
    }
    static Color C(string hex, float alpha)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        c.a = alpha;
        return c;
    }
    static float U() => (float)rng.NextDouble();
    static float G() => Mathf.Sqrt(-2f * Mathf.Log(Mathf.Max(.000001f, U()))) * Mathf.Cos(2f * Mathf.PI * U());
    static Vector3 Fundo(float x, float y, float z) => new Vector3((U() * 2 - 1) * x, (U() * 2 - 1) * y, z + U());
    static Vector3 Disco(float max, float escala, float altura)
    {
        float r;
        do { r = -escala * Mathf.Log(Mathf.Max(.00001f, U() * U())); } while (r > max);
        float a = U() * Mathf.PI * 2;
        return new Vector3(r * Mathf.Cos(a), r * Mathf.Sin(a), G() * altura);
    }
    static Vector3 Bojo(float escala, float altura)
    {
        float x, y;
        do { x = G() * escala; y = G() * escala * .82f; } while (x*x + y*y > escala*escala*8);
        return new Vector3(x, y, G() * altura);
    }
    static Vector3 Braco(float min, float max, float largura, float deslocamento, float altura)
    {
        float r = Mathf.Lerp(min, max, Mathf.Pow(U(), .90f));
        int arm = U() < .5f ? 0 : 1;
        float ramo = U() < .29f ? 1.30f : 0f;
        float a = 4.85f * Mathf.Log((r + .65f) / 1.15f) + arm * Mathf.PI + ramo + deslocamento;
        a += G() * largura / Mathf.Max(.6f, r) + .085f * Mathf.Sin(r * 2.2f + arm);
        r = Mathf.Max(.03f, r + G() * largura * .55f);
        return new Vector3(r * Mathf.Cos(a), r * Mathf.Sin(a), G() * altura);
    }
    static Texture2D Textura(string nome, int n, int tipo)
    {
        string path = Pasta + "/Materiais/" + nome + ".asset";
        var antiga = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (antiga != null) return antiga;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        t.name = nome;
        t.wrapMode = TextureWrapMode.Clamp;
        t.filterMode = FilterMode.Bilinear;
        var pixels = new Color32[n*n];
        for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
        {
            float u = (x + .5f) / n * 2f - 1f, v = (y + .5f) / n * 2f - 1f;
            float r2 = u*u + v*v;
            float a;
            if (tipo == 0) a = Mathf.Exp(-4.8f*r2) * Mathf.Clamp01((1f-r2)*3f);
            else if (tipo == 1) a = Mathf.Exp(-13f*r2) * Mathf.Clamp01((1f-r2)*4f);
            else a = (.72f*Mathf.Exp(-45f*r2) + .28f*Mathf.Exp(-5.2f*r2)) * Mathf.Clamp01((1f-r2)*3f);
            pixels[y*n+x] = new Color32(255,255,255,(byte)Mathf.RoundToInt(Mathf.Clamp01(a)*255));
        }
        t.SetPixels32(pixels);
        t.Apply();
        AssetDatabase.CreateAsset(t, path);
        return t;
    }
    static Material MaterialParticula(string nome, Texture2D tex, bool alpha)
    {
        string path = Pasta + "/Materiais/" + nome + ".mat";
        var antigo = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (antigo != null) return antigo;
        Shader shader = Shader.Find(alpha ? "Legacy Shaders/Particles/Alpha Blended" : "Legacy Shaders/Particles/Additive");
        if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null) throw new InvalidOperationException("Shader de particulas nao encontrado. Use o Built-in Render Pipeline.");
        var m = new Material(shader) { name = nome };
        m.mainTexture = tex;
        if (m.HasProperty("_TintColor")) m.SetColor("_TintColor", new Color(.5f,.5f,.5f,.5f));
        if (shader.name == "Particles/Standard Unlit")
        {
            m.SetFloat("_Mode", alpha ? 2 : 4);
            m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)(alpha ? BlendMode.OneMinusSrcAlpha : BlendMode.One));
            m.SetInt("_BlendOp", (int)BlendOp.Add);
            m.SetInt("_ZWrite", 0);
            m.EnableKeyword("_ALPHABLEND_ON");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = 3000;
        }
        AssetDatabase.CreateAsset(m, path);
        return m;
    }
    static void Sistema(Transform pai, string nome, int quantidade, Func<Vector3> ponto, Material material, Color corA, Color corB, float tamanhoA, float tamanhoB, float orbital, int ordem)
    {
        var go = new GameObject(nome);
        go.transform.SetParent(pai, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.useAutoRandomSeed = false;
        ps.randomSeed = (uint)(1 + rng.Next(1, int.MaxValue - 1));
        var main = ps.main;
        main.duration = 3600f;
        main.loop = false;
        main.prewarm = false;
        main.playOnAwake = true;
        main.startLifetime = 3600f;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(tamanhoA, tamanhoB);
        main.startColor = new ParticleSystem.MinMaxGradient(corA, corB);
        main.gravityModifier = 0f;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        main.maxParticles = quantidade + 16;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 0;
        emission.rateOverDistance = 0;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)quantidade) });
        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Mesh;
        shape.meshShapeType = ParticleSystemMeshShapeType.Vertex;
        shape.mesh = Malha(nome, quantidade, ponto);
        shape.useMeshColors = false;
        shape.meshSpawnMode = ParticleSystemShapeMultiModeValue.Random;
        var velocity = ps.velocityOverLifetime;
        velocity.enabled = orbital != 0;
        velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.orbitalZ = orbital;
        velocity.radial = 0;
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.alignment = ParticleSystemRenderSpace.View;
        renderer.sharedMaterial = material;
        renderer.sortingOrder = ordem;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.minParticleSize = 0;
        renderer.maxParticleSize = 1;
    }
    static Mesh Malha(string nome, int quantidade, Func<Vector3> ponto)
    {
        string path = Pasta + "/Emissores/" + nome + ".asset";
        var antiga = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (antiga != null) return antiga;
        int n = Mathf.Min(30000, Mathf.Max(300, quantidade * 2));
        n -= n % 3;
        var vertices = new Vector3[n];
        var normais = new Vector3[n];
        var tris = new int[n];
        for (int i = 0; i < n; i++) { vertices[i] = ponto(); normais[i] = Vector3.forward; tris[i] = i; }
        var mesh = new Mesh { name = nome + " - pontos de emissao invisiveis" };
        mesh.vertices = vertices;
        mesh.normals = normais;
        mesh.triangles = tris;
        mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }
}
