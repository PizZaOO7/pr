using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SimulationCourse.EditorTools
{
    /// <summary>
    /// Собирает сцену задания №1 «Пушка и мишени»: земля, пушка с дулом и линией траектории,
    /// неактивные шаблоны ядра и мишени, спавнер мишеней, счётчик попаданий, свет и камера.
    /// </summary>
    public static class Assignment01SceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/01-CannonAndTargets.unity";

        [MenuItem("Course/Build Assignment 01 (Пушка и мишени)")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            BuildLight();
            BuildGround();

            GameObject projectileTemplate = BuildProjectileTemplate();
            GameObject targetTemplate = BuildTargetTemplate();
            GameObject cannon = BuildCannon(out TrajectoryRenderer trajectory, out Transform muzzle);
            SetReference(cannon.GetComponent<CannonController>(), "_projectileTemplate", projectileTemplate);

            BuildSpawner(targetTemplate, cannon.transform);
            BuildHitCounter();
            BuildCamera();

            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
            Debug.Log($"[Course] Сцена задания №1 собрана: {ScenePath}");
        }

        private static void BuildLight()
        {
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1f;
            light.color = Color.white;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        private static void BuildGround()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            // Плоскость 10x10 в масштабе 30 даёт 300x300 м, верхняя поверхность на y = 0
            // (полный дальний выстрел ~125 м должен укладываться в землю)
            ground.transform.localScale = new Vector3(30f, 1f, 30f);
        }

        private static GameObject BuildCannon(out TrajectoryRenderer trajectory, out Transform muzzle)
        {
            var cannon = new GameObject("Cannon");
            cannon.transform.position = Vector3.zero;

            // RequireComponent сам добавит LineRenderer
            trajectory = cannon.AddComponent<TrajectoryRenderer>();
            LineRenderer line = cannon.GetComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.startWidth = 0.05f;
            line.endWidth = 0.05f;

            var muzzleGo = new GameObject("Muzzle");
            muzzleGo.transform.SetParent(cannon.transform, false);
            muzzleGo.transform.localPosition = new Vector3(0f, 1f, 0f);
            muzzleGo.transform.localRotation = Quaternion.Euler(-45f, 0f, 0f); // дуло смотрит вверх на 45°
            muzzle = muzzleGo.transform;

            var controller = cannon.AddComponent<CannonController>();
            SetReference(controller, "_muzzle", muzzle);
            SetReference(controller, "_trajectory", trajectory);

            return cannon;
        }

        private static GameObject BuildProjectileTemplate()
        {
            var root = new GameObject("Templates");

            var projectile = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            projectile.name = "ProjectileTemplate";
            projectile.transform.SetParent(root.transform, false);
            projectile.transform.localPosition = new Vector3(0f, -2f, 0f);
            projectile.AddComponent<Rigidbody>();
            projectile.AddComponent<QuadraticDrag>();
            projectile.SetActive(false);   // шаблон лежит в сцене неактивным, копируется Instantiate

            return projectile;
        }

        private static GameObject BuildTargetTemplate()
        {
            var root = GameObject.Find("Templates") ?? new GameObject("Templates");

            var target = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            target.name = "TargetTemplate";
            target.transform.SetParent(root.transform, false);
            target.transform.localPosition = new Vector3(2f, -2f, 0f);
            var rb = target.AddComponent<Rigidbody>();
            rb.useGravity = false;
            target.AddComponent<Target>();
            target.SetActive(false);

            return target;
        }

        private static void BuildSpawner(GameObject targetTemplate, Transform cannon)
        {
            var spawnerGo = new GameObject("TargetSpawner");
            var spawner = spawnerGo.AddComponent<TargetSpawner>();
            SetReference(spawner, "_targetTemplate", targetTemplate);
            SetReference(spawner, "_cannon", cannon);
        }

        private static void BuildHitCounter()
        {
            var counterGo = new GameObject("HitCounter");
            counterGo.AddComponent<HitCounter>();
        }

        private static void BuildCamera()
        {
            var cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";
            cameraGo.AddComponent<Camera>();
            cameraGo.AddComponent<AudioListener>();
            cameraGo.transform.position = new Vector3(-15f, 14f, -25f);
            cameraGo.transform.LookAt(new Vector3(0f, 8f, 45f));
        }

        /// <summary>Присваивает значение в приватное сериализованное поле компонента.</summary>
        private static void SetReference(Component component, string propertyName, Object value)
        {
            var serialized = new SerializedObject(component);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property == null)
            {
                Debug.LogError($"[Course] Поле {propertyName} не найдено у {component.GetType().Name}");
                return;
            }

            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
