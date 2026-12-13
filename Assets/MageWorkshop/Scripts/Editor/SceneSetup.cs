using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace MageWorkshop
{
    public static class SceneSetup
    {
        const string Root = "Assets/MageWorkshop/";
        static readonly Color Ink = new Color(0.25f, 0.15f, 0.07f);

        [MenuItem("Mage Workshop/Zbuduj scenę obrony")]
        static void Build()
        {
            if (GameObject.Find("Game Manager") != null)
            {
                EditorUtility.DisplayDialog("Mage Workshop", "Scena jest już zbudowana.", "OK");
                return;
            }

            var cauldron = Object.FindFirstObjectByType<Cauldron>();
            cauldron.resetDelay = 5f;
            var sign = GameObject.Find("Order Sign");

            SetupMandrakes();
            SetupMortar();
            SetupCutting();
            var vial = SetupVial();
            var book = SetupBook();
            SetupCauldronFx(cauldron);

            var info = Object.Instantiate(sign, sign.transform.parent);
            info.name = "Info Sign";
            info.transform.position = new Vector3(0.6f, 1.4f, 0.8f);
            info.transform.rotation = Quaternion.Euler(0f, 28f, 0f);

            var hint = Object.Instantiate(sign, sign.transform.parent);
            hint.name = "Tutorial Sign";
            hint.transform.position = new Vector3(-0.85f, 1.5f, 0.3f);
            hint.transform.rotation = Quaternion.Euler(0f, -70f, 0f);
            hint.transform.localScale = new Vector3(1.3f, 1.2f, 1f);
            hint.GetComponentInChildren<TMP_Text>().transform.localScale = new Vector3(1f / 1.3f, 1f / 1.2f, 1f);
            hint.GetComponentInChildren<TMP_Text>().rectTransform.sizeDelta = new Vector2(0.7f, 0.37f);

            var game = new GameObject("Game Manager").AddComponent<GameManager>();
            game.cauldron = cauldron;
            game.customerPrefab = CreateCustomerPrefab();
            game.spawnPoint = Point("Customer Spawn", new Vector3(2.5f, -0.3f, 3.5f));
            game.counterPoint = Point("Customer Counter", new Vector3(0f, -0.3f, 1.3f));
            game.exitPoint = Point("Customer Exit", new Vector3(-2.5f, -0.3f, 3.5f));
            game.recipes = LoadRecipes();
            game.infoText = info.GetComponentInChildren<TMP_Text>();
            game.bellSound = Clip("Bell");
            game.coinSound = Clip("Coin");
            game.failSound = Clip("Fail");
            book.recipes = game.recipes;

            var tutorial = game.gameObject.AddComponent<Tutorial>();
            tutorial.game = game;
            tutorial.book = book;
            tutorial.vial = vial;
            tutorial.hintText = hint.GetComponentInChildren<TMP_Text>();
            game.tutorial = tutorial;

            game.menu = CreateMenu(game);

            EditorSceneManager.MarkSceneDirty(game.gameObject.scene);
            EditorSceneManager.SaveScene(game.gameObject.scene);
            Debug.Log("Mage Workshop: scena zbudowana.");
        }

        static void SetupMandrakes()
        {
            var raw = Load<IngredientDefinition>("Data/Ingredient_Mandrake.asset");
            var ground = Load<IngredientDefinition>("Data/Ingredient_GroundMandrake.asset");
            foreach (var ingredient in Object.FindObjectsByType<Ingredient>(FindObjectsSortMode.None))
            {
                if (ingredient.definition != ground)
                    continue;

                ingredient.definition = raw;
                var model = Wrap(ingredient.gameObject);
                var powder = Primitive(PrimitiveType.Sphere, "Powder", ingredient.transform, Vector3.zero, new Vector3(0.07f, 0.025f, 0.07f), Mat("HerbDry"));
                powder.SetActive(false);

                var preparable = ingredient.gameObject.AddComponent<Preparable>();
                preparable.kind = PrepKind.Grind;
                preparable.hitsNeeded = 4;
                preparable.prepared = ground;
                preparable.wholeModel = model;
                preparable.preparedModel = powder;
            }
        }

        static void SetupMortar()
        {
            var mortar = GameObject.Find("Mortar (decor)");
            mortar.name = "Mortar";
            var station = mortar.AddComponent<PrepStation>();
            station.kind = PrepKind.Grind;
            Zone(mortar.transform, new Vector3(0f, 0.1f, 0f), new Vector3(0.2f, 0.12f, 0.2f));
            station.hitEffect = Particles("Dust", mortar.transform, mortar.transform.position + Vector3.up * 0.1f, new Color(0.7f, 0.6f, 0.4f), 0.02f, 0.4f, 15, false, 0f);

            var pestle = mortar.transform.Find("Pestle").gameObject;
            pestle.transform.SetParent(mortar.transform.parent, true);
            pestle.AddComponent<CapsuleCollider>();
            var bounds = pestle.GetComponent<MeshFilter>().sharedMesh.bounds;
            var top = pestle.transform.TransformPoint(new Vector3(0f, bounds.max.y, 0f));
            var bottom = pestle.transform.TransformPoint(new Vector3(0f, bounds.min.y, 0f));
            var head = Trigger(pestle.transform, "Head", 0.03f);
            head.position = top.y < bottom.y ? top : bottom;

            Grabbable(pestle, 0.3f);
            var tool = pestle.AddComponent<PrepTool>();
            tool.kind = PrepKind.Grind;
            tool.head = head;
            tool.hitSound = Clip("Hit");
            Socket(pestle);
        }

        static void SetupCutting()
        {
            var counter = GameObject.Find("Counter").transform;
            var board = Primitive(PrimitiveType.Cube, "Cutting Board", counter, new Vector3(0.38f, 1.01f, 0.78f), new Vector3(0.3f, 0.02f, 0.2f), Mat("WoodLight"), true);
            var station = board.AddComponent<PrepStation>();
            station.kind = PrepKind.Cut;
            var zone = Zone(board.transform, Vector3.zero, Vector3.one);
            zone.transform.localPosition = new Vector3(0f, 3f, 0f);
            zone.transform.localScale = new Vector3(1f, 6f, 1f);
            station.hitEffect = Particles("Chips", board.transform, board.transform.position + Vector3.up * 0.04f, new Color(0.3f, 0.6f, 0.2f), 0.012f, 0.6f, 12, false, 0f);

            var knife = new GameObject("Knife");
            knife.transform.SetParent(counter, false);
            knife.transform.position = new Vector3(0.38f, 1.035f, 0.94f);
            Primitive(PrimitiveType.Cube, "Handle", knife.transform, new Vector3(-0.07f, 0f, 0f), new Vector3(0.1f, 0.022f, 0.025f), Mat("WoodDark"));
            Primitive(PrimitiveType.Cube, "Blade", knife.transform, new Vector3(0.06f, 0f, 0f), new Vector3(0.16f, 0.004f, 0.03f), Mat("Iron"));
            var collider = knife.AddComponent<BoxCollider>();
            collider.center = new Vector3(-0.07f, 0f, 0f);
            collider.size = new Vector3(0.1f, 0.022f, 0.025f);
            var blade = new GameObject("Edge").AddComponent<BoxCollider>();
            blade.transform.SetParent(knife.transform, false);
            blade.transform.localPosition = new Vector3(0.06f, 0f, 0f);
            blade.size = new Vector3(0.16f, 0.03f, 0.035f);
            blade.isTrigger = true;

            Grabbable(knife, 0.2f);
            var tool = knife.AddComponent<PrepTool>();
            tool.kind = PrepKind.Cut;
            tool.head = blade.transform;
            tool.hitSound = Clip("Cut");
            Socket(knife);

            var raw = Load<IngredientDefinition>("Data/Ingredient_Herb.asset");
            var chopped = Load<IngredientDefinition>("Data/Ingredient_ChoppedHerb.asset");
            var mesh = Load<Mesh>("Meshes/HerbBundle.asset");
            for (int i = 0; i < 2; i++)
            {
                var herb = new GameObject($"Herb {i + 1}");
                herb.transform.SetParent(counter, false);
                herb.transform.position = new Vector3(0.66f + 0.1f * i, 1.03f, 0.74f + 0.06f * i);
                herb.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                var model = new GameObject("Model");
                model.transform.SetParent(herb.transform, false);
                model.AddComponent<MeshFilter>().sharedMesh = mesh;
                model.AddComponent<MeshRenderer>().sharedMaterial = Mat("HerbGreen");
                var box = herb.AddComponent<BoxCollider>();
                box.center = mesh.bounds.center;
                box.size = mesh.bounds.size;

                var pieces = new GameObject("Pieces");
                pieces.transform.SetParent(herb.transform, false);
                for (int p = 0; p < 4; p++)
                    Primitive(PrimitiveType.Cube, "Piece", pieces.transform, mesh.bounds.center + new Vector3(0f, (p - 1.5f) * mesh.bounds.size.y / 4f, 0f), new Vector3(0.025f, 0.02f, 0.025f), Mat("HerbGreen"));
                pieces.SetActive(false);

                RestOn(herb, 1.0f);
                Grabbable(herb, 0.05f);
                herb.AddComponent<Ingredient>().definition = raw;
                var preparable = herb.AddComponent<Preparable>();
                preparable.kind = PrepKind.Cut;
                preparable.hitsNeeded = 3;
                preparable.prepared = chopped;
                preparable.wholeModel = model;
                preparable.preparedModel = pieces;
                Socket(herb);
            }
        }

        static Vial SetupVial()
        {
            var counter = GameObject.Find("Counter").transform;
            var bottle = Object.FindObjectsByType<LiquidSource>(FindObjectsSortMode.None)[0].gameObject;
            var vialObject = Object.Instantiate(bottle, counter);
            vialObject.name = "Vial";
            Object.DestroyImmediate(vialObject.GetComponent<LiquidSource>());
            foreach (var child in new[] { "Stream", "Spout", "Label", "Label Mark" })
            {
                var t = vialObject.transform.Find(child);
                if (t != null)
                    Object.DestroyImmediate(t.gameObject);
            }
            vialObject.transform.localScale = Vector3.one * 0.55f;
            vialObject.transform.position = new Vector3(-0.3f, 1.0f, 0.74f);
            vialObject.transform.rotation = Quaternion.identity;
            var neck = Trigger(vialObject.transform, "Neck", 0.04f);
            neck.localPosition = new Vector3(0f, 0.24f, 0f);

            var vial = vialObject.AddComponent<Vial>();
            vial.liquid = vialObject.transform.Find("Liquid").GetComponent<Renderer>();
            vial.cork = vialObject.transform.Find("Cork").gameObject;
            vial.fillSound = Clip("Fill");
            vial.corkSound = Clip("Cork");
            Socket(vialObject);

            var cork = new GameObject("Cork Stopper");
            cork.transform.SetParent(counter, false);
            cork.transform.position = new Vector3(-0.18f, 1.0f, 0.74f);
            var source = vial.cork;
            cork.AddComponent<MeshFilter>().sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
            cork.AddComponent<MeshRenderer>().sharedMaterial = source.GetComponent<MeshRenderer>().sharedMaterial;
            cork.transform.localScale = Vector3.one * 0.55f;
            cork.AddComponent<BoxCollider>();
            RestOn(cork, 1.0f);
            Grabbable(cork, 0.02f);
            cork.AddComponent<Cork>();
            Socket(cork);
            return vial;
        }

        static RecipeBook SetupBook()
        {
            var counter = GameObject.Find("Counter").transform;
            var book = new GameObject("Recipe Book");
            book.transform.SetParent(counter, false);
            book.transform.position = new Vector3(0.02f, 1.015f, 0.76f);
            Primitive(PrimitiveType.Cube, "Cover", book.transform, Vector3.zero, new Vector3(0.34f, 0.02f, 0.23f), Mat("BookRed"));
            Primitive(PrimitiveType.Cube, "Pages", book.transform, new Vector3(0f, 0.011f, 0f), new Vector3(0.32f, 0.004f, 0.21f), Mat("Parchment"));
            var collider = book.AddComponent<BoxCollider>();
            collider.size = new Vector3(0.34f, 0.03f, 0.23f);

            Grabbable(book, 0.4f);
            var recipeBook = book.AddComponent<RecipeBook>();
            recipeBook.leftPage = Text("Left Page", book.transform, new Vector3(-0.08f, 0.014f, 0f), Quaternion.Euler(90f, 0f, 0f), new Vector2(0.15f, 0.2f), 0.12f);
            recipeBook.rightPage = Text("Right Page", book.transform, new Vector3(0.08f, 0.014f, 0f), Quaternion.Euler(90f, 0f, 0f), new Vector2(0.15f, 0.2f), 0.12f);
            recipeBook.pageSound = Clip("Page");
            Socket(book);
            return recipeBook;
        }

        static void SetupCauldronFx(Cauldron cauldron)
        {
            var fx = cauldron.gameObject.AddComponent<CauldronFx>();
            fx.steam = cauldron.transform.Find("Steam").GetComponent<ParticleSystem>();
            fx.bubbles = Particles("Bubbles", cauldron.transform, cauldron.liquidSurface.position, Color.white, 0.03f, 0.05f, 0, true, 10f);
            var shape = fx.bubbles.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.15f;
            shape.rotation = new Vector3(-90f, 0f, 0f);

            fx.bubbleLoop = cauldron.gameObject.AddComponent<AudioSource>();
            fx.bubbleLoop.clip = Clip("Bubbles");
            fx.bubbleLoop.loop = true;
            fx.bubbleLoop.playOnAwake = true;
            fx.bubbleLoop.spatialBlend = 1f;
            fx.bubbleLoop.volume = 0f;
            fx.explosionSound = Clip("Explosion");
            fx.successSound = Clip("Success");

            var position = new Vector3(-0.45f, 1.15f, 0.45f);
            var rotation = Quaternion.LookRotation(position - new Vector3(0f, 1.6f, 0f));
            fx.turnsText = Text("Turns Text", cauldron.transform, Vector3.zero, Quaternion.identity, new Vector2(0.3f, 0.1f), 0.2f);
            fx.turnsText.transform.SetPositionAndRotation(position, rotation);
            fx.turnsText.color = Color.white;
        }

        static Customer CreateCustomerPrefab()
        {
            var root = new GameObject("Customer");
            var customer = root.AddComponent<Customer>();
            var body = Primitive(PrimitiveType.Capsule, "Body", root.transform, new Vector3(0f, 0.75f, 0f), new Vector3(0.45f, 0.75f, 0.35f), Mat("Canvas"));
            Primitive(PrimitiveType.Sphere, "Head", root.transform, new Vector3(0f, 1.62f, 0f), Vector3.one * 0.26f, Mat("PlasterWarm"));
            Primitive(PrimitiveType.Cylinder, "Hat", root.transform, new Vector3(0f, 1.74f, 0f), new Vector3(0.3f, 0.02f, 0.3f), Mat("Leather"));
            Primitive(PrimitiveType.Cylinder, "Hat Top", root.transform, new Vector3(0f, 1.79f, 0f), new Vector3(0.17f, 0.05f, 0.17f), Mat("Leather"));
            customer.bodyRenderer = body.GetComponent<Renderer>();

            var trigger = root.AddComponent<CapsuleCollider>();
            trigger.isTrigger = true;
            trigger.radius = 0.35f;
            trigger.height = 1.9f;
            trigger.center = new Vector3(0f, 0.95f, 0f);
            root.AddComponent<Rigidbody>().isKinematic = true;

            var ui = new GameObject("UI");
            ui.transform.SetParent(root.transform, false);
            ui.transform.localPosition = new Vector3(0f, 1.42f, 0.28f);
            ui.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            Primitive(PrimitiveType.Cube, "Bar Background", ui.transform, Vector3.zero, new Vector3(0.42f, 0.05f, 0.01f), Mat("WoodDark"));
            var bar = Primitive(PrimitiveType.Cube, "Bar", ui.transform, new Vector3(0f, 0f, -0.006f), new Vector3(0.4f, 0.035f, 0.01f), Mat("LeafGreen"));
            customer.patienceBar = bar.transform;
            customer.patienceRenderer = bar.GetComponent<Renderer>();

            customer.orderText = Text("Order", ui.transform, new Vector3(0.42f, 0.2f, 0f), Quaternion.identity, new Vector2(0.38f, 0.2f), 0.3f);
            customer.orderText.color = Color.white;

            System.IO.Directory.CreateDirectory(Root + "Prefabs");
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, Root + "Prefabs/Customer.prefab");
            Object.DestroyImmediate(root);
            return prefab.GetComponent<Customer>();
        }

        static GameMenu CreateMenu(GameManager game)
        {
            if (Object.FindFirstObjectByType<EventSystem>() == null)
                new GameObject("Event System", typeof(EventSystem), typeof(XRUIInputModule));

            var root = new GameObject("Menu");
            var menu = root.AddComponent<GameMenu>();
            menu.game = game;
            menu.playerRig = Object.FindFirstObjectByType<Unity.XR.CoreUtils.XROrigin>().transform;
            menu.clickSound = Clip("Click");

            var music = root.AddComponent<AudioSource>();
            music.clip = Clip("Music");
            music.loop = true;
            music.playOnAwake = true;
            music.volume = 0.25f;

            var canvasObject = new GameObject("Menu Canvas", typeof(RectTransform), typeof(Canvas), typeof(TrackedDeviceGraphicRaycaster));
            canvasObject.transform.SetParent(root.transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 10;
            var rect = canvasObject.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(600f, 560f);
            rect.localScale = Vector3.one * 0.001f;
            canvasObject.transform.position = new Vector3(0f, 1.4f, 1.1f);
            var background = canvasObject.AddComponent<Image>();
            background.color = new Color(0.12f, 0.08f, 0.05f, 0.92f);
            menu.canvas = canvasObject;

            menu.title = UiText("Title", canvasObject.transform, new Vector2(0f, 230f), new Vector2(560f, 60f), 44);
            menu.body = UiText("Body", canvasObject.transform, new Vector2(0f, 130f), new Vector2(560f, 140f), 24);
            menu.settingsText = UiText("Settings", canvasObject.transform, new Vector2(0f, -170f), new Vector2(560f, 60f), 22);

            menu.mainPanel = Panel("Main Panel", canvasObject.transform);
            Button(menu.mainPanel.transform, "Graj", new Vector2(0f, 20f), menu.Play);
            Button(menu.mainPanel.transform, "Samouczek", new Vector2(0f, -40f), menu.PlayTutorial);
            Button(menu.mainPanel.transform, "Wyjście", new Vector2(0f, -100f), menu.Exit);

            menu.pausePanel = Panel("Pause Panel", canvasObject.transform);
            Button(menu.pausePanel.transform, "Wznów", new Vector2(0f, 20f), menu.Resume);
            Button(menu.pausePanel.transform, "Menu główne", new Vector2(0f, -40f), menu.BackToMenu);

            menu.summaryPanel = Panel("Summary Panel", canvasObject.transform);
            menu.nextDayButton = Button(menu.summaryPanel.transform, "Następny dzień", new Vector2(0f, -10f), menu.NextDay);
            Button(menu.summaryPanel.transform, "Menu główne", new Vector2(0f, -70f), menu.BackToMenu);

            FloatButton(canvasObject.transform, "Stół niżej", new Vector2(-210f, -235f), menu.ChangeHeight, -0.05f);
            FloatButton(canvasObject.transform, "Stół wyżej", new Vector2(-70f, -235f), menu.ChangeHeight, 0.05f);
            FloatButton(canvasObject.transform, "Ciszej", new Vector2(70f, -235f), menu.ChangeVolume, -0.1f);
            FloatButton(canvasObject.transform, "Głośniej", new Vector2(210f, -235f), menu.ChangeVolume, 0.1f);
            return menu;
        }

        static GameObject Panel(string name, Transform parent)
        {
            var panel = new GameObject(name, typeof(RectTransform));
            panel.transform.SetParent(parent, false);
            panel.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
            return panel;
        }

        static GameObject Button(Transform parent, string label, Vector2 position, UnityEngine.Events.UnityAction action)
        {
            var button = CreateButton(parent, label, position, new Vector2(300f, 50f));
            UnityEventTools.AddPersistentListener(button.onClick, action);
            return button.gameObject;
        }

        static void FloatButton(Transform parent, string label, Vector2 position, UnityEngine.Events.UnityAction<float> action, float value)
        {
            var button = CreateButton(parent, label, position, new Vector2(130f, 45f));
            UnityEventTools.AddFloatPersistentListener(button.onClick, action, value);
        }

        static Button CreateButton(Transform parent, string label, Vector2 position, Vector2 size)
        {
            var go = TMP_DefaultControls.CreateButton(new TMP_DefaultControls.Resources());
            go.name = label;
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            go.GetComponent<Image>().color = new Color(0.85f, 0.75f, 0.55f);
            var text = go.GetComponentInChildren<TMP_Text>();
            text.text = label;
            text.fontSize = 24;
            text.color = Ink;
            return go.GetComponent<Button>();
        }

        static TMP_Text UiText(string name, Transform parent, Vector2 position, Vector2 size, float fontSize)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<TextMeshProUGUI>();
            text.rectTransform.anchoredPosition = position;
            text.rectTransform.sizeDelta = size;
            text.fontSize = fontSize;
            text.alignment = TextAlignmentOptions.Center;
            text.color = new Color(0.95f, 0.88f, 0.7f);
            return text;
        }

        static TMP_Text Text(string name, Transform parent, Vector3 position, Quaternion rotation, Vector2 size, float maxSize)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localRotation = rotation;
            var text = go.AddComponent<TextMeshPro>();
            text.rectTransform.sizeDelta = size;
            text.enableAutoSizing = true;
            text.fontSizeMin = 0.05f;
            text.fontSizeMax = maxSize;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Ink;
            text.text = "";
            return text;
        }

        static GameObject Wrap(GameObject item)
        {
            var model = new GameObject("Model");
            model.transform.SetParent(item.transform, false);
            var children = new List<Transform>();
            foreach (Transform child in item.transform)
            {
                if (child != model.transform && child.GetComponent<ParticleSystem>() == null)
                    children.Add(child);
            }
            foreach (var child in children)
                child.SetParent(model.transform, true);
            return model;
        }

        static void RestOn(GameObject item, float height)
        {
            float bottom = item.GetComponentsInChildren<Renderer>().Min(r => r.bounds.min.y);
            item.transform.position += Vector3.up * (height - bottom);
        }

        static void Grabbable(GameObject item, float mass)
        {
            var body = item.AddComponent<Rigidbody>();
            body.mass = mass;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            var grab = item.AddComponent<XRGrabInteractable>();
            grab.movementType = XRBaseInteractable.MovementType.Instantaneous;
            grab.throwOnDetach = true;
            item.AddComponent<ReturnHome>();
        }

        static void Socket(GameObject item)
        {
            var socket = new GameObject("Socket - " + item.name);
            socket.transform.SetParent(item.transform.parent, false);
            socket.transform.SetPositionAndRotation(item.transform.position, item.transform.rotation);
            var sphere = socket.AddComponent<SphereCollider>();
            sphere.isTrigger = true;
            sphere.radius = 0.06f;
            var interactor = socket.AddComponent<XRSocketInteractor>();
            interactor.startingSelectedInteractable = item.GetComponent<XRGrabInteractable>();
        }

        static Transform Trigger(Transform parent, string name, float radius)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var sphere = go.AddComponent<SphereCollider>();
            sphere.isTrigger = true;
            sphere.radius = radius;
            return go.transform;
        }

        static GameObject Zone(Transform parent, Vector3 center, Vector3 size)
        {
            var go = new GameObject("Zone");
            go.transform.SetParent(parent, false);
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = center;
            box.size = size;
            return go;
        }

        static GameObject Primitive(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Material material, bool keepCollider = false)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            if (!keepCollider)
                Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        static ParticleSystem Particles(string name, Transform parent, Vector3 position, Color color, float size, float speed, int burst, bool loop, float rate)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            var particles = go.AddComponent<ParticleSystem>();
            var main = particles.main;
            main.loop = loop;
            main.playOnAwake = false;
            main.duration = 1f;
            main.startLifetime = 0.7f;
            main.startSpeed = speed;
            main.startSize = size;
            main.startColor = color;
            main.gravityModifier = loop ? -0.02f : 0.4f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = particles.emission;
            emission.rateOverTime = rate;
            if (burst > 0)
                emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)burst) });
            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.03f;
            var steam = GameObject.Find("Steam").GetComponent<ParticleSystemRenderer>();
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = steam.sharedMaterial;
            return particles;
        }

        static Transform Point(string name, Vector3 position)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            return go.transform;
        }

        static List<Recipe> LoadRecipes()
        {
            return new[] { "HealthElixir", "StrengthPotion", "HerbalTea", "FireElixir", "SageBrew" }
                .Select(n => Load<Recipe>($"Data/Recipe_{n}.asset")).ToList();
        }

        static T Load<T>(string path) where T : Object
        {
            return AssetDatabase.LoadAssetAtPath<T>(Root + path);
        }

        static Material Mat(string name)
        {
            return Load<Material>($"Materials/{name}.mat");
        }

        static AudioClip Clip(string name)
        {
            return Load<AudioClip>($"Audio/{name}.wav");
        }
    }
}
